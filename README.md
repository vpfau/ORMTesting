# ORMs comparison

Educational project: the same domain model and the same SQL Server database, accessed through three ORMs.

- **Entity Framework Core 11**: EF migrations are the source of truth for the schema.
- **Dapper**: hand-written SQL, multi-mapping.
- **In-house ORM**: a small mapper built on expression trees (`src/Orms.InHouse`). It supports `init` properties and nullability rules.

All three implement the same `IRepository<T>` (`src/Orms.Abstractions`). Dapper and the in-house ORM follow the schema and never change it.

## Layout

```
src/Orms.Domain          entities (Customer, Product, Order, OrderItem)
src/Orms.Abstractions    IRepository<T>, ICustomerRepository
src/Orms.Ef              DbContext, configurations, migrations
src/Orms.InHouse         the in-house mapping engine
src/Repositories/        Orms.Repositories.Dapper | .Ef | .InHouse
src/Tests/               Orms.TestSupport, Orms.Tests, Orms.Benchmarks
db/                      docker init scripts and seed data
```

## Status

| Area | Dapper | EF | In-house |
|---|---|---|---|
| Read: GetById, GetAll | yes | yes | yes |
| Write, paging, GetWithOrders | yes | yes | not implemented (out of scope) |

The goal of the benchmark phase is **read performance**, so writes, transactions and bulk insert are skipped for the in-house ORM.

## Requirements

.NET SDK 11 and Docker. Tests and benchmarks start their own SQL Server container with Testcontainers (separate from the docker compose instance).

## Commands

```
make build        build the solution
make test         run the tests (14 read tests; all 3 ORMs must return the same data)
make bench        quick benchmark, about 2 minutes
make bench-full   BenchmarkDotNet default job, 10-20 minutes
```

## Benchmark results

Reads against SQL Server 2022 (Testcontainers), seeded with 10,000 customers, 25 products, 15,000 orders and 30,000 order items.
Apple M3 Max, .NET 11.0.1, BenchmarkDotNet 0.16.0-preview.2, short job (5 iterations). Each cell is mean time / allocated memory.

| Benchmark | Dapper | EF (`AsNoTracking`) | In-house |
|---|---|---|---|
| GetAllCustomers (10k rows) | 6.8 ms / 2.4 MB | 8.6 ms / 5.0 MB | 8.1 ms / 3.4 MB |
| GetAllProducts (25 rows) | 370 us / 11 KB | 407 us / 22 KB | 421 us / 13 KB |
| GetAllOrders (15k rows) | 7.3 ms / 2.8 MB | 8.1 ms / 4.5 MB | 7.4 ms / 3.1 MB |
| GetAllOrderItems (30k rows) | 10.9 ms / 4.2 MB | 11.8 ms / 7.5 MB | 11.8 ms / 4.7 MB |
| GetCustomerById | 344 us / 6.5 KB | 449 us / 13.6 KB | 366 us / 6.3 KB |

Observations:

- EF allocates about 1.6-2x what Dapper does. The in-house ORM allocates about 1.2-1.4x.
- Dapper is fastest everywhere, EF is 10-25% slower, the in-house ORM is close to Dapper.
- Query and network time dominate, so time differences are small. EF's `GetCustomerById` has a large error margin.
- Short job: use the numbers for orientation, not as exact measurements.

## Next

- In-house reader: avoid boxing (`DbDataReader.GetFieldValue<T>`).
- Optional: API, React frontend, docker compose, migrator container.
