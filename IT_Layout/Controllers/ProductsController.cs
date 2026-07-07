using Microsoft.AspNetCore.Mvc;

namespace IT_Layout.Controllers
{
    public class ProductsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Details(int? id)
        {
            return View();
        }
    }
}
