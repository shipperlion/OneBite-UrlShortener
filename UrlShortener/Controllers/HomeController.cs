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
            var userId = User.Identity?.IsAuthenticated == true
        ? User.FindFirstValue(ClaimTypes.NameIdentifier)
        : null;

            var vm = new HomeViewModel();

            if (userId is not null)
            {
                vm.LatestUrls = await _dataManager.ShortUrls.GetLatestByUserAsync(userId, 5);
                vm.LastCreatedLink = null;
            }
            else
            {
                vm.LatestUrls = Enumerable.Empty<ShortUrl>();

                vm.LastCreatedLink =
                    TempData["CreatedShortLink"] as string
                    ?? Request.Cookies["last_short_link"];
            }

            return View(vm);
        }

        public IActionResult Terms() => View();

        public IActionResult Privacy() => View();

        public IActionResult Cookies() => View();
    }
}
