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
_Last measured 2026-12-29. BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon); INTEL XEON PLATINUM 8573C 3.10GHz, 1 CPU, 4 logical and 2 physical cores._

On .NET 11, Mapperly leads mapping one user at 204.4 ns (1.21x hand-written), and Mapperly leads mapping 1,000 users at 218.10 µs (1.24x hand-written). Hand-written C# is the baseline for every ratio.

### At a glance

| Scenario | Fastest library | Mean | vs hand-written | Allocated |
|:--|:--|--:|--:|--:|
| Mapping one user | Mapperly | 204.4 ns | 1.21x | 864 B |
| Mapping 1,000 users | Mapperly | 218.10 µs | 1.24x | 859.36 KB |

![Mapping one user on .NET 11](results/single-user.svg)

![Mapping 1,000 users on .NET 11](results/thousand-users.svg)

### Mapping one user

| Rank | Mapper | .NET 11 | .NET 10 | .NET 9 | .NET 8 | vs hand-written | Allocated |
|--:|:--|--:|--:|--:|--:|--:|--:|
| 1 | Hand-written | 169.3 ns | 157.9 ns | 251.9 ns | 244.1 ns | 1.00x | 744 B |
| 2 | Mapperly | 204.4 ns | 210.7 ns | 291.3 ns | 304.0 ns | 1.21x | 864 B |
| 3 | Mapster | 226.5 ns | 242.3 ns | 330.0 ns | 326.3 ns | 1.34x | 744 B |
| 4 | Twinify | 260.5 ns | 268.8 ns | 361.3 ns | 379.3 ns | 1.54x | 808 B |
| 5 | AutoMapper | 273.3 ns | 276.7 ns | 349.2 ns | 405.3 ns | 1.61x | 800 B |

### Mapping 1,000 users

| Rank | Mapper | .NET 11 | .NET 10 | .NET 9 | .NET 8 | vs hand-written | Allocated |
|--:|:--|--:|--:|--:|--:|--:|--:|
| 1 | Hand-written | 175.44 µs | 170.25 µs | 261.73 µs | 259.11 µs | 1.00x | 742.17 KB |
| 2 | Mapperly | 218.10 µs | 218.30 µs | 297.62 µs | 295.46 µs | 1.24x | 859.36 KB |
| 3 | Mapster | 239.21 µs | 235.36 µs | 325.31 µs | 341.33 µs | 1.36x | 742.17 KB |
| 4 | AutoMapper | 266.40 µs | 282.82 µs | 373.99 µs | 407.09 µs | 1.52x | 796.86 KB |
| 5 | Twinify | 267.35 µs | 272.67 µs | 344.70 µs | 427.66 µs | 1.52x | 804.67 KB |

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

.NET 11.0.1, measured 2026-12-29. BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon); INTEL XEON PLATINUM 8573C 3.10GHz, 1 CPU, 4 logical and 2 physical cores.

| Scenario | Rank | Mapper | Mean | Error (99.9% CI) | StdDev | Allocated |
|:--|--:|:--|--:|--:|--:|--:|
| Mapping one user | 1 | Hand-written | 169.3 ns | 1.3 ns | 1.2 ns | 744 B |
| Mapping one user | 2 | Mapperly | 204.4 ns | 0.9 ns | 0.8 ns | 864 B |
| Mapping one user | 3 | Mapster | 226.5 ns | 1.0 ns | 0.9 ns | 744 B |
| Mapping one user | 4 | Twinify | 260.5 ns | 3.4 ns | 3.0 ns | 808 B |
| Mapping one user | 5 | AutoMapper | 273.3 ns | 4.0 ns | 3.5 ns | 800 B |
| Mapping 1,000 users | 1 | Hand-written | 175.44 µs | 1.72 µs | 1.52 µs | 742.17 KB |
| Mapping 1,000 users | 2 | Mapperly | 218.10 µs | 2.04 µs | 1.91 µs | 859.36 KB |
| Mapping 1,000 users | 3 | Mapster | 239.21 µs | 2.72 µs | 2.55 µs | 742.17 KB |
| Mapping 1,000 users | 4 | AutoMapper | 266.40 µs | 2.11 µs | 1.98 µs | 796.86 KB |
| Mapping 1,000 users | 5 | Twinify | 267.35 µs | 2.49 µs | 2.33 µs | 804.67 KB |

</details>

<details><summary>.NET 10: error, standard deviation and environment</summary>

.NET 10.0.16, measured 2026-12-29. BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon); INTEL XEON PLATINUM 8573C 3.10GHz, 1 CPU, 4 logical and 2 physical cores.

