using Microsoft.EntityFrameworkCore;
using Orms.Abstractions;
using Orms.Domain.Entities;
using Orms.Ef;

namespace Orms.Repositories.Ef;

public class CustomerRepository(OrmsDbContext context) : ICustomerRepository
{
    public Task<Customer?> GetByIdAsync(int id)
        => context.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);

    public Task<List<Customer>> GetAllAsync()
        => context.Customers.AsNoTracking().OrderBy(c => c.Id).ToListAsync();

    public Task<List<Customer>> GetAllAsync(int skip, int take)
        => context.Customers.AsNoTracking().OrderBy(c => c.Id).Skip(skip).Take(take).ToListAsync();

    public async Task CreateAsync(Customer customer)
    {
        context.Customers.Add(customer);
        await context.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(Customer customer)
    {
        var rows = await context.Customers
            .Where(c => c.Id == customer.Id)
            .ExecuteUpdateAsync(s => s
                .SetProperty(c => c.Name, customer.Name)
                .SetProperty(c => c.Email, customer.Email));

        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var rows = await context.Customers.Where(c => c.Id == id).ExecuteDeleteAsync();

        return rows > 0;
    }

    public Task<Customer?> GetWithOrdersAsync(int id)
        => context.Customers.AsNoTracking().Include(c => c.Orders).FirstOrDefaultAsync(c => c.Id == id);
}
