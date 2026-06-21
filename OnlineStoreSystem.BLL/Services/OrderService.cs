using System.Collections.Generic;
using System.Linq;
using OnlineStoreSystem.DAL.Repositories.Interfaces;
using OnlineStoreSystem.BLL.DTOs.Request;
using OnlineStoreSystem.BLL.DTOs.Response;
using OnlineStoreSystem.DAL.Entities;
using OnlineStoreSystem.DAL.Enums;
using OnlineStoreSystem.BLL.Services.Interfaces;

namespace OnlineStoreSystem.BLL.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepo;
        private readonly IOrderItemRepository _orderItemRepo;
        private readonly IProductRepository _productRepo;

        public OrderService(
            IOrderRepository orderRepo,
            IOrderItemRepository orderItemRepo,
            IProductRepository productRepo)
        {
            _orderRepo = orderRepo;
            _orderItemRepo = orderItemRepo;
            _productRepo = productRepo;
        }

        public async Task<OrderResponse> CreateAsync(int userId, CreateOrderRequest request)
        {
            if (request.Items == null || request.Items.Count == 0)
                throw new ArgumentException("Sifariş ən azı bir məhsul ehtiva etməlidir.");

            var order = new Order
            {
                UserId = userId,
                CreatedAt = DateTime.UtcNow,
                Status = OrderStatus.Pending,
                OrderItems = new List<OrderItem>()
            };

            foreach (var item in request.Items)
            {
                var product = await _productRepo.GetByIdAsync(item.ProductId)
                    ?? throw new KeyNotFoundException($"Məhsul tapılmadı. ID: {item.ProductId}");

                if (product.StockQuantity < item.Quantity)
                    throw new InvalidOperationException(
                        $"'{product.Name}' məhsulundan yalnız {product.StockQuantity} ədəd mövcuddur.");

                product.StockQuantity -= item.Quantity;
                _productRepo.Update(product);

                order.OrderItems.Add(new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    Price = product.Price,
                    Product = product
                });
            }

            await _orderRepo.AddAsync(order);
            await _orderRepo.SaveChangesAsync();

            return Map(order);
        }

        public async Task<IEnumerable<OrderSummaryResponse>> GetMyOrdersAsync(int userId)
        {
            var orders = await _orderRepo.GetByUserIdAsync(userId);
            return orders.Select(o => new OrderSummaryResponse
            {
                Id = o.Id,
                CreatedAt = o.CreatedAt,
                Status = o.Status.ToString(),
                TotalAmount = o.OrderItems.Sum(i => i.Quantity * i.Price),
                ItemCount = o.OrderItems.Sum(i => i.Quantity)
            });
        }

        public async Task<OrderResponse> GetDetailsAsync(int orderId, int userId)
        {
            var order = await _orderRepo.GetWithItemsByIdAndUserIdAsync(orderId, userId)
                ?? throw new KeyNotFoundException("Sifariş tapılmadı və ya sizə aid deyil.");
            return Map(order);
        }

        public async Task DeleteAsync(int orderId, int userId)
        {
            var order = await _orderRepo.GetWithItemsByIdAndUserIdAsync(orderId, userId)
                ?? throw new KeyNotFoundException("Sifariş tapılmadı və ya sizə aid deyil.");

            if (order.Status != OrderStatus.Pending)
                throw new InvalidOperationException("Yalnız 'Pending' statusundakı sifarişlər silinə bilər.");

            foreach (var item in order.OrderItems)
            {
                var product = await _productRepo.GetByIdAsync(item.ProductId);
                if (product is not null)
                {
                    product.StockQuantity += item.Quantity;
                    _productRepo.Update(product);
                }
            }

            _orderRepo.Delete(order);
            await _orderRepo.SaveChangesAsync();
        }

        private static OrderResponse Map(Order o) => new()
        {
            Id = o.Id,
            CreatedAt = o.CreatedAt,
            Status = o.Status.ToString(),
            TotalAmount = o.OrderItems.Sum(i => i.Quantity * i.Price),
            Items = o.OrderItems.Select(i => new OrderItemResponse
            {
                Id = i.Id,
                ProductId = i.ProductId,
                ProductName = i.Product?.Name ?? string.Empty,
                Quantity = i.Quantity,
                UnitPrice = i.Price
            }).ToList()
        };
    }

}
