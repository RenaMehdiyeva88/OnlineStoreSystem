using System.Collections.Generic;
using OnlineStoreSystem.BLL.DTOs.Request;
using OnlineStoreSystem.BLL.DTOs.Response;

namespace OnlineStoreSystem.BLL.Services.Interfaces
{
    public interface IOrderService
    {
        Task<OrderResponse> CreateAsync(int userId, CreateOrderRequest request);
        Task<IEnumerable<OrderSummaryResponse>> GetMyOrdersAsync(int userId);
        Task<OrderResponse> GetDetailsAsync(int orderId, int userId);
        Task DeleteAsync(int orderId, int userId);
    }
}
