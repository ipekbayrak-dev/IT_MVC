using Microsoft.AspNetCore.Mvc;

namespace IT_Layout.Controllers
{
    public class SubscibeController : Controller
    {
        [HttpPost]
        public IActionResult Form(string name, string email)
        {
            return View();
        }
    }
}
