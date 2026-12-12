namespace Orms.Domain.Entities;

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public DateTime OrderedAt { get; set; }
    public OrderStatus Status { get; set; }

    public List<OrderItem> Items { get; set; } = [];
}
