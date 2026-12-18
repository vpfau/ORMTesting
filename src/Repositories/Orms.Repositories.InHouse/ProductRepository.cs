using Orms.Abstractions;
using Orms.Domain.Entities;

namespace Orms.Repositories.InHouse;

public class ProductRepository(string connectionString) : IRepository<Product>
{
    public Task<Product?> GetByIdAsync(int id) => throw new NotImplementedException();

    public Task<List<Product>> GetAllAsync() => throw new NotImplementedException();

    public Task<List<Product>> GetAllAsync(int skip, int take) => throw new NotImplementedException();

    public Task CreateAsync(Product entity) => throw new NotImplementedException();

    public Task<bool> UpdateAsync(Product entity) => throw new NotImplementedException();

    public Task<bool> DeleteAsync(int id) => throw new NotImplementedException();
}
