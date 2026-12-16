using Dapper;
using Orms.Abstractions;
using Microsoft.Data.SqlClient;
using Orms.Domain.Entities;

namespace Orms.Dapper.Repositories;

public class ProductRepository(string connectionString) : IRepository<Product>
{
    public async Task<Product?> GetByIdAsync(int id)
    {
        await using var connection = new SqlConnection(connectionString);

        return await connection.QuerySingleOrDefaultAsync<Product>(
            // language=tsql
            "SELECT Id, Name, Description, Price FROM dbo.Products WHERE Id = @id",
            new { id });
    }

    public async Task<List<Product>> GetAllAsync()
    {
        await using var connection = new SqlConnection(connectionString);

        var products = await connection.QueryAsync<Product>(
            // language=tsql
            "SELECT Id, Name, Description, Price FROM dbo.Products ORDER BY Id");

        return products.AsList();
    }

    public async Task<List<Product>> GetAllAsync(int skip, int take)
    {
        await using var connection = new SqlConnection(connectionString);

        var products = await connection.QueryAsync<Product>(
            // language=tsql
            """
            SELECT Id, Name, Description, Price
            FROM dbo.Products
            ORDER BY Id
            OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY
            """,
            new { skip, take });

        return products.AsList();
    }

    public async Task CreateAsync(Product product)
    {
        await using var connection = new SqlConnection(connectionString);

        product.Id = await connection.ExecuteScalarAsync<int>(
            // language=tsql
            """
            INSERT dbo.Products (Name, Description, Price)
            OUTPUT INSERTED.Id
            VALUES (@Name, @Description, @Price)
            """,
            new { product.Name, product.Description, product.Price });
    }

    public async Task<bool> UpdateAsync(Product product)
    {
        await using var connection = new SqlConnection(connectionString);

        var rows = await connection.ExecuteAsync(
            // language=tsql
            """
            UPDATE dbo.Products
            SET Name = @Name, Description = @Description, Price = @Price
            WHERE Id = @Id
            """,
            new { product.Id, product.Name, product.Description, product.Price });

        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await using var connection = new SqlConnection(connectionString);

        var rows = await connection.ExecuteAsync(
            // language=tsql
            "DELETE dbo.Products WHERE Id = @id",
            new { id });

        return rows > 0;
    }
}
