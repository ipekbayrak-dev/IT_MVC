using IT_Theme.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IT_Theme.Controllers
{
    public class ProductsController : Controller
    {
        private readonly NorthwindContext _northwindContext;

        public ProductsController(NorthwindContext northwindContext) 
        {
            _northwindContext = northwindContext;
        }
        public IActionResult Index()
        {
            var products = _northwindContext.Products
                .Include(p => p.Category)
                .ToList();
            return View(products);
        }

        public IActionResult Details(int id)
        {
            ViewBag.ProductId = id;
            var productDetail = _northwindContext.Products
                .AsNoTracking()
                .Where(p => p.ProductId == id)
                .Include(p => p.Category)
                .SingleOrDefault();
            return View(productDetail);
        }
    }
}
