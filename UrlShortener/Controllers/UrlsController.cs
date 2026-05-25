using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using UrlShortener.Domain.Entities;
using UrlShortener.Infrastructure.Services.Interfaces;
using UrlShortener.Models.Home;
using UrlShortener.Models.Urls;

namespace UrlShortener.Web.Controllers
{
    public class UrlsController : Controller
    {
        private readonly IDataManager _dataManager;
        private readonly IShortUrlCreationService _shortUrlCreationService;
        private readonly IPasswordHasher<ShortUrl> _passwordHasher;

        public UrlsController(
        IDataManager dataManager,
        IShortUrlCreationService shortUrlCreationService,
        IPasswordHasher<ShortUrl> passwordHasher)
        {
            _dataManager = dataManager;
            _shortUrlCreationService = shortUrlCreationService;
            _passwordHasher = passwordHasher;
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind(Prefix = "CreateUrl")] ShortUrlViewModel model)
        {
            var userId = User.Identity?.IsAuthenticated == true
                ? User.FindFirstValue(ClaimTypes.NameIdentifier)
                : null;

            var vm = new HomeViewModel
            {
                CreateUrl = model,
                LatestUrls = userId is not null
                    ? await _dataManager.ShortUrls.GetLatestByUserAsync(userId, 5)
                    : Enumerable.Empty<ShortUrl>()
            };

            if (!string.IsNullOrWhiteSpace(model.Alias) &&
                await _dataManager.ShortUrls.ShortcutExistsAsync(model.Alias))
            {
                ModelState.AddModelError(
                    $"{nameof(HomeViewModel.CreateUrl)}.{nameof(model.Alias)}",
                    "This alias is already taken");
            }

            if (!ModelState.IsValid)
                return View("~/Views/Home/Index.cshtml", vm);

            var result = await _shortUrlCreationService.CreateAsync(model, userId);

            if (!result.Succeeded)
            {
                ModelState.AddModelError(result.Field!, result.ErrorMessage!);
                return View("~/Views/Home/Index.cshtml", vm);
            }

            var shortUrl = result.ShortUrl!;

            TempData["LastCreatedShortUrlId"] = shortUrl.Id.ToString();

            if (userId is null)
            {
                Response.Cookies.Append(
                    "last_short_link_id",
                    shortUrl.Id.ToString(),
                    new CookieOptions
                    {
                        Expires = DateTimeOffset.UtcNow.AddDays(3),
                        HttpOnly = true,
                        IsEssential = true
                    });
            }

            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Index()
        {
            IEnumerable<ShortUrl> latestUrls = Enumerable.Empty<ShortUrl>();

            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (userId is not null)
                    latestUrls = await _dataManager.ShortUrls.GetLatestByUserAsync(userId, 5);
            }

            var model = new HomeViewModel
            {
                LatestUrls = latestUrls
            };

            return View(model);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(Guid id)
        {
            var url = await _dataManager.ShortUrls.GetByIdAsync(id);

            if (url is null)
                return NotFound();

            if (url.UserId != User.FindFirstValue(ClaimTypes.NameIdentifier))
                return Forbid();

            url.Deactivate();

            await _dataManager.SaveChangesAsync();

            return RedirectToAction("History", "Profile");
        }

        [HttpGet]
        public async Task<IActionResult> RedirectToOriginal(string shortcut)
        {
            var url = await _dataManager.ShortUrls.GetByShortcutAsync(shortcut);

            if (url == null || !url.IsActive || url.IsExpired())
                return NotFound();

            if (url.HasPassword)
            {
                return RedirectToAction(
                    nameof(EnterPassword),
                    new { shortcut = url.Shortcut });
            }

            await RegisterSuccessfulClickAsync(url);

            return Redirect(url.OriginalUrl);
        }

        private async Task RegisterSuccessfulClickAsync(ShortUrl url)
        {
            url.RegisterClick();

            var click = new UrlClick(url.Id);

            await _dataManager.UrlClicks.AddAsync(click);
            await _dataManager.SaveChangesAsync();
        }

        [HttpGet]
        public async Task<IActionResult> EnterPassword(string shortcut)
        {
            var url = await _dataManager.ShortUrls.GetByShortcutAsync(shortcut);

            if (url == null || !url.IsActive || url.IsExpired())
                return NotFound();

            if (!url.HasPassword)
                return RedirectToAction(nameof(RedirectToOriginal), new { shortcut });

            var model = new EnterUrlPasswordViewModel
            {
                Shortcut = shortcut
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EnterPassword(EnterUrlPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var url = await _dataManager.ShortUrls.GetByShortcutAsync(model.Shortcut);

            if (url == null || !url.IsActive || url.IsExpired())
                return NotFound();

            if (!url.HasPassword || string.IsNullOrWhiteSpace(url.PasswordHash))
                return RedirectToAction(nameof(RedirectToOriginal), new { shortcut = model.Shortcut });

            var verificationResult = _passwordHasher.VerifyHashedPassword(
                url,
                url.PasswordHash,
                model.Password);

            if (verificationResult == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(
                    nameof(model.Password),
                    "Invalid password");

                return View(model);
            }

            await RegisterSuccessfulClickAsync(url);

            return Redirect(url.OriginalUrl);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> PasswordProtection(Guid id)
        {
            var url = await _dataManager.ShortUrls.GetByIdAsync(id);

            if (url is null)
                return NotFound();

            if (url.UserId != User.FindFirstValue(ClaimTypes.NameIdentifier))
                return Forbid();

            var shortUrl = $"{Request.Scheme}://{Request.Host}/{url.Shortcut}";

            var model = new ShortUrlPasswordViewModel
            {
                ShortUrlId = url.Id,
                Shortcut = url.Shortcut,
                ShortUrl = shortUrl,
                HasPassword = url.HasPassword
            };

            return View(model);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PasswordProtection(ShortUrlPasswordViewModel model)
        {
            var url = await _dataManager.ShortUrls.GetByIdAsync(model.ShortUrlId);

            if (url is null)
                return NotFound();

            if (url.UserId != User.FindFirstValue(ClaimTypes.NameIdentifier))
                return Forbid();

            model.Shortcut = url.Shortcut;
            model.ShortUrl = $"{Request.Scheme}://{Request.Host}/{url.Shortcut}";
            model.HasPassword = url.HasPassword;

            if (!ModelState.IsValid)
                return View(model);

            var passwordHash = _passwordHasher.HashPassword(url, model.Password);

            url.SetPasswordHash(passwordHash);

            await _dataManager.SaveChangesAsync();

            TempData["PasswordProtectionUpdated"] = true;

            return RedirectToAction(nameof(PasswordProtection), new { id = url.Id });
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemovePasswordProtection(Guid id)
        {
            var url = await _dataManager.ShortUrls.GetByIdAsync(id);

            if (url is null)
                return NotFound();

            if (url.UserId != User.FindFirstValue(ClaimTypes.NameIdentifier))
                return Forbid();

            url.RemovePassword();

            await _dataManager.SaveChangesAsync();

            TempData["PasswordProtectionRemoved"] = true;

            return RedirectToAction(nameof(PasswordProtection), new { id = url.Id });
        }
    }
}
