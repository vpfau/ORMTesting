using Microsoft.EntityFrameworkCore;
using Orms.Abstractions;
using Orms.Domain.Entities;

namespace Orms.Ef.Repositories;

// AsNoTracking is intentionally not decided yet: see the open question before the benchmarks.
public class OrderRepository(OrmsDbContext context) : IRepository<Order>
{
    public Task<Order?> GetByIdAsync(int id)
        => context.Orders.FirstOrDefaultAsync(o => o.Id == id);

    public Task<List<Order>> GetAllAsync()
        => context.Orders.OrderBy(o => o.Id).ToListAsync();

    public Task<List<Order>> GetAllAsync(int skip, int take)
        => context.Orders.OrderBy(o => o.Id).Skip(skip).Take(take).ToListAsync();

    public async Task CreateAsync(Order order)
    {
        context.Orders.Add(order);
        await context.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(Order order)
    {
        var rows = await context.Orders
            .Where(o => o.Id == order.Id)
            .ExecuteUpdateAsync(s => s
                .SetProperty(o => o.CustomerId, order.CustomerId)
                .SetProperty(o => o.OrderedAt, order.OrderedAt)
                .SetProperty(o => o.Status, order.Status));

        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var rows = await context.Orders.Where(o => o.Id == id).ExecuteDeleteAsync();

        return rows > 0;
    }
}
