# .NET Object Mapper Benchmarks

[![Visitors](https://visitor-badge.laobi.icu/badge?page_id=StevenKamwaza.BenchmarkDotNetMappers&left_text=Visitors&left_color=%23555555&right_color=%230969da&format=true)](https://github.com/StevenKamwaza/BenchmarkDotNetMappers)
[![Benchmarks](https://github.com/StevenKamwaza/BenchmarkDotNetMappers/actions/workflows/benchmarks.yml/badge.svg)](https://github.com/StevenKamwaza/BenchmarkDotNetMappers/actions/workflows/benchmarks.yml)
[![CI](https://github.com/StevenKamwaza/BenchmarkDotNetMappers/actions/workflows/ci.yml/badge.svg)](https://github.com/StevenKamwaza/BenchmarkDotNetMappers/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)
[![PRs welcome](https://img.shields.io/badge/PRs-welcome-brightgreen.svg)](CONTRIBUTING.md)

A public BenchmarkDotNet suite for .NET object mapping. It measures AutoMapper, Mapperly, Mapster, Twinify, and hand-written C# on every generally available release from .NET 8 to the latest, then publishes speed and allocation results here.

Every mapper is checked against the hand-written output before a run starts. GitHub Actions repeats the full suite monthly, and whenever a mapper is added or updated.

**Missing a mapper?** [Add one](CONTRIBUTING.md#add-a-mapper) with a small adapter and a registry entry.

## Contents

- [Results](#results)
- [What is measured](#what-is-measured)
- [Keeping it fair](#keeping-it-fair)
- [Run it yourself](#run-it-yourself)
- [Contributing](#contributing)
- [License](#license)

## Results

<!-- BENCHMARKS:START -->
_Last measured 2026-12-31. BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon); Intel Xeon 6975P-C 3.47GHz, 1 CPU, 4 logical and 2 physical cores._

On .NET 11, Twinify leads mapping one user at 173.9 ns (1.01x hand-written), and Twinify leads mapping 1,000 users at 179.94 µs (0.99x hand-written). Hand-written C# is the baseline for every ratio.

### At a glance

| Scenario | Fastest library | Mean | vs hand-written | Allocated |
|:--|:--|--:|--:|--:|
| Mapping one user | Twinify | 173.9 ns | 1.01x | 744 B |
| Mapping 1,000 users | Twinify | 179.94 µs | 0.99x | 742.17 KB |

![Mapping one user on .NET 11](results/single-user.svg)

![Mapping 1,000 users on .NET 11](results/thousand-users.svg)

### Mapping one user

| Rank | Mapper | .NET 11 | .NET 10 | .NET 9 | .NET 8 | vs hand-written | Allocated |
|--:|:--|--:|--:|--:|--:|--:|--:|
| 1 | Hand-written | 172.3 ns | 158.3 ns | 206.4 ns | 193.3 ns | 1.00x | 744 B |
| 2 | Twinify | 173.9 ns | 182.3 ns | 207.4 ns | 222.7 ns | 1.01x | 744 B |
| 3 | Mapperly | 202.2 ns | 210.9 ns | 234.2 ns | 240.3 ns | 1.17x | 864 B |
| 4 | Mapster | 215.7 ns | 227.2 ns | 248.5 ns | 278.0 ns | 1.25x | 744 B |
| 5 | AutoMapper | 238.6 ns | 254.1 ns | 313.4 ns | 342.3 ns | 1.38x | 800 B |

### Mapping 1,000 users

| Rank | Mapper | .NET 11 | .NET 10 | .NET 9 | .NET 8 | vs hand-written | Allocated |
|--:|:--|--:|--:|--:|--:|--:|--:|
| 1 | Twinify | 179.94 µs | 197.80 µs | 232.16 µs | 216.25 µs | 0.99x | 742.17 KB |
| 2 | Hand-written | 181.95 µs | 171.28 µs | 217.74 µs | 206.89 µs | 1.00x | 742.17 KB |
| 3 | Mapperly | 216.34 µs | 224.25 µs | 232.75 µs | 260.39 µs | 1.19x | 859.36 KB |
| 4 | Mapster | 221.89 µs | 226.00 µs | 248.29 µs | 282.89 µs | 1.22x | 742.17 KB |
| 5 | AutoMapper | 248.66 µs | 267.85 µs | 298.34 µs | 319.43 µs | 1.37x | 796.86 KB |

Times are means. Columns start with the latest framework. Rank, "vs hand-written" and "Allocated" follow mean time on .NET 11, fastest first. Equal means keep a stable name order.

### Versions measured

| Mapper | Version | Approach |
|:--|:--|:--|
| Hand-written | — | Plain C# |
| AutoMapper | [17.0.0](https://www.nuget.org/packages/AutoMapper) | Compiled expressions |
| Mapperly | [4.3.1](https://www.nuget.org/packages/Riok.Mapperly) | Source generator |
| Mapster | [10.0.16](https://www.nuget.org/packages/Mapster) | Compiled expressions |
| Twinify | [1.3.2](https://www.nuget.org/packages/Twinify) | Compiled expressions |

### Detailed results

<details><summary>.NET 11: error, standard deviation and environment</summary>

.NET 11.0.1, measured 2026-12-31. BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon); Intel Xeon 6975P-C 3.47GHz, 1 CPU, 4 logical and 2 physical cores.

| Scenario | Rank | Mapper | Mean | Error (99.9% CI) | StdDev | Allocated |
|:--|--:|:--|--:|--:|--:|--:|
| Mapping one user | 1 | Hand-written | 172.3 ns | 2.1 ns | 2.0 ns | 744 B |
| Mapping one user | 2 | Twinify | 173.9 ns | 2.2 ns | 2.0 ns | 744 B |
| Mapping one user | 3 | Mapperly | 202.2 ns | 2.7 ns | 2.5 ns | 864 B |
| Mapping one user | 4 | Mapster | 215.7 ns | 3.8 ns | 3.5 ns | 744 B |
| Mapping one user | 5 | AutoMapper | 238.6 ns | 3.1 ns | 2.9 ns | 800 B |
| Mapping 1,000 users | 1 | Twinify | 179.94 µs | 3.15 µs | 2.95 µs | 742.17 KB |
| Mapping 1,000 users | 2 | Hand-written | 181.95 µs | 1.54 µs | 1.44 µs | 742.17 KB |
| Mapping 1,000 users | 3 | Mapperly | 216.34 µs | 2.72 µs | 2.55 µs | 859.36 KB |
| Mapping 1,000 users | 4 | Mapster | 221.89 µs | 3.70 µs | 3.46 µs | 742.17 KB |
| Mapping 1,000 users | 5 | AutoMapper | 248.66 µs | 2.62 µs | 2.05 µs | 796.86 KB |

</details>

<details><summary>.NET 10: error, standard deviation and environment</summary>

.NET 10.0.16, measured 2026-12-31. BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon); Intel Xeon 6975P-C 3.24GHz, 1 CPU, 4 logical and 2 physical cores.

| Scenario | Rank | Mapper | Mean | Error (99.9% CI) | StdDev | Allocated |
|:--|--:|:--|--:|--:|--:|--:|
| Mapping one user | 1 | Hand-written | 158.3 ns | 1.7 ns | 1.5 ns | 664 B |
| Mapping one user | 2 | Twinify | 182.3 ns | 2.9 ns | 2.7 ns | 744 B |
| Mapping one user | 3 | Mapperly | 210.9 ns | 0.9 ns | 0.8 ns | 864 B |
| Mapping one user | 4 | Mapster | 227.2 ns | 1.2 ns | 1.1 ns | 744 B |
| Mapping one user | 5 | AutoMapper | 254.1 ns | 0.9 ns | 0.8 ns | 800 B |
| Mapping 1,000 users | 1 | Hand-written | 171.28 µs | 1.35 µs | 1.26 µs | 664.05 KB |
| Mapping 1,000 users | 2 | Twinify | 197.80 µs | 1.21 µs | 1.13 µs | 742.17 KB |
| Mapping 1,000 users | 3 | Mapperly | 224.25 µs | 858.2 ns | 802.7 ns | 859.36 KB |
| Mapping 1,000 users | 4 | Mapster | 226.00 µs | 1.21 µs | 1.13 µs | 742.17 KB |
| Mapping 1,000 users | 5 | AutoMapper | 267.85 µs | 1.22 µs | 1.08 µs | 796.86 KB |

</details>

<details><summary>.NET 9: error, standard deviation and environment</summary>

.NET 9.0.23, measured 2026-12-31. BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon); Intel Xeon 6975P-C 2.86GHz, 1 CPU, 4 logical and 2 physical cores.

| Scenario | Rank | Mapper | Mean | Error (99.9% CI) | StdDev | Allocated |
|:--|--:|:--|--:|--:|--:|--:|
| Mapping one user | 1 | Hand-written | 206.4 ns | 4.2 ns | 4.5 ns | 744 B |
| Mapping one user | 2 | Twinify | 207.4 ns | 4.1 ns | 5.9 ns | 744 B |
| Mapping one user | 3 | Mapperly | 234.2 ns | 4.5 ns | 5.2 ns | 864 B |
| Mapping one user | 4 | Mapster | 248.5 ns | 4.7 ns | 4.4 ns | 744 B |
| Mapping one user | 5 | AutoMapper | 313.4 ns | 6.8 ns | 10.2 ns | 800 B |
| Mapping 1,000 users | 1 | Hand-written | 217.74 µs | 4.24 µs | 5.21 µs | 742.17 KB |
| Mapping 1,000 users | 2 | Twinify | 232.16 µs | 3.77 µs | 3.53 µs | 742.17 KB |
| Mapping 1,000 users | 3 | Mapperly | 232.75 µs | 6.25 µs | 9.36 µs | 859.36 KB |
| Mapping 1,000 users | 4 | Mapster | 248.29 µs | 4.88 µs | 5.62 µs | 742.17 KB |
| Mapping 1,000 users | 5 | AutoMapper | 298.34 µs | 5.73 µs | 5.88 µs | 796.86 KB |

</details>

<details><summary>.NET 8: error, standard deviation and environment</summary>

.NET 8.0.34, measured 2026-12-31. BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon); Intel Xeon 6975P-C 3.22GHz, 1 CPU, 4 logical and 2 physical cores.

| Scenario | Rank | Mapper | Mean | Error (99.9% CI) | StdDev | Allocated |
|:--|--:|:--|--:|--:|--:|--:|
| Mapping one user | 1 | Hand-written | 193.3 ns | 4.0 ns | 5.9 ns | 744 B |
| Mapping one user | 2 | Twinify | 222.7 ns | 1.8 ns | 1.7 ns | 744 B |
| Mapping one user | 3 | Mapperly | 240.3 ns | 4.8 ns | 6.3 ns | 864 B |
| Mapping one user | 4 | Mapster | 278.0 ns | 2.4 ns | 2.3 ns | 744 B |
| Mapping one user | 5 | AutoMapper | 342.3 ns | 11.1 ns | 16.6 ns | 800 B |
| Mapping 1,000 users | 1 | Hand-written | 206.89 µs | 4.01 µs | 4.92 µs | 742.17 KB |
| Mapping 1,000 users | 2 | Twinify | 216.25 µs | 4.20 µs | 4.32 µs | 742.17 KB |
| Mapping 1,000 users | 3 | Mapperly | 260.39 µs | 3.82 µs | 3.57 µs | 859.36 KB |
| Mapping 1,000 users | 4 | Mapster | 282.89 µs | 2.14 µs | 1.90 µs | 742.17 KB |
| Mapping 1,000 users | 5 | AutoMapper | 319.43 µs | 16.32 µs | 24.42 µs | 796.86 KB |

</details>

<!-- BENCHMARKS:END -->

## What is measured

Each mapper converts the same `User` into a `UserDto` ([Models.cs](Models.cs)):

| Step | What happens |
|:--|:--|
| Simple members | `Id` and `Email` are copied |
| Flattening | `Address.City` becomes `AddressCity` |
| Computed members | `FullName` and each order `Total` are calculated |
| Collections | Every order, and every item on that order, is mapped |
| Omitted member | `Password` is left off the DTO |

Two scenarios are timed:

1. **Mapping one user** — a single `User` to `UserDto` conversion
2. **Mapping 1,000 users** — the same conversion in a loop

Setup, configuration, and compilation happen before measurement. Only the map itself is timed.

### Keeping it fair

- **Correctness comes first.** Every mapper must match the hand-written output exactly, or the run stops.
- **Shared calculations.** `FullName` and `Total` come from [ComputedValues.cs](ComputedValues.cs) for every mapper, so the numbers reflect mapping cost rather than the calculation.
- **One interface.** Each mapper, including the hand-written baseline, is called through the same small adapter.
- **One machine per run.** In CI, every framework runs in the same job, so columns in a table are comparable.
- **Published packages only.** The suite references stable NuGet releases and records the versions that were measured.
- **Disclosure.** This repository is maintained by the author of [Twinify](https://github.com/stevenkamwaza/twinify). If a mapper looks unfairly configured, please open an issue or a pull request.

Shared GitHub runners are noisy. Compare results from the same run, and measure your own models before choosing a mapper on speed alone.

## Run it yourself

```bash
git clone https://github.com/StevenKamwaza/BenchmarkDotNetMappers.git
cd BenchmarkDotNetMappers
dotnet run -c Release -f net10.0
```

The project targets every measured framework, so a full build needs the newest .NET SDK. To limit the run to frameworks you already have:

```bash
# PowerShell
$env:BenchmarkFrameworks = "net10.0"

# bash
export BenchmarkFrameworks=net10.0
```

| Command | Purpose |
|:--|:--|
| `dotnet run -c Release -f net10.0` | Run the benchmarks; full output goes to `BenchmarkResults/` |
| `dotnet run -c Release -f net10.0 -- --filter "*SingleUser*"` | Run one scenario |
| `dotnet run -c Release -f net10.0 -- verify` | Check that every mapper matches the hand-written output |
| `dotnet run -c Release -f net10.0 -- --save` | Run the benchmarks and save `results/net10.0.json` |
| `dotnet run -c Release -f net10.0 -- report` | Rewrite the results section from `results/` |

Always use `-c Release`. BenchmarkDotNet refuses to treat a Debug build as a valid measurement.

## Contributing

New mappers, new scenarios, and fairer configurations are welcome. See [CONTRIBUTING.md](CONTRIBUTING.md).

## License

[MIT](LICENSE). Each mapper keeps its own license. AutoMapper 15 and later is RPL-1.5 or commercial.
