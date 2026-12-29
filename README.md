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
_Last measured 2026-12-29. BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon); AMD EPYC 9V45 4.29GHz, 1 CPU, 4 logical and 2 physical cores._

On .NET 11, Mapperly leads mapping one user at 131.6 ns (1.20x hand-written), and Mapster leads mapping 1,000 users at 151.38 µs (1.22x hand-written). Hand-written C# is the baseline for every ratio.

### At a glance

| Scenario | Fastest library | Mean | vs hand-written | Allocated |
|:--|:--|--:|--:|--:|
| Mapping one user | Mapperly | 131.6 ns | 1.20x | 864 B |
| Mapping 1,000 users | Mapster | 151.38 µs | 1.22x | 742.17 KB |

![Mapping one user on .NET 11](results/single-user.svg)

![Mapping 1,000 users on .NET 11](results/thousand-users.svg)

### Mapping one user

| Rank | Mapper | .NET 11 | .NET 10 | .NET 9 | .NET 8 | vs hand-written | Allocated |
|--:|:--|--:|--:|--:|--:|--:|--:|
| 1 | Hand-written | 109.6 ns | 96.3 ns | 130.7 ns | 123.0 ns | 1.00x | 744 B |
| 2 | Mapperly | 131.6 ns | 139.0 ns | 160.9 ns | 156.1 ns | 1.20x | 864 B |
| 3 | Mapster | 140.6 ns | 138.6 ns | 159.1 ns | 174.6 ns | 1.28x | 744 B |
| 4 | AutoMapper | 160.3 ns | 174.1 ns | 199.0 ns | 196.9 ns | 1.46x | 800 B |
| 5 | Twinify | 172.7 ns | 170.2 ns | 187.4 ns | 219.8 ns | 1.58x | 808 B |

### Mapping 1,000 users

| Rank | Mapper | .NET 11 | .NET 10 | .NET 9 | .NET 8 | vs hand-written | Allocated |
|--:|:--|--:|--:|--:|--:|--:|--:|
| 1 | Hand-written | 124.09 µs | 113.82 µs | 153.20 µs | 146.41 µs | 1.00x | 742.17 KB |
| 2 | Mapster | 151.38 µs | 154.78 µs | 181.92 µs | 189.23 µs | 1.22x | 742.17 KB |
| 3 | Mapperly | 162.36 µs | 157.40 µs | 177.18 µs | 181.15 µs | 1.31x | 859.36 KB |
| 4 | Twinify | 183.56 µs | 193.14 µs | 202.90 µs | 260.53 µs | 1.48x | 804.67 KB |
| 5 | AutoMapper | 194.48 µs | 192.03 µs | 227.23 µs | 212.03 µs | 1.57x | 796.86 KB |

Times are means. Columns start with the latest framework. Rank, "vs hand-written" and "Allocated" follow mean time on .NET 11, fastest first. Equal means keep a stable name order.

### Versions measured

