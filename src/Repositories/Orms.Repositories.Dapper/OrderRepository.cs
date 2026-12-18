using Dapper;
using Orms.Abstractions;
using Microsoft.Data.SqlClient;
using Orms.Domain.Entities;

namespace Orms.Repositories.Dapper;

public class OrderRepository(string connectionString) : IRepository<Order>
{
    public async Task<Order?> GetByIdAsync(int id)
    {
        await using var connection = new SqlConnection(connectionString);

        return await connection.QuerySingleOrDefaultAsync<Order>(
            // language=tsql
            "SELECT Id, CustomerId, OrderedAt, Status FROM dbo.Orders WHERE Id = @id",
            new { id });
    }

    public async Task<List<Order>> GetAllAsync()
    {
        await using var connection = new SqlConnection(connectionString);

        var orders = await connection.QueryAsync<Order>(
            // language=tsql
            "SELECT Id, CustomerId, OrderedAt, Status FROM dbo.Orders ORDER BY Id");

        return orders.AsList();
    }

    public async Task<List<Order>> GetAllAsync(int skip, int take)
    {
        await using var connection = new SqlConnection(connectionString);

        var orders = await connection.QueryAsync<Order>(
            // language=tsql
            """
            SELECT Id, CustomerId, OrderedAt, Status
            FROM dbo.Orders
            ORDER BY Id
            OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY
            """,
            new { skip, take });

        return orders.AsList();
    }

    public async Task CreateAsync(Order order)
    {
        await using var connection = new SqlConnection(connectionString);

        order.Id = await connection.ExecuteScalarAsync<int>(
            // language=tsql
            """
            INSERT dbo.Orders (CustomerId, OrderedAt, Status)
            OUTPUT INSERTED.Id
            VALUES (@CustomerId, @OrderedAt, @Status)
            """,
            new { order.CustomerId, order.OrderedAt, order.Status });
    }

    public async Task<bool> UpdateAsync(Order order)
    {
        await using var connection = new SqlConnection(connectionString);

        var rows = await connection.ExecuteAsync(
            // language=tsql
            """
            UPDATE dbo.Orders
            SET CustomerId = @CustomerId, OrderedAt = @OrderedAt, Status = @Status
            WHERE Id = @Id
            """,
            new { order.Id, order.CustomerId, order.OrderedAt, order.Status });

        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await using var connection = new SqlConnection(connectionString);

        var rows = await connection.ExecuteAsync(
            // language=tsql
            "DELETE dbo.Orders WHERE Id = @id",
            new { id });

        return rows > 0;
    }
}
