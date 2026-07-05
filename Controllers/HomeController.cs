using IT_MVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace IT_MVC.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var model = new HomeViewModel
            {
                ApplicationName = "IT_MVC",
                Subtitle = "ASP.NET Core 10 ve Bootstrap 5 ile oluşturulmuş modern bir web uygulaması"
            };

            return View(model);
        }
    }
}
