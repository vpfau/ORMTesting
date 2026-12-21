using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using Orms.Domain.Entities;
using Orms.TestSupport;

namespace Orms.Benchmarks;

[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByMethod)]
public class ReadBenchmarks
{
    private OrmRepositories _repositories = null!;

    [Params(
        OrmRepositories.Orm.Dapper,
        OrmRepositories.Orm.Ef,
        OrmRepositories.Orm.InHouse)]
    public OrmRepositories.Orm Orm { get; set; }

    [GlobalSetup]
    public void Setup() => _repositories = OrmRepositories.Create(Orm, Environment.GetEnvironmentVariable("ORMS_BENCH_CONNECTION")!);

    [Benchmark] public Task<List<Customer>> GetAllCustomers() => _repositories.Customers.GetAllAsync();      // 10,000 rows
    [Benchmark] public Task<List<Product>> GetAllProducts() => _repositories.Products.GetAllAsync();         // 25 rows
    [Benchmark] public Task<List<Order>> GetAllOrders() => _repositories.Orders.GetAllAsync();               // 15,000 rows
    [Benchmark] public Task<List<OrderItem>> GetAllOrderItems() => _repositories.OrderItems.GetAllAsync();   // 30,000 rows
    [Benchmark] public Task<Customer?> GetCustomerById() => _repositories.Customers.GetByIdAsync(5000);
}
