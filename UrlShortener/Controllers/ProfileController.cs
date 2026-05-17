using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using UrlShortener.Domain.Interfaces;

namespace UrlShortener.Controllers
{
    public class ProfileController : Controller
    {
        private readonly IDataManager _dataManager;

        public ProfileController(IDataManager dataManager)
        {
            _dataManager = dataManager;
        }

        [Authorize]
        public async Task<IActionResult> History(int page = 1)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var urls = await _dataManager.ShortUrls.GetAllByUserAsync(userId!);

            return View(urls);
        }
    }
}
