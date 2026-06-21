using OnlineStoreSystem.DAL.Entities;

namespace OnlineStoreSystem.DAL.Repositories.Interfaces
{
    public interface IOrderRepository
    {
        Task<IEnumerable<Order>> GetByUserIdAsync(int userId);
        Task<Order?> GetWithItemsByIdAndUserIdAsync(int orderId, int userId);
        Task AddAsync(Order order);
        void Delete(Order order);
        Task SaveChangesAsync();
    }
}
