using Orms.TestSupport;
using Shouldly;
using Xunit;

namespace Orms.Tests;

// The same read operations on every ORM. The seed data: 10000 customers, 25 products, 15000 orders, 30000 items.
public class ReadTests(DatabaseFixture database)
{
    public static TheoryData<OrmRepositories.Orm> Orms => new(Enum.GetValues<OrmRepositories.Orm>());

    private OrmRepositories Repositories(OrmRepositories.Orm orm) => OrmRepositories.Create(orm, database.ConnectionString);

    [Theory, MemberData(nameof(Orms))]
    public async Task GetAll_ReturnsAllSeededRows(OrmRepositories.Orm orm)
    {
        var repositories = Repositories(orm);

        (await repositories.Customers.GetAllAsync()).Count.ShouldBe(10_000);
        (await repositories.Products.GetAllAsync()).Count.ShouldBe(25);
        (await repositories.Orders.GetAllAsync()).Count.ShouldBe(15_000);
        (await repositories.OrderItems.GetAllAsync()).Count.ShouldBe(30_000);
    }

    [Theory, MemberData(nameof(Orms))]
    public async Task GetAll_ReturnsKnownSeedRows(OrmRepositories.Orm orm)
    {
        var repositories = Repositories(orm);

        var customers = await repositories.Customers.GetAllAsync();
        customers[0].Name.ShouldBe("Customer 1");
        customers[0].Email.ShouldBe("customer1@example.com");
        customers[9999].Name.ShouldBe("Customer 10000");

        var products = await repositories.Products.GetAllAsync();
        products[0].Name.ShouldBe("Product 01");
        products[0].Description.ShouldBe("Description of product 1");
        products[0].Price.ShouldBe(42.13m);
        products[2].Description.ShouldBeNull();   // every third product has no description
    }

    [Theory, MemberData(nameof(Orms))]
    public async Task GetById_ReturnsTheSameRowAsGetAll(OrmRepositories.Orm orm)
    {
        var repositories = Repositories(orm);

        var customers = await repositories.Customers.GetAllAsync();
        (await repositories.Customers.GetByIdAsync(customers[1234].Id)).ShouldBeEquivalentTo(customers[1234]);

        var products = await repositories.Products.GetAllAsync();
        (await repositories.Products.GetByIdAsync(products[3].Id)).ShouldBeEquivalentTo(products[3]);

        var orders = await repositories.Orders.GetAllAsync();
        (await repositories.Orders.GetByIdAsync(orders[7777].Id)).ShouldBeEquivalentTo(orders[7777]);

        var items = await repositories.OrderItems.GetAllAsync();
        (await repositories.OrderItems.GetByIdAsync(items[15555].Id)).ShouldBeEquivalentTo(items[15555]);
    }

    [Theory, MemberData(nameof(Orms))]
    public async Task GetById_MissingId_ReturnsNull(OrmRepositories.Orm orm)
    {
        var repositories = Repositories(orm);

        (await repositories.Customers.GetByIdAsync(-1)).ShouldBeNull();
        (await repositories.Products.GetByIdAsync(-1)).ShouldBeNull();
        (await repositories.Orders.GetByIdAsync(-1)).ShouldBeNull();
        (await repositories.OrderItems.GetByIdAsync(-1)).ShouldBeNull();
    }

    [Theory]
    [InlineData(OrmRepositories.Orm.Ef)]
    [InlineData(OrmRepositories.Orm.InHouse)]
    public async Task GetAll_ReturnsTheSameDataAsDapper(OrmRepositories.Orm orm)
    {
        var dapper = Repositories(OrmRepositories.Orm.Dapper);
        var other = Repositories(orm);

        (await other.Customers.GetAllAsync()).ShouldBeEquivalentTo(await dapper.Customers.GetAllAsync());
        (await other.Products.GetAllAsync()).ShouldBeEquivalentTo(await dapper.Products.GetAllAsync());
        (await other.Orders.GetAllAsync()).ShouldBeEquivalentTo(await dapper.Orders.GetAllAsync());
        (await other.OrderItems.GetAllAsync()).ShouldBeEquivalentTo(await dapper.OrderItems.GetAllAsync());
    }
}
