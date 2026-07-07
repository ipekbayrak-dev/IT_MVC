using Microsoft.AspNetCore.Mvc;

namespace IT_Layout.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
