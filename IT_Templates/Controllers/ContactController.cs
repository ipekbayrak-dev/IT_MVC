using Microsoft.AspNetCore.Mvc;

namespace IT_Templates.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Contact()
        {
            return View();
        }
    }
}
