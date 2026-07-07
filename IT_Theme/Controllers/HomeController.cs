using Microsoft.AspNetCore.Mvc;

namespace IT_Theme.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
