using Microsoft.EntityFrameworkCore;
using Orms.Domain.Entities;
using Orms.Ef;

namespace Orms.Repositories.Ef;

public class ProductRepository(OrmsDbContext context) : IRepository<Product>
{
    public Task<Product?> GetByIdAsync(int id)
        => context.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);

    public Task<List<Product>> GetAllAsync()
        => context.Products.AsNoTracking().OrderBy(p => p.Id).ToListAsync();
}
