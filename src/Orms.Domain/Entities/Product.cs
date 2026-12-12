namespace Orms.Domain.Entities;

public class Product
{
    public int Id { get; set; }
    public required string Name { get; init; }
    public string? Description { get; set; }
    public required decimal Price { get; init; }
}
