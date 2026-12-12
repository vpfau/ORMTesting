namespace Orms.Domain.Entities;

public class Customer
{
    public int Id { get; set; }
    public required string Name { get; init; }
    public required string Email { get; init; }

    public List<Order> Orders { get; set; } = [];
}
