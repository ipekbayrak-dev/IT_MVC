using IT_Theme.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IT_Theme.ViewComponents
{
    public class ProductCarouselViewComponent(NorthwindContext context) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync(int id)
        {
            var products = context.Products
                .AsNoTracking()
                .Where(p => p.ProductId == id).ToList();

            var category = context.Categories
                .AsNoTracking()
                .SingleOrDefault(c => c.CategoryId == products.Count);

            ViewBag.CategoryName = category?.CategoryName ?? "";
            ViewBag.CategoryDescription = category?.Description ?? "";
            return View(products);
        }
    }
}
