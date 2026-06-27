using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineStoreSystem.AppUI.Filters;
using OnlineStoreSystem.DAL.Data;
using OnlineStoreSystem.DAL.Entities;

namespace OnlineStoreSystem.AppUI.Controllers
{
    [RequireLogin]
    public class ProductsController : Controller
    {
        private readonly AppDbContext _db;

        public ProductsController(AppDbContext db)
        {
            _db = db;
        }

        // GET: /Products
        public async Task<IActionResult> Index()
        {
            var products = await _db.Products.OrderBy(p => p.Name).ToListAsync();
            return View(products);
        }

        // GET: /Products/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string name, decimal price, int stockQuantity)
        {
            if (string.IsNullOrWhiteSpace(name) || price <= 0 || stockQuantity < 0)
            {
                ViewBag.Error = "Bütün xanaları düzgün doldurun.";
                return View();
            }

            _db.Products.Add(new Product
            {
                Name = name.Trim(),
                Price = price,
                StockQuantity = stockQuantity
            });

            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: /Products/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product == null) return NotFound();
            return View(product);
        }

        // POST: /Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, string name, decimal price, int stockQuantity)
        {
            var product = await _db.Products.FindAsync(id);
            if (product == null) return NotFound();

            if (string.IsNullOrWhiteSpace(name) || price <= 0 || stockQuantity < 0)
            {
                ViewBag.Error = "Bütün xanaları düzgün doldurun.";
                return View(product);
            }

            product.Name = name.Trim();
            product.Price = price;
            product.StockQuantity = stockQuantity;

            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: /Products/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _db.Products
                .Include(p => p.OrderItems)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return NotFound();
            return View(product);
        }

        // POST: /Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _db.Products
                .Include(p => p.OrderItems)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return NotFound();

            if (product.OrderItems.Any())
            {
                ViewBag.Error = "Bu məhsul sifarişlərdə istifadə olunur, silinə bilməz.";
                return View(product);
            }

            _db.Products.Remove(product);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
