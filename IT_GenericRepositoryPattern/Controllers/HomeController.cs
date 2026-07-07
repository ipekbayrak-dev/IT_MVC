using IT_GenericRepositoryPattern.Models;
using IT_GenericRepositoryPattern.Models.Contracts;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace IT_GenericRepositoryPattern.Controllers
{
    public class HomeController(ICategoryRepository repository) : Controller
    {
        public IActionResult Index()
        {
            repository.AddAsync(new()
            {
                Name = "Electronics"
            });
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
    }
}
