using Microsoft.AspNetCore.Mvc;

namespace IT_Theme.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult Us()
        {
            return View();
        }
    }
}
