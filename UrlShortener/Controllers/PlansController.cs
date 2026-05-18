using Microsoft.AspNetCore.Mvc;

namespace UrlShortener.Controllers
{
    public class PlansController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
