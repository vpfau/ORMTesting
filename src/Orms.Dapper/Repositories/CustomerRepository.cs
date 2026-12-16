using Dapper;
using Orms.Abstractions;
using Microsoft.Data.SqlClient;
using Orms.Domain.Entities;

namespace Orms.Dapper.Repositories;

public class CustomerRepository(string connectionString) : ICustomerRepository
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

    public async Task<List<Customer>> GetAllAsync(int skip, int take)
    {
        await using var connection = new SqlConnection(connectionString);

        var customers = await connection.QueryAsync<Customer>(
            // language=tsql
            """
            SELECT Id, Name, Email
            FROM dbo.Customers
            ORDER BY Id
            OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY
            """,
            new { skip, take });

        return customers.AsList();
    }

    public async Task CreateAsync(Customer customer)
    {
        await using var connection = new SqlConnection(connectionString);

        customer.Id = await connection.ExecuteScalarAsync<int>(
            // language=tsql
            """
            INSERT dbo.Customers (Name, Email)
            OUTPUT INSERTED.Id
            VALUES (@Name, @Email)
            """,
            new { customer.Name, customer.Email });
    }

    public async Task<bool> UpdateAsync(Customer customer)
    {
        await using var connection = new SqlConnection(connectionString);

        var rows = await connection.ExecuteAsync(
            // language=tsql
            "UPDATE dbo.Customers SET Name = @Name, Email = @Email WHERE Id = @Id",
            new { customer.Id, customer.Name, customer.Email });

        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await using var connection = new SqlConnection(connectionString);

        var rows = await connection.ExecuteAsync(
            // language=tsql
            "DELETE dbo.Customers WHERE Id = @id",
            new { id });

        return rows > 0;
    }

    public async Task<Customer?> GetWithOrdersAsync(int id)
    {
        await using var connection = new SqlConnection(connectionString);

        Customer? result = null;

        await connection.QueryAsync<Customer, Order, Customer>(
            // language=tsql
            """
            SELECT 
                c.Id, c.Name, c.Email,
                o.Id, o.CustomerId, o.OrderedAt, o.Status
            FROM dbo.Customers AS c
            LEFT OUTER JOIN dbo.Orders AS o ON o.CustomerId = c.Id
            WHERE c.Id = @id
            """,
            (customer, order) =>
            {
                result ??= customer;

                // ReSharper disable once ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
                if (order is not null)
                    result.Orders.Add(order);

                return result;
            },
            new { id });

        return result;
    }
}
