using Orms.Abstractions;
using Orms.Domain.Entities;
using Orms.InHouse;

namespace Orms.Repositories.InHouse;

public class CustomerRepository(string connectionString) : Repository<Customer>(connectionString), ICustomerRepository
{
    public Task<Customer?> GetWithOrdersAsync(int id) => throw new NotImplementedException();
}
