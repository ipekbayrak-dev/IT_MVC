using IT_EFCoreIntro.Data;
using IT_EFCoreIntro.Models;
using Microsoft.AspNetCore.Mvc;

namespace IT_EFCoreIntro.Controllers
{
    public class ShipperController : Controller
    {
        private readonly NorthwindContext _context;

        public ShipperController(NorthwindContext context)
        {
            _context = context;
        }

        // GET: /Shipper
        public IActionResult Index()
        {
            ViewData["Title"] = "Shippers";
            return View(_context.Shippers.OrderBy(s => s.CompanyName).ToList());
        }

        // GET: /Shipper/Create
        public IActionResult Create()
        {
            ViewData["Title"] = "New Shipper";
            return View();
        }

        // POST: /Shipper/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("CompanyName,Phone")] Shipper shipper)
        {
            if (ModelState.IsValid)
            {
                _context.Shippers.Add(shipper);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(shipper);
        }

        // GET: /Shipper/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();
            var shipper = _context.Shippers.Find(id);
            if (shipper == null) return NotFound();
            ViewData["Title"] = "Edit Shipper";
            return View(shipper);
        }

        // POST: /Shipper/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("ShipperId,CompanyName,Phone")] Shipper shipper)
        {
            if (id != shipper.ShipperId) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Shippers.Update(shipper);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(shipper);
        }

        // GET: /Shipper/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();
            var shipper = _context.Shippers.Find(id);
            if (shipper == null) return NotFound();
            ViewData["Title"] = "Delete Shipper";
            return View(shipper);
        }

        // POST: /Shipper/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var shipper = _context.Shippers.Find(id);
            if (shipper != null)
            {
                _context.Shippers.Remove(shipper);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
