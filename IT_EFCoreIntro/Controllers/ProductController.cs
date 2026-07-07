using IT_EFCoreIntro.Data;
using IT_EFCoreIntro.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace IT_EFCoreIntro.Controllers
{
    public class ProductController : Controller
    {
        private readonly NorthwindContext _context;

        public ProductController(NorthwindContext context)
        {
            _context = context;
        }

        // GET: /Product?categoryId=
        public IActionResult Index(int? categoryId)
        {
            if (categoryId == null) return NotFound();

            var category = _context.Categories.Find(categoryId);
            if (category == null) return NotFound();

            ViewBag.CategoryName = category.CategoryName;
            ViewBag.CategoryId = categoryId;

            var products = _context.Products
                .Include(p => p.Supplier)
                .Where(p => p.CategoryId == categoryId)
                .OrderBy(p => p.ProductName)
                .ToList();

            ViewData["Title"] = category.CategoryName + " Products";
            return View(products);
        }

        // GET: /Product/Create
        public IActionResult Create()
        {
            ViewData["Title"] = "New Product";
            ViewBag.CategoryId = new SelectList(_context.Categories.OrderBy(c => c.CategoryName), "CategoryId", "CategoryName");
            ViewBag.SupplierId = new SelectList(_context.Suppliers.OrderBy(s => s.CompanyName), "SupplierId", "CompanyName");
            return View();
        }

        // POST: /Product/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("ProductName,SupplierId,CategoryId,QuantityPerUnit,UnitPrice,UnitsInStock,UnitsOnOrder,ReorderLevel,Discontinued")] Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Products.Add(product);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index), new { categoryId = product.CategoryId });
            }
            ViewBag.CategoryId = new SelectList(_context.Categories.OrderBy(c => c.CategoryName), "CategoryId", "CategoryName", product.CategoryId);
            ViewBag.SupplierId = new SelectList(_context.Suppliers.OrderBy(s => s.CompanyName), "SupplierId", "CompanyName", product.SupplierId);
            return View(product);
        }

        // GET: /Product/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();
            ViewData["Title"] = "Edit Product";
            ViewBag.CategoryId = new SelectList(_context.Categories.OrderBy(c => c.CategoryName), "CategoryId", "CategoryName", product.CategoryId);
            ViewBag.SupplierId = new SelectList(_context.Suppliers.OrderBy(s => s.CompanyName), "SupplierId", "CompanyName", product.SupplierId);
            return View(product);
        }

        // POST: /Product/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("ProductId,ProductName,SupplierId,CategoryId,QuantityPerUnit,UnitPrice,UnitsInStock,UnitsOnOrder,ReorderLevel,Discontinued")] Product product)
        {
            if (id != product.ProductId) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Products.Update(product);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index), new { categoryId = product.CategoryId });
            }
            ViewBag.CategoryId = new SelectList(_context.Categories.OrderBy(c => c.CategoryName), "CategoryId", "CategoryName", product.CategoryId);
            ViewBag.SupplierId = new SelectList(_context.Suppliers.OrderBy(s => s.CompanyName), "SupplierId", "CompanyName", product.SupplierId);
            return View(product);
        }

        // GET: /Product/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();
            var product = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .FirstOrDefault(p => p.ProductId == id);
            if (product == null) return NotFound();
            ViewData["Title"] = "Delete Product";
            return View(product);
        }

        // POST: /Product/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var product = _context.Products.Find(id);
            int? categoryId = product?.CategoryId;
            if (product != null)
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index), new { categoryId });
        }
    }
}