| Scenario | Rank | Mapper | Mean | Error (99.9% CI) | StdDev | Allocated |
|:--|--:|:--|--:|--:|--:|--:|
| Mapping one user | 1 | Hand-written | 157.9 ns | 0.8 ns | 0.7 ns | 664 B |
| Mapping one user | 2 | Mapperly | 210.7 ns | 1.1 ns | 0.9 ns | 864 B |
| Mapping one user | 3 | Mapster | 242.3 ns | 1.8 ns | 1.7 ns | 744 B |
| Mapping one user | 4 | Twinify | 268.8 ns | 2.5 ns | 2.4 ns | 808 B |
| Mapping one user | 5 | AutoMapper | 276.7 ns | 3.7 ns | 3.3 ns | 800 B |
| Mapping 1,000 users | 1 | Hand-written | 170.25 µs | 1.24 µs | 1.22 µs | 664.05 KB |
| Mapping 1,000 users | 2 | Mapperly | 218.30 µs | 2.71 µs | 2.54 µs | 859.36 KB |
| Mapping 1,000 users | 3 | Mapster | 235.36 µs | 1.92 µs | 1.80 µs | 742.17 KB |
| Mapping 1,000 users | 4 | Twinify | 272.67 µs | 2.39 µs | 2.24 µs | 804.67 KB |
| Mapping 1,000 users | 5 | AutoMapper | 282.82 µs | 3.15 µs | 2.95 µs | 796.86 KB |

</details>

<details><summary>.NET 9: error, standard deviation and environment</summary>

.NET 9.0.23, measured 2026-12-29. BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon); INTEL XEON PLATINUM 8573C 3.10GHz, 1 CPU, 4 logical and 2 physical cores.

| Scenario | Rank | Mapper | Mean | Error (99.9% CI) | StdDev | Allocated |
|:--|--:|:--|--:|--:|--:|--:|
| Mapping one user | 1 | Hand-written | 251.9 ns | 1.5 ns | 1.4 ns | 744 B |
| Mapping one user | 2 | Mapperly | 291.3 ns | 2.5 ns | 2.2 ns | 864 B |
| Mapping one user | 3 | Mapster | 330.0 ns | 3.9 ns | 3.7 ns | 744 B |
| Mapping one user | 4 | AutoMapper | 349.2 ns | 2.2 ns | 2.0 ns | 800 B |
| Mapping one user | 5 | Twinify | 361.3 ns | 5.5 ns | 5.2 ns | 808 B |
| Mapping 1,000 users | 1 | Hand-written | 261.73 µs | 2.43 µs | 1.90 µs | 742.17 KB |
| Mapping 1,000 users | 2 | Mapperly | 297.62 µs | 5.77 µs | 6.87 µs | 859.36 KB |
| Mapping 1,000 users | 3 | Mapster | 325.31 µs | 2.78 µs | 2.47 µs | 742.17 KB |
| Mapping 1,000 users | 4 | Twinify | 344.70 µs | 3.19 µs | 2.83 µs | 804.67 KB |
| Mapping 1,000 users | 5 | AutoMapper | 373.99 µs | 4.73 µs | 4.43 µs | 796.86 KB |

</details>

<details><summary>.NET 8: error, standard deviation and environment</summary>

.NET 8.0.34, measured 2026-12-29. BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon); INTEL XEON PLATINUM 8573C 3.07GHz, 1 CPU, 4 logical and 2 physical cores.

| Scenario | Rank | Mapper | Mean | Error (99.9% CI) | StdDev | Allocated |
|:--|--:|:--|--:|--:|--:|--:|
| Mapping one user | 1 | Hand-written | 244.1 ns | 2.6 ns | 2.4 ns | 744 B |
| Mapping one user | 2 | Mapperly | 304.0 ns | 3.3 ns | 3.1 ns | 864 B |
| Mapping one user | 3 | Mapster | 326.3 ns | 5.2 ns | 4.9 ns | 744 B |
| Mapping one user | 4 | Twinify | 379.3 ns | 3.5 ns | 3.3 ns | 808 B |
| Mapping one user | 5 | AutoMapper | 405.3 ns | 5.7 ns | 5.4 ns | 800 B |
| Mapping 1,000 users | 1 | Hand-written | 259.11 µs | 2.01 µs | 1.78 µs | 742.17 KB |
| Mapping 1,000 users | 2 | Mapperly | 295.46 µs | 1.52 µs | 1.35 µs | 859.36 KB |
| Mapping 1,000 users | 3 | Mapster | 341.33 µs | 3.70 µs | 3.28 µs | 742.17 KB |
| Mapping 1,000 users | 4 | AutoMapper | 407.09 µs | 7.98 µs | 11.70 µs | 796.86 KB |
| Mapping 1,000 users | 5 | Twinify | 427.66 µs | 5.78 µs | 5.12 µs | 804.67 KB |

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
