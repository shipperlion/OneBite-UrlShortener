using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using UrlShortener.Domain.Entities;
using UrlShortener.Domain.Exceptions;
using UrlShortener.Infrastructure.Services.Interfaces;
using UrlShortener.Models.Home;
using UrlShortener.Models.Urls;

namespace UrlShortener.Web.Controllers
{
    public class UrlsController : Controller
    {
        private readonly IDataManager _dataManager;
        private readonly IShortUrlCreationService _shortUrlCreationService;

        public UrlsController(
        IDataManager dataManager,
        IShortUrlCreationService shortUrlCreationService)
        {
            _dataManager = dataManager;
            _shortUrlCreationService = shortUrlCreationService;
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

            url.RegisterClick();

            var click = new UrlClick(url.Id);

            await _dataManager.UrlClicks.AddAsync(click);
            await _dataManager.SaveChangesAsync();

            return Redirect(url.OriginalUrl);
        }
    }
}
