using IT_Slugs.Helpers;
using IT_Slugs.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace IT_Slugs.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult GenerateSluggerUrl(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return BadRequest("Input cannot be empty.");
            }
            string slug = UrlSlugger.GenerateSlug(input);
            return Ok(new { Slug = slug });
        }
    }
}
