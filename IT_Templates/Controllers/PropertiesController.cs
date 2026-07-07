using Microsoft.AspNetCore.Mvc;

namespace IT_Templates.Controllers
{
    public class PropertiesController : Controller
    {
        public IActionResult Properties()
        {
            return View();
        }

        public IActionResult Details()
        {
            return View();
        }
    }
}