| Mapper | Version | Approach |
|:--|:--|:--|
| Hand-written | — | Plain C# |
| AutoMapper | [17.0.0](https://www.nuget.org/packages/AutoMapper) | Compiled expressions |
| Mapperly | [4.3.1](https://www.nuget.org/packages/Riok.Mapperly) | Source generator |
| Mapster | [10.0.16](https://www.nuget.org/packages/Mapster) | Compiled expressions |
| Twinify | [1.3.1](https://www.nuget.org/packages/Twinify) | Compiled expressions |

### Detailed results

<details><summary>.NET 11: error, standard deviation and environment</summary>

.NET 11.0.1, measured 2026-12-29. BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon); AMD EPYC 9V45 4.29GHz, 1 CPU, 4 logical and 2 physical cores.

| Scenario | Rank | Mapper | Mean | Error (99.9% CI) | StdDev | Allocated |
|:--|--:|:--|--:|--:|--:|--:|
| Mapping one user | 1 | Hand-written | 109.6 ns | 2.4 ns | 3.6 ns | 744 B |
| Mapping one user | 2 | Mapperly | 131.6 ns | 2.2 ns | 2.1 ns | 864 B |
| Mapping one user | 3 | Mapster | 140.6 ns | 2.8 ns | 3.4 ns | 744 B |
| Mapping one user | 4 | AutoMapper | 160.3 ns | 3.2 ns | 3.0 ns | 800 B |
| Mapping one user | 5 | Twinify | 172.7 ns | 4.6 ns | 6.9 ns | 808 B |
| Mapping 1,000 users | 1 | Hand-written | 124.09 µs | 3.34 µs | 5.00 µs | 742.17 KB |
| Mapping 1,000 users | 2 | Mapster | 151.38 µs | 3.02 µs | 4.13 µs | 742.17 KB |
| Mapping 1,000 users | 3 | Mapperly | 162.36 µs | 4.38 µs | 6.56 µs | 859.36 KB |
| Mapping 1,000 users | 4 | Twinify | 183.56 µs | 3.55 µs | 4.98 µs | 804.67 KB |
| Mapping 1,000 users | 5 | AutoMapper | 194.48 µs | 3.89 µs | 5.45 µs | 796.86 KB |

</details>

<details><summary>.NET 10: error, standard deviation and environment</summary>

.NET 10.0.16, measured 2026-12-29. BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon); AMD EPYC 9V45 4.52GHz, 1 CPU, 4 logical and 2 physical cores.

| Scenario | Rank | Mapper | Mean | Error (99.9% CI) | StdDev | Allocated |
|:--|--:|:--|--:|--:|--:|--:|
| Mapping one user | 1 | Hand-written | 96.3 ns | 2.0 ns | 2.1 ns | 664 B |
| Mapping one user | 2 | Mapster | 138.6 ns | 3.2 ns | 4.6 ns | 744 B |
| Mapping one user | 3 | Mapperly | 139.0 ns | 3.2 ns | 4.7 ns | 864 B |
| Mapping one user | 4 | Twinify | 170.2 ns | 3.3 ns | 3.5 ns | 808 B |
| Mapping one user | 5 | AutoMapper | 174.1 ns | 3.5 ns | 4.4 ns | 800 B |
| Mapping 1,000 users | 1 | Hand-written | 113.82 µs | 2.79 µs | 4.17 µs | 664.05 KB |
| Mapping 1,000 users | 2 | Mapster | 154.78 µs | 2.85 µs | 3.90 µs | 742.17 KB |
| Mapping 1,000 users | 3 | Mapperly | 157.40 µs | 2.46 µs | 2.18 µs | 859.36 KB |
| Mapping 1,000 users | 4 | AutoMapper | 192.03 µs | 4.33 µs | 6.47 µs | 796.86 KB |
| Mapping 1,000 users | 5 | Twinify | 193.14 µs | 4.88 µs | 6.52 µs | 804.67 KB |

</details>

<details><summary>.NET 9: error, standard deviation and environment</summary>

.NET 9.0.23, measured 2026-12-29. BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon); AMD EPYC 9V45 4.32GHz, 1 CPU, 4 logical and 2 physical cores.

| Scenario | Rank | Mapper | Mean | Error (99.9% CI) | StdDev | Allocated |
|:--|--:|:--|--:|--:|--:|--:|
| Mapping one user | 1 | Hand-written | 130.7 ns | 3.3 ns | 5.0 ns | 744 B |
| Mapping one user | 2 | Mapster | 159.1 ns | 2.4 ns | 2.5 ns | 744 B |
| Mapping one user | 3 | Mapperly | 160.9 ns | 3.1 ns | 2.7 ns | 864 B |
| Mapping one user | 4 | Twinify | 187.4 ns | 3.0 ns | 2.8 ns | 808 B |
| Mapping one user | 5 | AutoMapper | 199.0 ns | 4.0 ns | 5.3 ns | 800 B |
| Mapping 1,000 users | 1 | Hand-written | 153.20 µs | 3.05 µs | 3.26 µs | 742.17 KB |
| Mapping 1,000 users | 2 | Mapperly | 177.18 µs | 4.88 µs | 7.31 µs | 859.36 KB |
| Mapping 1,000 users | 3 | Mapster | 181.92 µs | 5.12 µs | 7.67 µs | 742.17 KB |
| Mapping 1,000 users | 4 | Twinify | 202.90 µs | 3.36 µs | 3.73 µs | 804.67 KB |
| Mapping 1,000 users | 5 | AutoMapper | 227.23 µs | 3.57 µs | 3.34 µs | 796.86 KB |

</details>

<details><summary>.NET 8: error, standard deviation and environment</summary>

.NET 8.0.34, measured 2026-12-29. BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon); AMD EPYC 9V45 4.31GHz, 1 CPU, 4 logical and 2 physical cores.

| Scenario | Rank | Mapper | Mean | Error (99.9% CI) | StdDev | Allocated |
|:--|--:|:--|--:|--:|--:|--:|
| Mapping one user | 1 | Hand-written | 123.0 ns | 1.9 ns | 1.8 ns | 744 B |
| Mapping one user | 2 | Mapperly | 156.1 ns | 3.0 ns | 4.0 ns | 864 B |
| Mapping one user | 3 | Mapster | 174.6 ns | 3.5 ns | 5.2 ns | 744 B |
| Mapping one user | 4 | AutoMapper | 196.9 ns | 4.6 ns | 6.9 ns | 800 B |
| Mapping one user | 5 | Twinify | 219.8 ns | 3.0 ns | 2.5 ns | 808 B |
| Mapping 1,000 users | 1 | Hand-written | 146.41 µs | 2.89 µs | 3.44 µs | 742.17 KB |
| Mapping 1,000 users | 2 | Mapperly | 181.15 µs | 2.15 µs | 2.01 µs | 859.36 KB |
| Mapping 1,000 users | 3 | Mapster | 189.23 µs | 3.90 µs | 5.71 µs | 742.17 KB |
| Mapping 1,000 users | 4 | AutoMapper | 212.03 µs | 4.00 µs | 4.11 µs | 796.86 KB |
| Mapping 1,000 users | 5 | Twinify | 260.53 µs | 5.60 µs | 8.38 µs | 804.67 KB |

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
