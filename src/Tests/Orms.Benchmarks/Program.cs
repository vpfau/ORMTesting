using BenchmarkDotNet.Running;
using Orms.TestSupport;

// One container for the whole run. BenchmarkDotNet starts a child process per benchmark, and the children inherit this variable.
await using var database = new TestDatabase();
await database.StartAsync();
// BenchmarkDotNet runs every benchmark in a child process, so only the environment is inherited.
Environment.SetEnvironmentVariable("ORMS_BENCH_CONNECTION", database.ConnectionString);

BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args);
