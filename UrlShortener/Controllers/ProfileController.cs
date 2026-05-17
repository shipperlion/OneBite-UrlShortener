using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using UrlShortener.Domain.Interfaces;

namespace UrlShortener.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly IDataManager _dataManager;

        public ProfileController(IDataManager dataManager)
        {
            _dataManager = dataManager;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> History()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var urls = await _dataManager.ShortUrls.GetAllByUserAsync(userId!);

            return View(urls);
        }

        public IActionResult Plan()
        {
            return View();
        }

        public IActionResult Settings()
        {
            return View();
        }
    }
}
