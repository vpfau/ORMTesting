using Microsoft.EntityFrameworkCore;
using Orms.Abstractions;
using Orms.Domain.Entities;

namespace Orms.Ef.Repositories;

// AsNoTracking is intentionally not decided yet: see the open question before the benchmarks.
public class ProductRepository(OrmsDbContext context) : IRepository<Product>
{
    public Task<Product?> GetByIdAsync(int id)
        => context.Products.FirstOrDefaultAsync(p => p.Id == id);

    public Task<List<Product>> GetAllAsync()
        => context.Products.OrderBy(p => p.Id).ToListAsync();

    public Task<List<Product>> GetAllAsync(int skip, int take)
        => context.Products.OrderBy(p => p.Id).Skip(skip).Take(take).ToListAsync();

    public async Task CreateAsync(Product product)
    {
        context.Products.Add(product);
        await context.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(Product product)
    {
        var rows = await context.Products
            .Where(p => p.Id == product.Id)
            .ExecuteUpdateAsync(s => s
                .SetProperty(p => p.Name, product.Name)
                .SetProperty(p => p.Description, product.Description)
                .SetProperty(p => p.Price, product.Price));

        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var rows = await context.Products.Where(p => p.Id == id).ExecuteDeleteAsync();

        return rows > 0;
    }
}
