using Microsoft.AspNetCore.Mvc;

namespace IT_Layout.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult Us()
        {
            return View();
        }
    }
}
