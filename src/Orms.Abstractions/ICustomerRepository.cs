using Orms.Domain.Entities;

namespace Orms.Abstractions;

public interface ICustomerRepository : IRepository<Customer>
{
    Task<Customer?> GetWithOrdersAsync(int id);
}