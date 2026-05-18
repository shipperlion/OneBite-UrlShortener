using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using UrlShortener.Domain.Interfaces;
using UrlShortener.Models.Profile;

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

        public async Task<IActionResult> History(int page = 1)
        {
            const int pageSize = 5;

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var totalCount = await _dataManager.ShortUrls.CountByUserAsync(userId);
            var urls = await _dataManager.ShortUrls.GetByUserPagedAsync(userId, page, pageSize);

            var model = new HistoryViewModel
            {
                Urls = urls,
                CurrentPage = page,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            };

            return View(model);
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
