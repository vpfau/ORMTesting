using Microsoft.EntityFrameworkCore;
using Orms.Repositories;
using Orms.Domain.Entities;
using Orms.Ef;
using DapperRepos = Orms.Repositories.Dapper;
using EfRepos = Orms.Repositories.Ef;
using InHouseRepos = Orms.Repositories.InHouse;

namespace Orms.TestSupport;

// The four repositories of one ORM. Tests pick the ORM by name and run the same checks on each.
public sealed class OrmRepositories
{
    public enum Orm
    {
        Dapper,
        Ef,
        InHouse
    }

    public required IRepository<Customer> Customers { get; init; }
    public required IRepository<Product> Products { get; init; }
    public required IRepository<Order> Orders { get; init; }
    public required IRepository<OrderItem> OrderItems { get; init; }

    public static OrmRepositories Create(Orm orm, string connectionString) => orm switch
    {
        Orm.Dapper => CreateDapper(connectionString),
        Orm.Ef => CreateEf(connectionString),
        Orm.InHouse => CreateInHouse(connectionString),
        _ => throw new ArgumentException($"Unknown ORM '{orm}'.", nameof(orm)),
    };

    private static OrmRepositories CreateDapper(string connectionString) =>
        new OrmRepositories
        {
            Customers = new DapperRepos.CustomerRepository(connectionString),
            Products = new DapperRepos.ProductRepository(connectionString),
            Orders = new DapperRepos.OrderRepository(connectionString),
            OrderItems = new DapperRepos.OrderItemRepository(connectionString),
        };

    // The EF repositories share one context, as they would in a request. They only read, with AsNoTracking.
    private static OrmRepositories CreateEf(string connectionString)
    {
        var options = new DbContextOptionsBuilder<OrmsDbContext>().UseSqlServer(connectionString).Options;
        var context = new OrmsDbContext(options);

        return new OrmRepositories
        {
            Customers = new EfRepos.CustomerRepository(context),
            Products = new EfRepos.ProductRepository(context),
            Orders = new EfRepos.OrderRepository(context),
            OrderItems = new EfRepos.OrderItemRepository(context),
        };
    }

    private static OrmRepositories CreateInHouse(string connectionString) =>
        new OrmRepositories
        {
            Customers = new InHouseRepos.CustomerRepository(connectionString),
            Products = new InHouseRepos.ProductRepository(connectionString),
            Orders = new InHouseRepos.OrderRepository(connectionString),
            OrderItems = new InHouseRepos.OrderItemRepository(connectionString),
        };
}
