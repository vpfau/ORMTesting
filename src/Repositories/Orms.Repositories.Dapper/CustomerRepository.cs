using Dapper;
using Microsoft.Data.SqlClient;
using Orms.Domain.Entities;

namespace Orms.Repositories.Dapper;

public class CustomerRepository(string connectionString) : IRepository<Customer>
{
    public async Task<Customer?> GetByIdAsync(int id)
    {
        await using var connection = new SqlConnection(connectionString);

        return await connection.QuerySingleOrDefaultAsync<Customer>(
            // language=tsql
            "select Id, Name, Email from dbo.Customers where Id = @Id",
            new { Id = id });
    }

    public async Task<List<Customer>> GetAllAsync()
    {
        await using var connection = new SqlConnection(connectionString);

        var customers = await connection.QueryAsync<Customer>(
            // language=tsql
            "SELECT Id, Name, Email FROM dbo.Customers ORDER BY Id");

        return customers.AsList();
    }
}
