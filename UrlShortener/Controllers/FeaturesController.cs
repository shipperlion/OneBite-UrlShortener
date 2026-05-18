using Microsoft.AspNetCore.Mvc;

namespace UrlShortener.Controllers
{
    public class FeaturesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
