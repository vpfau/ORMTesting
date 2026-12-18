using Orms.Abstractions;
using Orms.Domain.Entities;

namespace Orms.Repositories.InHouse;

public class CustomerRepository(string connectionString) : ICustomerRepository
{
    public Task<Customer?> GetByIdAsync(int id) => throw new NotImplementedException();

    public Task<List<Customer>> GetAllAsync() => throw new NotImplementedException();

    public Task<List<Customer>> GetAllAsync(int skip, int take) => throw new NotImplementedException();

    public Task CreateAsync(Customer entity) => throw new NotImplementedException();

    public Task<bool> UpdateAsync(Customer entity) => throw new NotImplementedException();

    public Task<bool> DeleteAsync(int id) => throw new NotImplementedException();

    public Task<Customer?> GetWithOrdersAsync(int id) => throw new NotImplementedException();
}
