using Microsoft.EntityFrameworkCore;
using Orms.Domain.Entities;

namespace Orms.Ef;

public class OrmsDbContext(DbContextOptions<OrmsDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
        => modelBuilder.ApplyConfigurationsFromAssembly(typeof(OrmsDbContext).Assembly);
}
