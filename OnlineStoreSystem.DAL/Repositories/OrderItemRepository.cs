using Microsoft.EntityFrameworkCore;
using OnlineStoreSystem.DAL.Data;
using OnlineStoreSystem.DAL.Entities;
using OnlineStoreSystem.DAL.Repositories.Interfaces;

namespace OnlineStoreSystem.DAL.Repositories
{
    public class OrderItemRepository : IOrderItemRepository
    {
        private readonly AppDbContext _db;
        public OrderItemRepository(AppDbContext db) => _db = db;

        public async Task<IEnumerable<OrderItem>> GetByOrderIdAsync(int orderId) =>
            await _db.OrderItems
                .Where(oi => oi.OrderId == orderId)
                .Include(oi => oi.Product)
                .ToListAsync();

        public async Task AddAsync(OrderItem item) =>
            await _db.OrderItems.AddAsync(item);

        public async Task SaveChangesAsync() =>
            await _db.SaveChangesAsync();
    }
}
