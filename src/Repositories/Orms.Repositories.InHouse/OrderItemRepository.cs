using Orms.Abstractions;
using Orms.Domain.Entities;

namespace Orms.Repositories.InHouse;

public class OrderItemRepository(string connectionString) : IRepository<OrderItem>
{
    public Task<OrderItem?> GetByIdAsync(int id) => throw new NotImplementedException();

    public Task<List<OrderItem>> GetAllAsync() => throw new NotImplementedException();

    public Task<List<OrderItem>> GetAllAsync(int skip, int take) => throw new NotImplementedException();

    public Task CreateAsync(OrderItem entity) => throw new NotImplementedException();

    public Task<bool> UpdateAsync(OrderItem entity) => throw new NotImplementedException();

    public Task<bool> DeleteAsync(int id) => throw new NotImplementedException();
}
