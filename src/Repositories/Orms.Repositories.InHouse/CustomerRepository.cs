using Orms.Domain.Entities;
using Orms.InHouse;

namespace Orms.Repositories.InHouse;

public class CustomerRepository(string connectionString) : Repository<Customer>(connectionString);
