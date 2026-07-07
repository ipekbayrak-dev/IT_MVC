using IT_Theme.Data;
using Microsoft.AspNetCore.Mvc;

namespace IT_Theme.ViewComponents
{
    public class CategoryListViewComponent(NorthwindContext northwindContext) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View(northwindContext.Categories.ToList());
        }
    }
}
