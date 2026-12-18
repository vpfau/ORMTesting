using Orms.Domain.Entities;
using Orms.InHouse;

namespace Orms.Repositories.InHouse;

public class OrderRepository(string connectionString) : Repository<Order>(connectionString);
