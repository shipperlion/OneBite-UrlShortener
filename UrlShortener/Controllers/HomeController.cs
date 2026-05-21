using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using UrlShortener.Domain.Entities;
using UrlShortener.Infrastructure.Services.Interfaces;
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
            var userId = User.Identity?.IsAuthenticated == true
                ? User.FindFirstValue(ClaimTypes.NameIdentifier)
                : null;

            var vm = new HomeViewModel();

            if (userId is not null)
            {
                vm.LatestUrls = await _dataManager.ShortUrls.GetLatestByUserAsync(userId, 5);
                vm.LastCreatedUrl = null;
            }
            else
            {
                vm.LatestUrls = Enumerable.Empty<ShortUrl>();

                var lastCreatedId =
                    TempData["LastCreatedShortUrlId"] as string
                    ?? Request.Cookies["last_short_link_id"];

                if (Guid.TryParse(lastCreatedId, out var id))
                {
                    vm.LastCreatedUrl = await _dataManager.ShortUrls.GetByIdAsync(id);
                }
            }

            return View(vm);
        }

        public IActionResult FAQ() => View();

        public IActionResult Contact() => View();

        public IActionResult Terms() => View();

        public IActionResult Privacy() => View();

        public IActionResult Cookies() => View();
    }
}
