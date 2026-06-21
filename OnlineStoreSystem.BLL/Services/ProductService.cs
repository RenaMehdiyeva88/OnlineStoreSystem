using System.Collections.Generic;
using System.Linq;
using OnlineStoreSystem.DAL.Repositories.Interfaces;
using OnlineStoreSystem.BLL.DTOs.Response;
using OnlineStoreSystem.BLL.Services.Interfaces;

namespace OnlineStoreSystem.BLL.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;
        public ProductService(IProductRepository repo) => _repo = repo;

        public async Task<IEnumerable<ProductResponse>> GetAllAsync()
        {
            var products = await _repo.GetAllAsync();
            return products.Select(p => new ProductResponse
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                StockQuantity = p.StockQuantity
            });
        }

        public async Task<ProductResponse> GetByIdAsync(int id)
        {
            var p = await _repo.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Məhsul tapılmadı. ID: {id}");
            return new ProductResponse { Id = p.Id, Name = p.Name, Price = p.Price, StockQuantity = p.StockQuantity };
        }
    }

}
