using IT_EFCoreIntro.Data;
using IT_EFCoreIntro.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IT_EFCoreIntro.Controllers
{
    public class SupplierController : Controller
    {
        private readonly NorthwindContext _context;

        public SupplierController(NorthwindContext context)
        {
            _context = context;
        }

        // GET: /Supplier
        public IActionResult Index()
        {
            ViewData["Title"] = "Suppliers";
            return View(_context.Suppliers.OrderBy(s => s.CompanyName).ToList());
        }

        // GET: /Supplier/Products/5
        public IActionResult Products(int? supplierId)
        {
            if (supplierId == null) return NotFound();

            var supplier = _context.Suppliers.Find(supplierId);
            if (supplier == null) return NotFound();

            ViewBag.SupplierName = supplier.CompanyName;
            ViewBag.SupplierId = supplierId;

            var products = _context.Products
                .Include(p => p.Category)
                .Where(p => p.SupplierId == supplierId)
                .OrderBy(p => p.ProductName)
                .ToList();

            ViewData["Title"] = supplier.CompanyName + " Products";
            return View(products);
        }

        // GET: /Supplier/Create
        public IActionResult Create()
        {
            ViewData["Title"] = "New Supplier";
            return View();
        }

        // POST: /Supplier/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("CompanyName,ContactName,ContactTitle,Address,City,Region,PostalCode,Country,Phone,Fax,HomePage")] Supplier supplier)
        {
            if (ModelState.IsValid)
            {
                _context.Suppliers.Add(supplier);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(supplier);
        }

        // GET: /Supplier/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();
            var supplier = _context.Suppliers.Find(id);
            if (supplier == null) return NotFound();
            ViewData["Title"] = "Edit Supplier";
            return View(supplier);
        }

        // POST: /Supplier/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("SupplierId,CompanyName,ContactName,ContactTitle,Address,City,Region,PostalCode,Country,Phone,Fax,HomePage")] Supplier supplier)
        {
            if (id != supplier.SupplierId) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Suppliers.Update(supplier);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(supplier);
        }

        // GET: /Supplier/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();
            var supplier = _context.Suppliers.Find(id);
            if (supplier == null) return NotFound();
            ViewData["Title"] = "Delete Supplier";
            return View(supplier);
        }

        // POST: /Supplier/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var supplier = _context.Suppliers.Find(id);
            if (supplier != null)
            {
                _context.Suppliers.Remove(supplier);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
