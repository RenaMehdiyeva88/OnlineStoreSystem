using System.ComponentModel.DataAnnotations;

namespace OnlineStoreSystem.BLL.DTOs.Request;

public class CreateOrderRequest
{
    [Required]
    [MinLength(1, ErrorMessage = "Sifariş ən azı bir məhsul ehtiva etməlidir.")]
    public List<OrderItemRequest> Items { get; set; } = new();
}

public class OrderItemRequest
{
    [Required]
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Required]
    [Range(1, 1000)]
    public int Quantity { get; set; }
}
