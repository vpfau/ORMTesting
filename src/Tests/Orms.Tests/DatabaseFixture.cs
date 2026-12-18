using Orms.TestSupport;
using Xunit;

[assembly: AssemblyFixture(typeof(Orms.Tests.DatabaseFixture))]

namespace Orms.Tests;

// One SQL Server container for the whole test run. Test classes get it through their constructor.
public sealed class DatabaseFixture : IAsyncLifetime
{
    private readonly TestDatabase _database = new();

    public string ConnectionString => _database.ConnectionString;

    public async ValueTask InitializeAsync() => await _database.StartAsync();

    public async ValueTask DisposeAsync() => await _database.DisposeAsync();
}
