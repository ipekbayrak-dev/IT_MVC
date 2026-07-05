using Microsoft.AspNetCore.Mvc;

namespace IT_MVC.Controllers
{
    public class AboutController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
    }
}