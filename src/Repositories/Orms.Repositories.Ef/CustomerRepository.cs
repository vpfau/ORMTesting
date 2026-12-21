using Microsoft.EntityFrameworkCore;
using Orms.Domain.Entities;
using Orms.Ef;

namespace Orms.Repositories.Ef;

public class CustomerRepository(OrmsDbContext context) : IRepository<Customer>
{
    public Task<Customer?> GetByIdAsync(int id) =>
        context.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);

    public Task<List<Customer>> GetAllAsync() => 
        context.Customers.AsNoTracking().OrderBy(c => c.Id).ToListAsync();
}
