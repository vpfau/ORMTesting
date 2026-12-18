using System.Data;
using Microsoft.Data.SqlClient;
using Orms.Abstractions;
using Orms.InHouse;

namespace Orms.Repositories.InHouse;

public abstract class Repository<T>(string connectionString) : IRepository<T> where T : class
{
    public async Task<T?> GetByIdAsync(int id)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(EntityMap<T>.SelectById, connection);
        command.Parameters.Add("@id", SqlDbType.Int).Value = id;

        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? RecordFactory<T>.Create(reader) : null;
    }

    public async Task<List<T>> GetAllAsync()
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(EntityMap<T>.SelectAll, connection);
        await using var reader = await command.ExecuteReaderAsync();

        var index = ColumnIndex<T>.For(reader);
        var result = new List<T>();
        while (await reader.ReadAsync())
            result.Add(RecordFactory<T>.Create(reader, index));

        return result;
    }

    public Task<List<T>> GetAllAsync(int skip, int take) => throw new NotImplementedException();
    public Task CreateAsync(T entity) => throw new NotImplementedException();
    public Task<bool> UpdateAsync(T entity) => throw new NotImplementedException();
    public Task<bool> DeleteAsync(int id) => throw new NotImplementedException();
}
