
namespace Ecommerce.Domain.Entities;

public class Order
{
    public int Id { get; set; } // Primary Key

    public int UserId { get; set; }

    public decimal TotalPrice { get; set; }

    public OrderStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }

    // Navigation property
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
