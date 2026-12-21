# ORMs comparison

Goal: compare 3 ORMs on the same domain model and database: **Entity Framework**, **Dapper** and an **in-house implementation**.

## Architecture

A .NET solution (`Orms.slnx`) of libraries plus tests and benchmarks.

- `src/Orms.Domain`: entities.
- `src/Repositories/Orms.Repositories`: the read-only `IRepository<T>` (`GetByIdAsync`, `GetAllAsync`), implemented by every ORM.
- `src/Orms.Ef`: `DbContext`, configurations and migrations.
- `src/Orms.InHouse`: the in-house mapping engine.
- `src/Repositories/`: one repository project per ORM (`Dapper`, `Ef`, `InHouse`).
- `src/Tests/`: `Orms.TestSupport` (Testcontainers database, shared setup), `Orms.Tests` and `Orms.Benchmarks`.
- **Database**: MSSQL (SQL Server 2022 Developer), run in Docker (docker compose for development, Testcontainers for tests and benchmarks).

## Decisions

- **EF migrations are the source of truth for the schema.** Dapper and the in-house ORM follow the schema; they never change it.
- Schema changes run as `orms_admin`. Data access against the compose database uses `orms_app`. Tests and benchmarks use `sa` in their own Testcontainers database.

## Database setup

Defined in `docker-compose.yml`, with init scripts in `db/init/`.

- `mssql`: SQL Server container. Data is bind-mounted to `./.data/mssql` (git-ignored, hidden folder).
- `mssql-init`: one-shot container that runs `db/init/*.sql` and exits. Scripts must stay idempotent, because the data survives restarts. It only creates the database, logins and users, not tables.
- Users:
  - `orms_admin`: `db_owner` of the app database only (DDL and data). Cannot create databases.
  - `orms_app`: data operations only (`db_datareader`, `db_datawriter`, `EXECUTE`), no DDL.
- Config comes from `.env` (git-ignored). Copy `.env.example` to `.env` and set the passwords.
- Connection string (host): `Server=localhost,1433;Database=OrmsDb;User Id=orms_app;Password=...;TrustServerCertificate=True`. Inside compose, use host `mssql`.
- On Apple Silicon the image runs under emulation (`platform: linux/amd64`).

## Testing

- Tests include benchmarks, run against a real database through Testcontainers.
- Integration tests should check that all 3 ORMs produce the same results for the same operations.

## Conventions

- Keep secrets out of git: only `.env.example` is committed.
- One interface or class per file, named after the type. Exception: an interface and its base class implementation may share a file.
