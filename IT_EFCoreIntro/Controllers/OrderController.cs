using IT_EFCoreIntro.Data;
using IT_EFCoreIntro.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace IT_EFCoreIntro.Controllers
{
    public class OrderController : Controller
    {
        private readonly NorthwindContext _context;

        public OrderController(NorthwindContext context)
        {
            _context = context;
        }

        // GET: /Order?customerId=
        public IActionResult Index(string? customerId)
        {
            if (customerId == null) return NotFound();

            var customer = _context.Customers.Find(customerId);
            if (customer == null) return NotFound();

            ViewBag.CustomerId = customerId;
            ViewBag.CompanyName = customer.CompanyName;

            var orders = _context.Orders
                .Include(o => o.ShipViaNavigation)
                .Where(o => o.CustomerId == customerId)
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            ViewData["Title"] = "Orders – " + customer.CompanyName;
            return View(orders);
        }

        // GET: /Order/Details/10248
        public IActionResult Details(int? orderId)
        {
            if (orderId == null) return NotFound();

            var order = _context.Orders
                .Include(o => o.Customer)
                .FirstOrDefault(o => o.OrderId == orderId);
            if (order == null) return NotFound();

            ViewBag.OrderId = orderId;
            ViewBag.CustomerId = order.CustomerId;
            ViewBag.CompanyName = order.Customer?.CompanyName;

            var orderDetails = _context.OrderDetails
                .Include(od => od.Product)
                .Where(od => od.OrderId == orderId)
                .ToList();

            ViewData["Title"] = "Order #" + orderId;
            return View(orderDetails);
        }

        // GET: /Order/Create?customerId=
        public IActionResult Create(string? customerId)
        {
            ViewData["Title"] = "New Order";
            ViewBag.CustomerId = customerId;
            ViewBag.EmployeeId = new SelectList(_context.Employees.OrderBy(e => e.LastName)
                .Select(e => new { e.EmployeeId, Name = e.FirstName + " " + e.LastName }),
                "EmployeeId", "Name");
            ViewBag.ShipVia = new SelectList(_context.Shippers.OrderBy(s => s.CompanyName), "ShipperId", "CompanyName");
            return View(new Order { CustomerId = customerId, OrderDate = DateTime.Today });
        }

        // POST: /Order/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("CustomerId,EmployeeId,OrderDate,RequiredDate,ShipVia,Freight,ShipName,ShipAddress,ShipCity,ShipRegion,ShipPostalCode,ShipCountry")] Order order)
        {
            if (ModelState.IsValid)
            {
                _context.Orders.Add(order);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index), new { customerId = order.CustomerId });
            }
            ViewBag.EmployeeId = new SelectList(_context.Employees.OrderBy(e => e.LastName)
                .Select(e => new { e.EmployeeId, Name = e.FirstName + " " + e.LastName }),
                "EmployeeId", "Name", order.EmployeeId);
            ViewBag.ShipVia = new SelectList(_context.Shippers.OrderBy(s => s.CompanyName), "ShipperId", "CompanyName", order.ShipVia);
            return View(order);
        }

        // GET: /Order/Edit/10248
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();
            var order = _context.Orders.Find(id);
            if (order == null) return NotFound();
            ViewData["Title"] = "Edit Order #" + id;
            ViewBag.EmployeeId = new SelectList(_context.Employees.OrderBy(e => e.LastName)
                .Select(e => new { e.EmployeeId, Name = e.FirstName + " " + e.LastName }),
                "EmployeeId", "Name", order.EmployeeId);
            ViewBag.ShipVia = new SelectList(_context.Shippers.OrderBy(s => s.CompanyName), "ShipperId", "CompanyName", order.ShipVia);
            return View(order);
        }

        // POST: /Order/Edit/10248
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("OrderId,CustomerId,EmployeeId,OrderDate,RequiredDate,ShippedDate,ShipVia,Freight,ShipName,ShipAddress,ShipCity,ShipRegion,ShipPostalCode,ShipCountry")] Order order)
        {
            if (id != order.OrderId) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Orders.Update(order);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index), new { customerId = order.CustomerId });
            }
            ViewBag.EmployeeId = new SelectList(_context.Employees.OrderBy(e => e.LastName)
                .Select(e => new { e.EmployeeId, Name = e.FirstName + " " + e.LastName }),
                "EmployeeId", "Name", order.EmployeeId);
            ViewBag.ShipVia = new SelectList(_context.Shippers.OrderBy(s => s.CompanyName), "ShipperId", "CompanyName", order.ShipVia);
            return View(order);
        }

        // GET: /Order/Delete/10248
        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();
            var order = _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.ShipViaNavigation)
                .FirstOrDefault(o => o.OrderId == id);
            if (order == null) return NotFound();
            ViewData["Title"] = "Delete Order #" + id;
            return View(order);
        }

        // POST: /Order/Delete/10248
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var order = _context.Orders.Find(id);
            string? customerId = order?.CustomerId;
            if (order != null)
            {
                _context.Orders.Remove(order);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index), new { customerId });
        }
    }
}
