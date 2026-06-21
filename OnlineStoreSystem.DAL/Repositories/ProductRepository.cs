using OnlineStoreSystem.DAL.Data;
using OnlineStoreSystem.DAL.Entities;
using OnlineStoreSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace OnlineStoreSystem.DAL.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _db;
        public ProductRepository(AppDbContext db) => _db = db;

        public async Task<IEnumerable<Product>> GetAllAsync() =>
            await _db.Products.ToListAsync();

        public async Task<Product?> GetByIdAsync(int id) =>
            await _db.Products.FindAsync(id);

        public void Update(Product product) =>
            _db.Products.Update(product);

        public async Task SaveChangesAsync() =>
            await _db.SaveChangesAsync();
    }
}
