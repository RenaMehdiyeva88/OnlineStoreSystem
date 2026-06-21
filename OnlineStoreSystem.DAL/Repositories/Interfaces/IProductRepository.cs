using OnlineStoreSystem.DAL.Entities;

namespace OnlineStoreSystem.DAL.Repositories.Interfaces
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        void Update(Product product);
        Task SaveChangesAsync();
    }
}
