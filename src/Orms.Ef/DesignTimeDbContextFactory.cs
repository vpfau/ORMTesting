using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Orms.Ef;

/// <summary>
/// Used by `dotnet ef` and the migrator. Connects as the admin user (db_owner) because migrations change the schema.
/// Override the whole string with ORMS_ADMIN_CONNECTION, otherwise it is built from the DB_* variables of .env.
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<OrmsDbContext>
{
    public OrmsDbContext CreateDbContext(string[] args)
    {
        var connection = Environment.GetEnvironmentVariable("ORMS_ADMIN_CONNECTION")
            ?? $"Server={Env("DB_HOST", "localhost")},{Env("MSSQL_PORT", "1433")};" +
               $"Database={Env("DB_NAME", "OrmsDb")};" +
               $"User Id={Env("DB_ADMIN_USER", "orms_admin")};Password={Env("DB_ADMIN_PASSWORD", "")};" +
               "TrustServerCertificate=True";

        var options = new DbContextOptionsBuilder<OrmsDbContext>().UseSqlServer(connection).Options;
        return new OrmsDbContext(options);
    }

    private static string Env(string name, string fallback)
        => Environment.GetEnvironmentVariable(name) ?? fallback;
}
