using Microsoft.EntityFrameworkCore;
using Orms.Domain.Entities;
using Orms.Ef;

namespace Orms.Repositories.Ef;

public class OrderRepository(OrmsDbContext context) : IRepository<Order>
{
    public Task<Order?> GetByIdAsync(int id)
        => context.Orders.AsNoTracking().FirstOrDefaultAsync(o => o.Id == id);

    public Task<List<Order>> GetAllAsync()
        => context.Orders.AsNoTracking().OrderBy(o => o.Id).ToListAsync();
}
