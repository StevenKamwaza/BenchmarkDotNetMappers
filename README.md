# TwinifyBenchmarks

A standalone BenchmarkDotNet project comparing published [Twinify](https://www.nuget.org/packages/Twinify) **1.1.0**
against published [AutoMapper](https://www.nuget.org/packages/AutoMapper) **16.2.0**. It is kept separate from the
Twinify repo so the harness can pin NuGet versions independently of local library work.

Both libraries are referenced as NuGet packages in `TwinifyBenchmarks.csproj`. Profiles are configured the same way
in `Profiles/TwinifyUserProfile.cs` and `Profiles/AutoMapperUserProfile.cs`.

## Running it

```bash
dotnet run -c Release
```

Must be `-c Release` — BenchmarkDotNet will not produce trustworthy numbers (and will warn loudly) from a Debug build.

## Where the results go

Everything lands in `BenchmarkResults/` next to the project, so it survives closing the terminal or IDE:

```
BenchmarkResults/
  benchmark-log-20260713_143000.txt   <- full raw console output, written live as the run happens
  results/
    MapperBenchmarks-report.csv
    MapperBenchmarks-report.html
    MapperBenchmarks-report-github.md
```

The `.txt` log is written with `AutoFlush` on, so you can `tail -f` it (or just open it in an editor)
while the benchmark is still running — and whatever is already written stays on disk even if the
process is interrupted partway through.

## What's being measured

`MapperBenchmarks.cs` runs four scenarios, each configured identically in both libraries:

- Single `User -> UserDto` map (one level of nesting via `Address`, plus a `List<Order>` collection)
- The same map run 1,000 times in a loop

`[MemoryDiagnoser]` is enabled, so the results table includes an `Allocated` column alongside timing —
under real load, allocations (and the GC pressure they cause) usually matter as much as raw speed.
