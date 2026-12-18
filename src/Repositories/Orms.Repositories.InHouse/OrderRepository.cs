using Orms.Abstractions;
using Orms.Domain.Entities;

namespace Orms.Repositories.InHouse;

public class OrderRepository(string connectionString) : IRepository<Order>
{
    public Task<Order?> GetByIdAsync(int id) => throw new NotImplementedException();

    public Task<List<Order>> GetAllAsync() => throw new NotImplementedException();

    public Task<List<Order>> GetAllAsync(int skip, int take) => throw new NotImplementedException();

    public Task CreateAsync(Order entity) => throw new NotImplementedException();

    public Task<bool> UpdateAsync(Order entity) => throw new NotImplementedException();

    public Task<bool> DeleteAsync(int id) => throw new NotImplementedException();
}
