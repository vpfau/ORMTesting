# ORMs comparison

Testing project: the same domain model and the same SQL Server database, accessed through three ORMs.

- **Entity Framework Core 11**: EF migrations are the source of truth for the schema.
- **Dapper**: hand-written SQL, multi-mapping.
- **In-house ORM**: a small mapper built on expression trees (`src/Orms.InHouse`). It supports `init` properties and nullability rules.

All three implement the same read-only `IRepository<T>` (`GetByIdAsync`, `GetAllAsync`).

## Layout

```
src/Orms.Domain          entities (Customer, Product, Order, OrderItem)
src/Orms.Ef              DbContext, configurations, migrations
src/Orms.InHouse         the in-house mapping engine
src/Repositories/        Orms.Repositories (IRepository<T>), then Orms.Repositories.Dapper | .Ef | .InHouse
src/Tests/               Orms.TestSupport, Orms.Tests, Orms.Benchmarks
db/                      docker init scripts and seed data
```

## Scope

The goal is to compare **read performance**, so the repositories only read.

## Requirements

.NET SDK 11 and Docker. Tests and benchmarks start their own SQL Server container with Testcontainers (separate from the docker compose instance).

## Commands

```
make build        build the solution
make test         run the tests (14 read tests; all 3 ORMs must return the same data)
make bench        quick benchmark, about 2 minutes
```

## Benchmark results

Reads against SQL Server 2022 (Testcontainers), seeded with 10,000 customers, 25 products, 15,000 orders and 30,000 order items.
Apple M3 Max, .NET 11.0.1, BenchmarkDotNet 0.16.0-preview.2, short job (5 iterations). Each cell is mean time / allocated memory.

| Benchmark | Dapper | EF (`AsNoTracking`) | In-house |
|---|---|---|---|
| GetAllCustomers (10k rows) | 6.6 ms / 2.4 MB | 8.7 ms / 5.1 MB | 6.9 ms / 3.2 MB |
| GetAllProducts (25 rows) | 374 us / 11 KB | 409 us / 22 KB | 378 us / 11 KB |
| GetAllOrders (15k rows) | 7.3 ms / 2.8 MB | 8.0 ms / 4.5 MB | 6.6 ms / 1.8 MB |
| GetAllOrderItems (30k rows) | 10.7 ms / 4.2 MB | 11.8 ms / 7.5 MB | 10.5 ms / 2.0 MB |
| GetCustomerById | 339 us / 6.5 KB | 378 us / 13.6 KB | 339 us / 6.1 KB |

Observations:

- EF allocates about 1.6-2x what Dapper does.
- The in-house ORM reads with `DbDataReader.GetFieldValue<T>` (no boxing). On tables of numbers, dates and enums (orders, order items) it allocates 35-60% less than Dapper. On string-heavy customers it still allocates more (3.2 MB vs 2.4 MB).
- Time: the in-house ORM is on par with Dapper, EF is 10-30% slower.
- Query and network time dominate, so time differences are small. EF's `GetCustomerById` has a large error margin.
- Short job: use the numbers for orientation, not as exact measurements.
