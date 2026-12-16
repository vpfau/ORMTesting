using Dapper;
using Orms.Abstractions;
using Microsoft.Data.SqlClient;
using Orms.Domain.Entities;

namespace Orms.Dapper.Repositories;

public class OrderItemRepository(string connectionString) : IRepository<OrderItem>
{
    public async Task<OrderItem?> GetByIdAsync(int id)
    {
        await using var connection = new SqlConnection(connectionString);

        return await connection.QuerySingleOrDefaultAsync<OrderItem>(
            // language=tsql
            "SELECT Id, OrderId, ProductId, Quantity FROM dbo.OrderItems WHERE Id = @id",
            new { id });
    }

    public async Task<List<OrderItem>> GetAllAsync()
    {
        await using var connection = new SqlConnection(connectionString);

        var items = await connection.QueryAsync<OrderItem>(
            // language=tsql
            "SELECT Id, OrderId, ProductId, Quantity FROM dbo.OrderItems ORDER BY Id");

        return items.AsList();
    }

    public async Task<List<OrderItem>> GetAllAsync(int skip, int take)
    {
        await using var connection = new SqlConnection(connectionString);

        var items = await connection.QueryAsync<OrderItem>(
            // language=tsql
            """
            SELECT Id, OrderId, ProductId, Quantity
            FROM dbo.OrderItems
            ORDER BY Id
            OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY
            """,
            new { skip, take });

        return items.AsList();
    }

    public async Task CreateAsync(OrderItem item)
    {
        await using var connection = new SqlConnection(connectionString);

        item.Id = await connection.ExecuteScalarAsync<int>(
            // language=tsql
            """
            INSERT dbo.OrderItems (OrderId, ProductId, Quantity)
            OUTPUT INSERTED.Id
            VALUES (@OrderId, @ProductId, @Quantity)
            """,
            new { item.OrderId, item.ProductId, item.Quantity });
    }

    public async Task<bool> UpdateAsync(OrderItem item)
    {
        await using var connection = new SqlConnection(connectionString);

        var rows = await connection.ExecuteAsync(
            // language=tsql
            """
            UPDATE dbo.OrderItems
            SET OrderId = @OrderId, ProductId = @ProductId, Quantity = @Quantity
            WHERE Id = @Id
            """,
            new { item.Id, item.OrderId, item.ProductId, item.Quantity });

        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await using var connection = new SqlConnection(connectionString);

        var rows = await connection.ExecuteAsync(
            // language=tsql
            "DELETE dbo.OrderItems WHERE Id = @id",
            new { id });

        return rows > 0;
    }
}
