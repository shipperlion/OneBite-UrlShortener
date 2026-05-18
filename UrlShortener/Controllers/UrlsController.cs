using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using UrlShortener.Domain.Entities;
using UrlShortener.Domain.Exceptions;
using UrlShortener.Domain.Interfaces;
using UrlShortener.Infrastructure.Services.Interfaces;
using UrlShortener.Models.Home;
using UrlShortener.Models.Urls;

namespace UrlShortener.Web.Controllers
{
    public class UrlsController : Controller
    {
        private readonly IDataManager _dataManager;
        private readonly IShortcutGeneratorService _shortcutGenerator;

        public UrlsController(
        IDataManager dataManager,
        IShortcutGeneratorService generator)
        {
            _dataManager = dataManager;
            _shortcutGenerator = generator;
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

            if (!string.IsNullOrWhiteSpace(model.Alias))
            {
                if (await _dataManager.ShortUrls.ShortcutExistsAsync(model.Alias))
                {
                    ModelState.AddModelError(
                        $"{nameof(HomeViewModel.CreateUrl)}.{nameof(model.Alias)}",
                        "This alias is already taken");
                }
            }

            if (!ModelState.IsValid)
                return View("~/Views/Home/Index.cshtml", vm);

            const int maxRetries = 10;

            for (int i = 0; i < maxRetries; i++)
            {
                try
                {
                    var shortcut = string.IsNullOrWhiteSpace(model.Alias)
                        ? await _shortcutGenerator.GenerateUniqueAsync()
                        : model.Alias;

                    var shortUrl = new ShortUrl(
                        model.OriginalUrl,
                        shortcut,
                        userId,
                        model.ExpiresAt);

                    await _dataManager.ShortUrls.AddAsync(shortUrl);
                    await _dataManager.SaveChangesAsync();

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
                catch (DbUpdateException)
                {
                    if (!string.IsNullOrWhiteSpace(model.Alias))
                    {
                        ModelState.AddModelError(
                            $"{nameof(HomeViewModel.CreateUrl)}.{nameof(model.Alias)}",
                            "This alias is already taken");
                        break;
                    }
                }
                catch (InvalidExpirationException ex)
                {
                    ModelState.AddModelError(
                        $"{nameof(HomeViewModel.CreateUrl)}.{nameof(model.ExpiresAt)}",
                        ex.Message);
                    break;
                }
                catch (InvalidShortcutException ex)
                {
                    ModelState.AddModelError(
                        $"{nameof(HomeViewModel.CreateUrl)}.{nameof(model.Alias)}",
                        ex.Message);
                    break;
                }
            }

            ModelState.AddModelError(
                $"{nameof(HomeViewModel.CreateUrl)}.{nameof(model.Alias)}",
                "Could not generate unique short link. Try again.");

            return View("~/Views/Home/Index.cshtml", vm);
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

            await _dataManager.LinkClicks.AddAsync(click);
            await _dataManager.SaveChangesAsync();

            return Redirect(url.OriginalUrl);
        }
    }
}
