using Microsoft.AspNetCore.Mvc;

namespace IT_EFConfig.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();
        
    }
}
