using Microsoft.AspNetCore.Mvc;

namespace IT_Slugs.Controllers
{
    public class PostController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Details(string slug)
        {
            if (string.IsNullOrWhiteSpace(slug))
            {
                return NotFound();
            }

            ViewData["Slug"] = slug;
            return View();
        }
    }
}
