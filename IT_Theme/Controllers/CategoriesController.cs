using IT_Theme.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IT_Theme.Controllers
{
    public class CategoriesController(NorthwindContext context) : Controller
    {
        public IActionResult Products(int id)
        {
            var pList = context.Products
                .AsNoTracking()
                .Where(p => p.CategoryId == id).ToList();
            return View(pList);
        }
    }
}
