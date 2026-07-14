# TwinifyBenchmarks

A standalone BenchmarkDotNet project comparing [Twinify](https://github.com/stevenkamwaza/twinify)
against AutoMapper 14.0.0 (the last MIT-licensed release, before its dual RPL/commercial license kicked
in at 15.0.0). Deliberately kept separate from the Twinify repo/solution itself, since a benchmark
harness has a different lifecycle and dependency set than the library it's testing.

## Before running

This project references the `Twinify` and `Twinify.Abstractions` NuGet packages directly. If you
haven't published them yet (or want to benchmark your local working copy instead), open
`TwinifyBenchmarks.csproj` and swap the `PackageReference`s for `ProjectReference`s pointing at your
Twinify checkout - see the comment in that file for the exact lines.

## Running it

```bash
dotnet run -c Release
```

Must be `-c Release` - BenchmarkDotNet won't produce trustworthy numbers (and will warn loudly) from a
Debug build.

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
while the benchmark is still running - and whatever's already written stays on disk even if the
process is interrupted partway through.

## What's being measured

`MapperBenchmarks.cs` runs four scenarios, each configured identically in both libraries
(`Profiles/TwinifyUserProfile.cs` vs `Profiles/AutoMapperUserProfile.cs`):

- Single `User -> UserDto` map (one level of nesting via `Address`, plus a `List<Order>` collection)
- The same map run 1,000 times in a loop

`[MemoryDiagnoser]` is enabled, so the results table includes an `Allocated` column alongside timing -
under real load, allocations (and the GC pressure they cause) usually matter as much as raw speed.
