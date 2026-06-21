using Microsoft.EntityFrameworkCore;
using OnlineStoreSystem.DAL.Data;
using OnlineStoreSystem.DAL.Entities;
using OnlineStoreSystem.DAL.Repositories.Interfaces;

namespace OnlineStoreSystem.DAL.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext _db;
        public OrderRepository(AppDbContext db) => _db = db;

        public async Task<IEnumerable<Order>> GetByUserIdAsync(int userId) =>
            await _db.Orders
                .Where(o => o.UserId == userId)
                .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

        // Ownership check — userId uyğun gəlməsə null qaytarır
        public async Task<Order?> GetWithItemsByIdAndUserIdAsync(int orderId, int userId) =>
            await _db.Orders
                .Where(o => o.Id == orderId && o.UserId == userId)
                .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync();

        public async Task AddAsync(Order order) =>
            await _db.Orders.AddAsync(order);

        public void Delete(Order order) =>
            _db.Orders.Remove(order);

        public async Task SaveChangesAsync() =>
            await _db.SaveChangesAsync();
    }
}
