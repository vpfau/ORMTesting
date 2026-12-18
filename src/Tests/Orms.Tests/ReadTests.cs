using Xunit;

namespace Orms.Tests;

// The same read operations on every ORM. The seed data: 10000 customers, 25 products, 15000 orders, 30000 items.
public class ReadTests(DatabaseFixture database)
{
    public static TheoryData<string> Orms => new(OrmRepositories.Names);

    private OrmRepositories Repositories(string orm) => OrmRepositories.Create(orm, database.ConnectionString);

    [Theory, MemberData(nameof(Orms))]
    public async Task GetAll_ReturnsAllSeededRows(string orm)
    {
        var repositories = Repositories(orm);

        Assert.Equal(10_000, (await repositories.Customers.GetAllAsync()).Count);
        Assert.Equal(25, (await repositories.Products.GetAllAsync()).Count);
        Assert.Equal(15_000, (await repositories.Orders.GetAllAsync()).Count);
        Assert.Equal(30_000, (await repositories.OrderItems.GetAllAsync()).Count);
    }

    [Theory, MemberData(nameof(Orms))]
    public async Task GetById_ReturnsTheSameRowAsGetAll(string orm)
    {
        var repositories = Repositories(orm);

        var customers = await repositories.Customers.GetAllAsync();
        EntityAssert.SameRow(customers[1234], await repositories.Customers.GetByIdAsync(customers[1234].Id));

        var products = await repositories.Products.GetAllAsync();
        EntityAssert.SameRow(products[3], await repositories.Products.GetByIdAsync(products[3].Id));

        var orders = await repositories.Orders.GetAllAsync();
        EntityAssert.SameRow(orders[7777], await repositories.Orders.GetByIdAsync(orders[7777].Id));

        var items = await repositories.OrderItems.GetAllAsync();
        EntityAssert.SameRow(items[15555], await repositories.OrderItems.GetByIdAsync(items[15555].Id));
    }

    [Theory, MemberData(nameof(Orms))]
    public async Task GetById_MissingId_ReturnsNull(string orm)
    {
        var repositories = Repositories(orm);

        Assert.Null(await repositories.Customers.GetByIdAsync(-1));
        Assert.Null(await repositories.Products.GetByIdAsync(-1));
        Assert.Null(await repositories.Orders.GetByIdAsync(-1));
        Assert.Null(await repositories.OrderItems.GetByIdAsync(-1));
    }

    [Theory]
    [InlineData("Ef")]
    [InlineData("InHouse")]
    public async Task GetAll_ReturnsTheSameDataAsDapper(string orm)
    {
        var dapper = Repositories("Dapper");
        var other = Repositories(orm);

        EntityAssert.SameRows(await dapper.Customers.GetAllAsync(), await other.Customers.GetAllAsync());
        EntityAssert.SameRows(await dapper.Products.GetAllAsync(), await other.Products.GetAllAsync());
        EntityAssert.SameRows(await dapper.Orders.GetAllAsync(), await other.Orders.GetAllAsync());
        EntityAssert.SameRows(await dapper.OrderItems.GetAllAsync(), await other.OrderItems.GetAllAsync());
    }
}
