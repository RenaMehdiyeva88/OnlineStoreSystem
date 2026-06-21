using System.Collections.Generic;
using OnlineStoreSystem.BLL.DTOs.Response;

namespace OnlineStoreSystem.BLL.Services.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductResponse>> GetAllAsync();
        Task<ProductResponse> GetByIdAsync(int id);
    }
}
