using Microsoft.EntityFrameworkCore;
using Orms.Domain.Entities;
using Orms.Ef;

namespace Orms.Repositories.Ef;

public class OrderItemRepository(OrmsDbContext context) : IRepository<OrderItem>
{
    public Task<OrderItem?> GetByIdAsync(int id)
        => context.OrderItems.AsNoTracking().FirstOrDefaultAsync(i => i.Id == id);

    public Task<List<OrderItem>> GetAllAsync()
        => context.OrderItems.AsNoTracking().OrderBy(i => i.Id).ToListAsync();
}
