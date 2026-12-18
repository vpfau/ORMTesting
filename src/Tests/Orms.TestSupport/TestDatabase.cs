using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Orms.Ef;
using Testcontainers.MsSql;

namespace Orms.TestSupport;

public sealed class TestDatabase : IAsyncDisposable
{
    private readonly MsSqlContainer _container = new MsSqlBuilder()
        .WithImage("mcr.microsoft.com/mssql/server:2022-latest")
        .Build();

    public string ConnectionString { get; private set; } = "";

    public async Task StartAsync()
    {
        await _container.StartAsync();

        // The container connection string uses sa and the master database; point it to OrmsDb.
        ConnectionString = new SqlConnectionStringBuilder(_container.GetConnectionString())
            { InitialCatalog = "OrmsDb" }.ConnectionString;

        // The EF migrations create the database and the schema.
        var options = new DbContextOptionsBuilder<OrmsDbContext>().UseSqlServer(ConnectionString).Options;
        await using (var context = new OrmsDbContext(options))
            await context.Database.MigrateAsync();

        // The same seed script as in docker compose.
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(
            await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "seed.sql")), connection);
        command.CommandTimeout = 300;
        await command.ExecuteNonQueryAsync();
    }

    public ValueTask DisposeAsync() => _container.DisposeAsync();
}
