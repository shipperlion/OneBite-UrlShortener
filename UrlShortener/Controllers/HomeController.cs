using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using UrlShortener.Domain.Entities;
using UrlShortener.Domain.Interfaces;
using UrlShortener.Models.Home;

namespace UrlShortener.Controllers
{
    public class HomeController : Controller
    {
        private readonly IDataManager _dataManager;

        public HomeController(IDataManager dataManager)
        {
            _dataManager = dataManager;
        }

        public async Task<IActionResult> Index()
        {
            IEnumerable<ShortUrl> latestUrls = Enumerable.Empty<ShortUrl>();

            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

                latestUrls = await _dataManager.ShortUrls
                    .GetLatestByUserAsync(userId, 5);
            }

            var model = new HomeViewModel
            {
                LatestUrls = latestUrls
            };

            return View(model);
        }

        public IActionResult Terms() => View();

        public IActionResult Privacy() => View();

        public IActionResult Cookies() => View();
    }
}
