using Microsoft.AspNetCore.Mvc;

namespace IT_ZShop.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult Us()
        {
            return View();
        }
    }
}
