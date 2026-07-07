using IT_EFCoreIntro.Data;
using IT_EFCoreIntro.Models;
using Microsoft.AspNetCore.Mvc;

namespace IT_EFCoreIntro.Controllers
{
    public class CustomerController : Controller
    {
        private readonly NorthwindContext _context;

        public CustomerController(NorthwindContext context)
        {
            _context = context;
        }

        // GET: /Customer
        public IActionResult Index()
        {
            ViewData["Title"] = "Customers";
            return View(_context.Customers.OrderBy(c => c.CompanyName).ToList());
        }

        // GET: /Customer/Create
        public IActionResult Create()
        {
            ViewData["Title"] = "New Customer";
            return View();
        }

        // POST: /Customer/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("CustomerId,CompanyName,ContactName,ContactTitle,Address,City,Region,PostalCode,Country,Phone,Fax")] Customer customer)
        {
            if (ModelState.IsValid)
            {
                _context.Customers.Add(customer);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(customer);
        }

        // GET: /Customer/Edit/ALFKI
        public IActionResult Edit(string? id)
        {
            if (id == null) return NotFound();
            var customer = _context.Customers.Find(id);
            if (customer == null) return NotFound();
            ViewData["Title"] = "Edit Customer";
            return View(customer);
        }

        // POST: /Customer/Edit/ALFKI
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(string id, [Bind("CustomerId,CompanyName,ContactName,ContactTitle,Address,City,Region,PostalCode,Country,Phone,Fax")] Customer customer)
        {
            if (id != customer.CustomerId) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Customers.Update(customer);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(customer);
        }

        // GET: /Customer/Delete/ALFKI
        public IActionResult Delete(string? id)
        {
            if (id == null) return NotFound();
            var customer = _context.Customers.Find(id);
            if (customer == null) return NotFound();
            ViewData["Title"] = "Delete Customer";
            return View(customer);
        }

        // POST: /Customer/Delete/ALFKI
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(string id)
        {
            var customer = _context.Customers.Find(id);
            if (customer != null)
            {
                _context.Customers.Remove(customer);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
