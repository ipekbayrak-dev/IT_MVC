using Microsoft.AspNetCore.Mvc;

namespace IT_ZShop.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
