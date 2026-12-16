using Microsoft.EntityFrameworkCore;
using Orms.Abstractions;
using Orms.Domain.Entities;

namespace Orms.Ef.Repositories;

// AsNoTracking is intentionally not decided yet: see the open question before the benchmarks.
public class OrderItemRepository(OrmsDbContext context) : IRepository<OrderItem>
{
    public Task<OrderItem?> GetByIdAsync(int id)
        => context.OrderItems.FirstOrDefaultAsync(i => i.Id == id);

    public Task<List<OrderItem>> GetAllAsync()
        => context.OrderItems.OrderBy(i => i.Id).ToListAsync();

    public Task<List<OrderItem>> GetAllAsync(int skip, int take)
        => context.OrderItems.OrderBy(i => i.Id).Skip(skip).Take(take).ToListAsync();

    public async Task CreateAsync(OrderItem item)
    {
        context.OrderItems.Add(item);
        await context.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(OrderItem item)
    {
        var rows = await context.OrderItems
            .Where(i => i.Id == item.Id)
            .ExecuteUpdateAsync(s => s
                .SetProperty(i => i.OrderId, item.OrderId)
                .SetProperty(i => i.ProductId, item.ProductId)
                .SetProperty(i => i.Quantity, item.Quantity));

        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var rows = await context.OrderItems.Where(i => i.Id == id).ExecuteDeleteAsync();

        return rows > 0;
    }
}
