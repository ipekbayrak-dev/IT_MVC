using Microsoft.AspNetCore.Mvc;

namespace IT_Templates.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
