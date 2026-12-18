using Orms.Domain.Entities;
using Orms.InHouse;

namespace Orms.Repositories.InHouse;

public class ProductRepository(string connectionString) : Repository<Product>(connectionString);
