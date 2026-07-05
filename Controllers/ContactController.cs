using IT_MVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace IT_MVC.Controllers
{
    public class ContactController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View(new ContactFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(ContactFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.FullName = model.FullName.Trim();
            model.Email = model.Email.Trim().ToLowerInvariant();
            model.Subject = model.Subject.Trim();
            model.Message = model.Message.Trim();

            TempData["ContactSuccess"] = "Your message has been sent successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}