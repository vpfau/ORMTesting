SOLUTION := Orms.slnx
BENCH    := src/Tests/Orms.Benchmarks

.PHONY: build test bench bench-full clean

build:
	dotnet build $(SOLUTION)

# Needs Docker: starts a throwaway SQL Server container (Testcontainers).
test:
	dotnet test --solution $(SOLUTION)

# Quick run (about 2 minutes): 5 iterations, 1 warmup, 1 launch.
bench:
	dotnet run -c Release --project $(BENCH) -- --filter '*' --job short --launchCount 1 --warmupCount 1 --iterationCount 5

# Default BenchmarkDotNet job: slow (10-20 minutes), more precise.
bench-full:
	dotnet run -c Release --project $(BENCH) -- --filter '*'

clean:
	dotnet clean $(SOLUTION)
	rm -rf BenchmarkDotNet.Artifacts
