using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using OnlineStoreSystem.AppUI.Filters;
using Microsoft.EntityFrameworkCore;
using OnlineStoreSystem.DAL.Data;
using OnlineStoreSystem.DAL.Entities;
using OnlineStoreSystem.DAL.Enums;

namespace OnlineStoreSystem.AppUI.Controllers
{
    [RequireLogin]
    public class OrdersController : Controller
    {
        private readonly AppDbContext _db;

        public OrdersController(AppDbContext db)
        {
            _db = db;
        }

        private int CurrentUserId => HttpContext.Session.GetInt32("UserId")!.Value;

        // GET: /Orders
        public async Task<IActionResult> Index()
        {
            var orders = await _db.Orders
                .Where(o => o.UserId == CurrentUserId)
                .OrderByDescending(o => o.CreatedAt)
                .Include(o => o.OrderItems)
                .ToListAsync();

            return View(orders);
        }

        // GET: /Orders/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var order = await _db.Orders
                .Where(o => o.Id == id && o.UserId == CurrentUserId)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync();

            if (order == null) return NotFound();

            return View(order);
        }

        // GET: /Orders/Create
        public async Task<IActionResult> Create()
        {
            var products = await _db.Products
                .Where(p => p.StockQuantity > 0)
                .ToListAsync();
            return View(products);
        }

        // POST: /Orders/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(List<int> productIds, Dictionary<int, int> quantities)
        {
            if (productIds == null || productIds.Count == 0)
            {
                ViewBag.Error = "Ən az bir məhsul seçin.";
                var products = await _db.Products.Where(p => p.StockQuantity > 0).ToListAsync();
                return View(products);
            }

            var order = new Order
            {
                UserId = CurrentUserId,
                CreatedAt = DateTime.UtcNow,
                Status = OrderStatus.Pending
            };

            _db.Orders.Add(order);
            await _db.SaveChangesAsync();

            for (int i = 0; i < productIds.Count; i++)
            {
                var product = await _db.Products.FindAsync(productIds[i]);
                if (product == null) continue;

                int qty = (quantities != null && quantities.TryGetValue(productIds[i], out int q)) ? Math.Max(1, q) : 1;

                _db.OrderItems.Add(new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = product.Id,
                    Quantity = qty,
                    Price = product.Price
                });

                product.StockQuantity -= qty;
            }

            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: /Orders/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var order = await _db.Orders
                .Where(o => o.Id == id && o.UserId == CurrentUserId)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync();

            if (order == null) return NotFound();

            return View(order);
        }

        // POST: /Orders/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var order = await _db.Orders
                .Where(o => o.Id == id && o.UserId == CurrentUserId)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync();

            if (order == null) return NotFound();

            // Stock geri qaytar
            foreach (var item in order.OrderItems)
            {
                if (item.Product != null)
                    item.Product.StockQuantity += item.Quantity;
            }

            _db.Orders.Remove(order);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}