using Orms.Domain.Entities;
using Orms.InHouse;

namespace Orms.Repositories.InHouse;

public class OrderItemRepository(string connectionString) : Repository<OrderItem>(connectionString);
