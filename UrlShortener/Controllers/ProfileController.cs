using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using UrlShortener.Models.Profile;
using Microsoft.AspNetCore.Identity;
using UrlShortener.Infrastructure.Identity;
using UrlShortener.Infrastructure.Services.Interfaces;

namespace UrlShortener.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly IDataManager _dataManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IShortUrlStatisticsService _statisticsService;

        public ProfileController(
            IDataManager dataManager,
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IShortUrlStatisticsService statisticsService)
        {
            _dataManager = dataManager;
            _userManager = userManager;
            _signInManager = signInManager;
            _statisticsService = statisticsService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user is null)
                return Challenge();

            var model = new ProfileViewModel
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email ?? "",
                CreatedAt = user.CreatedAt
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ProfileViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user is null)
                return Challenge();

            model.Email = user.Email ?? "";
            model.CreatedAt = user.CreatedAt;

            if (!ModelState.IsValid)
                return View(model);

            user.UpdateProfile(
                model.FirstName?.Trim(),
                model.LastName?.Trim());

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);

                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> History(int page = 1)
        {
            const int pageSize = 10;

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

        public async Task<IActionResult> Settings()
        {
            var user = await _userManager.GetUserAsync(User);

            return View(user);
        }

        public async Task<IActionResult> Statistics(
            Guid id,
            StatisticsPeriod period = StatisticsPeriod.AllTime)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var shortUrl = await _dataManager.ShortUrls.GetByIdAsync(id);

            if (shortUrl is null)
                return NotFound();

            if (shortUrl.UserId != userId)
                return Forbid();

            var clicks = await _dataManager.UrlClicks.GetByShortUrlAsync(id);

            var model = _statisticsService.BuildStatisticsViewModel(
                shortUrl,
                clicks,
                period);

            return View(model);
        }

        [HttpGet]
        public IActionResult Security()
        {
            return View(new SecurityViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(SecurityViewModel model)
        {
            ModelState.Remove($"{nameof(SecurityViewModel.DeleteAccount)}.{nameof(DeleteAccountViewModel.Password)}");
            ModelState.Remove($"{nameof(SecurityViewModel.DeleteAccount)}.{nameof(DeleteAccountViewModel.ConfirmationPhrase)}");
            ModelState.Remove($"{nameof(SecurityViewModel.DeleteAccount)}.{nameof(DeleteAccountViewModel.ExpectedPhrase)}");

            if (!ModelState.IsValid)
                return View("Security", model);

            var user = await _userManager.GetUserAsync(User);

            if (user is null)
                return Challenge();

            var result = await _userManager.ChangePasswordAsync(
                user,
                model.ChangePassword.CurrentPassword,
                model.ChangePassword.NewPassword);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    if (error.Code == "PasswordMismatch")
                    {
                        ModelState.AddModelError(
                            $"{nameof(SecurityViewModel.ChangePassword)}.{nameof(ChangePasswordViewModel.CurrentPassword)}",
                            "Current password is incorrect");
                    }
                    else
                    {
                        ModelState.AddModelError(
                            $"{nameof(SecurityViewModel.ChangePassword)}.{nameof(ChangePasswordViewModel.NewPassword)}",
                            error.Description);
                    }
                }

                return View("Security", model);
            }

            await _signInManager.RefreshSignInAsync(user);

            TempData["PasswordChanged"] = true;

            return RedirectToAction(nameof(Security));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAccount(SecurityViewModel model)
        {
            ModelState.Remove($"{nameof(SecurityViewModel.ChangePassword)}.{nameof(ChangePasswordViewModel.CurrentPassword)}");
            ModelState.Remove($"{nameof(SecurityViewModel.ChangePassword)}.{nameof(ChangePasswordViewModel.NewPassword)}");
            ModelState.Remove($"{nameof(SecurityViewModel.ChangePassword)}.{nameof(ChangePasswordViewModel.ConfirmPassword)}");

            if (!ModelState.IsValid)
                return View("Security", model);

            var user = await _userManager.GetUserAsync(User);

            if (user is null)
                return Challenge();

            var isPasswordValid = await _userManager.CheckPasswordAsync(
                user,
                model.DeleteAccount.Password);

            if (!isPasswordValid)
            {
                ModelState.AddModelError(
                    $"{nameof(SecurityViewModel.DeleteAccount)}.{nameof(DeleteAccountViewModel.Password)}",
                    "Current password is incorrect");

                return View("Security", model);
            }

            if (model.DeleteAccount.ConfirmationPhrase != model.DeleteAccount.ExpectedPhrase)
            {
                ModelState.AddModelError(
                    $"{nameof(SecurityViewModel.DeleteAccount)}.{nameof(DeleteAccountViewModel.ConfirmationPhrase)}",
                    "Confirmation phrase is incorrect");

                return View("Security", model);
            }

            user.Delete();

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }

                return View("Security", model);
            }

            await _signInManager.SignOutAsync();

            return RedirectToAction("Index", "Home");
        }
    }
}
