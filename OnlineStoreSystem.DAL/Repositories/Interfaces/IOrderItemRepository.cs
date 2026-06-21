using OnlineStoreSystem.DAL.Entities;

namespace OnlineStoreSystem.DAL.Repositories.Interfaces
{
    public interface IOrderItemRepository
    {
        Task<IEnumerable<OrderItem>> GetByOrderIdAsync(int orderId);
        Task AddAsync(OrderItem item);
        Task SaveChangesAsync();
    }
}
