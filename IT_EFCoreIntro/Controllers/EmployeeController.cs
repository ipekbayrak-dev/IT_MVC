using IT_EFCoreIntro.Data;
using IT_EFCoreIntro.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace IT_EFCoreIntro.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly NorthwindContext _context;

        public EmployeeController(NorthwindContext context)
        {
            _context = context;
        }

        // GET: /Employee
        public IActionResult Index()
        {
            ViewData["Title"] = "Employees";
            var employees = _context.Employees
                .Include(e => e.ReportsToNavigation)
                .OrderBy(e => e.LastName)
                .ToList();
            return View(employees);
        }

        // GET: /Employee/Detail/5
        public IActionResult Detail(int? employeeId)
        {
            if (employeeId == null) return NotFound();

            var employee = _context.Employees
                .Include(e => e.ReportsToNavigation)
                .Include(e => e.Orders)
                .Include(e => e.Territories)
                    .ThenInclude(t => t.Region)
                .FirstOrDefault(e => e.EmployeeId == employeeId);

            if (employee == null) return NotFound();

            ViewData["Title"] = employee.FirstName + " " + employee.LastName;
            return View(employee);
        }

        // GET: /Employee/Create
        public IActionResult Create()
        {
            ViewData["Title"] = "New Employee";
            ViewBag.ReportsTo = new SelectList(_context.Employees.OrderBy(e => e.LastName)
                .Select(e => new { e.EmployeeId, Name = e.FirstName + " " + e.LastName }),
                "EmployeeId", "Name");
            return View();
        }

        // POST: /Employee/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("LastName,FirstName,Title,TitleOfCourtesy,BirthDate,HireDate,Address,City,Region,PostalCode,Country,HomePhone,Extension,Notes,ReportsTo")] Employee employee)
        {
            if (ModelState.IsValid)
            {
                _context.Employees.Add(employee);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.ReportsTo = new SelectList(_context.Employees.OrderBy(e => e.LastName)
                .Select(e => new { e.EmployeeId, Name = e.FirstName + " " + e.LastName }),
                "EmployeeId", "Name", employee.ReportsTo);
            return View(employee);
        }

        // GET: /Employee/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();
            var employee = _context.Employees.Find(id);
            if (employee == null) return NotFound();
            ViewData["Title"] = "Edit Employee";
            ViewBag.ReportsTo = new SelectList(_context.Employees.Where(e => e.EmployeeId != id).OrderBy(e => e.LastName)
                .Select(e => new { e.EmployeeId, Name = e.FirstName + " " + e.LastName }),
                "EmployeeId", "Name", employee.ReportsTo);
            return View(employee);
        }

        // POST: /Employee/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("EmployeeId,LastName,FirstName,Title,TitleOfCourtesy,BirthDate,HireDate,Address,City,Region,PostalCode,Country,HomePhone,Extension,Notes,ReportsTo")] Employee employee)
        {
            if (id != employee.EmployeeId) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Employees.Update(employee);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.ReportsTo = new SelectList(_context.Employees.Where(e => e.EmployeeId != id).OrderBy(e => e.LastName)
                .Select(e => new { e.EmployeeId, Name = e.FirstName + " " + e.LastName }),
                "EmployeeId", "Name", employee.ReportsTo);
            return View(employee);
        }

        // GET: /Employee/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();
            var employee = _context.Employees
                .Include(e => e.ReportsToNavigation)
                .FirstOrDefault(e => e.EmployeeId == id);
            if (employee == null) return NotFound();
            ViewData["Title"] = "Delete Employee";
            return View(employee);
        }

        // POST: /Employee/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var employee = _context.Employees.Find(id);
            if (employee != null)
            {
                _context.Employees.Remove(employee);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
