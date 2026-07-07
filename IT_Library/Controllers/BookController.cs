using IT_Library.Models;
using IT_Library.Services;
using Microsoft.AspNetCore.Mvc;

namespace IT_Library.Controllers
{
    public class BookController : Controller
    {
        // These fields are readonly — they are set once in the constructor and never changed.
        private readonly IBookService _bookService;
        private readonly IVisitCounterService _visitCounter;

        // CONSTRUCTOR INJECTION
        // ASP.NET Core's DI container sees these parameters and automatically
        // resolves the registered implementations for us. We never call "new BookService()"
        // ourselves — the framework handles object creation and wiring.
        public BookController(IBookService bookService, IVisitCounterService visitCounter)
        {
            _bookService = bookService;
            _visitCounter = visitCounter;
        }

        // GET /Book
        public IActionResult Index()
        {
            // Increment the singleton counter — this number keeps growing across all requests.
            _visitCounter.Increment();

            // Pass data to the view via ViewBag (simple key-value bag).
            ViewBag.VisitCount = _visitCounter.Count;

            // Ask the service for the data — we don't care HOW it fetches it.
            var books = _bookService.GetAll();
            return View(books);
        }
    }
}
