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
        private readonly IShortUrlPasswordService _shortUrlPasswordService;
        private readonly IUrlClickService _urlClickService;

        public UrlsController(
        IDataManager dataManager,
        IShortUrlCreationService shortUrlCreationService,
        IShortUrlPasswordService shortUrlPasswordService,
        IUrlClickService urlClickService)
        {
            _dataManager = dataManager;
            _shortUrlCreationService = shortUrlCreationService;
            _shortUrlPasswordService = shortUrlPasswordService;
            _urlClickService = urlClickService;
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

            await _urlClickService.RegisterClickAsync(
                url,
                Request.Headers.UserAgent.ToString());

            return Redirect(url.OriginalUrl);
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

            if (!url.HasPassword)
                return RedirectToAction(nameof(RedirectToOriginal), new { shortcut = model.Shortcut });

            if (!_shortUrlPasswordService.VerifyPassword(url, model.Password))
            {
                ModelState.AddModelError(
                    nameof(model.Password),
                    "Invalid password");

                return View(model);
            }

            await _urlClickService.RegisterClickAsync(
                url,
                Request.Headers.UserAgent.ToString());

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

            if (!IsOwner(url))
                return Forbid();

            FillPasswordProtectionViewModel(model, url);

            if (!ModelState.IsValid)
                return View(model);

            await _shortUrlPasswordService.SetPasswordAsync(url, model.Password);

            TempData["PasswordProtectionUpdated"] = true;

            return RedirectToAction(nameof(PasswordProtection), new { id = url.Id });
        }

        private void FillPasswordProtectionViewModel(
            ShortUrlPasswordViewModel model,
            ShortUrl url)
        {
            model.Shortcut = url.Shortcut;
            model.ShortUrl = $"{Request.Scheme}://{Request.Host}/{url.Shortcut}";
            model.HasPassword = url.HasPassword;
        }

        private bool IsOwner(ShortUrl shortUrl)
        {
            return shortUrl.UserId == User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemovePasswordProtection(Guid id)
        {
            var url = await _dataManager.ShortUrls.GetByIdAsync(id);

            if (url is null)
                return NotFound();

            if (!IsOwner(url))
                return Forbid();

            await _shortUrlPasswordService.RemovePasswordAsync(url);

            TempData["PasswordProtectionRemoved"] = true;

            return RedirectToAction(nameof(PasswordProtection), new { id = url.Id });
        }
    }
}
