# .NET object mapper benchmarks

[![Benchmarks](https://github.com/StevenKamwaza/BenchmarkDotNetMappers/actions/workflows/benchmarks.yml/badge.svg)](https://github.com/StevenKamwaza/BenchmarkDotNetMappers/actions/workflows/benchmarks.yml)
[![CI](https://github.com/StevenKamwaza/BenchmarkDotNetMappers/actions/workflows/ci.yml/badge.svg)](https://github.com/StevenKamwaza/BenchmarkDotNetMappers/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)
[![PRs welcome](https://img.shields.io/badge/PRs-welcome-brightgreen.svg)](CONTRIBUTING.md)

How fast are the popular .NET object mappers, and how do they compare with writing the mapping by hand? This repo
measures them with [BenchmarkDotNet](https://benchmarkdotnet.org) on every .NET release from .NET 8 to the latest.
GitHub Actions re-runs everything monthly, and whenever a mapper is updated or added, then rewrites the results below.

**Is your favourite mapper missing?** [Adding one](CONTRIBUTING.md#add-a-mapper) takes a single small file.

## Results

<!-- BENCHMARKS:START -->
_Last measured 2026-12-29. BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.10248); 13th Gen Intel Core i7-1355U 1.70GHz, 1 CPU, 12 logical and 10 physical cores._

![Bar chart: time to map one user with each mapper on .NET 11](results/single-user.svg)

### Mapping one user

| Mapper | .NET 8 | .NET 9 | .NET 10 | .NET 11 | vs hand-written | Allocated |
|:--|--:|--:|--:|--:|--:|--:|
| Hand-written | 389.4 ns | 585.4 ns | 460.0 ns | 191.0 ns | 1.00x | 744 B |
| Mapperly | 415.7 ns | 442.5 ns | 454.1 ns | 200.1 ns | 1.05x | 864 B |
| Mapster | 713.2 ns | 524.2 ns | 404.0 ns | 209.2 ns | 1.10x | 744 B |
| AutoMapper | 386.3 ns | 951.4 ns | 334.4 ns | 233.8 ns | 1.22x | 800 B |
| Twinify | 649.9 ns | 553.2 ns | 454.3 ns | 291.1 ns | 1.52x | 808 B |

### Mapping 1,000 users

| Mapper | .NET 8 | .NET 9 | .NET 10 | .NET 11 | vs hand-written | Allocated |
|:--|--:|--:|--:|--:|--:|--:|
| Hand-written | 763.36 µs | 764.75 µs | 548.65 µs | 262.57 µs | 1.00x | 742.17 KB |
| Mapster | 578.69 µs | 657.41 µs | 442.24 µs | 277.04 µs | 1.06x | 742.17 KB |
| Mapperly | 500.09 µs | 687.17 µs | 526.30 µs | 350.31 µs | 1.33x | 859.36 KB |
| Twinify | 1.06 ms | 541.19 µs | 556.03 µs | 365.28 µs | 1.39x | 804.67 KB |
| AutoMapper | 643.66 µs | 1.08 ms | 591.66 µs | 539.99 µs | 2.06x | 796.86 KB |

Times are means. Ordering, "vs hand-written" and "Allocated" are for .NET 11.

### Versions measured

| Mapper | Version | Approach |
|:--|:--|:--|
| Hand-written | - | Plain C# |
| AutoMapper | [17.0.0](https://www.nuget.org/packages/AutoMapper) | Compiled expressions |
| Mapperly | [4.3.1](https://www.nuget.org/packages/Riok.Mapperly) | Source generator |
| Mapster | [10.0.16](https://www.nuget.org/packages/Mapster) | Compiled expressions |
| Twinify | [1.3.1](https://www.nuget.org/packages/Twinify) | Compiled expressions |

<details><summary>.NET 11: error, standard deviation and environment</summary>

.NET 11.0.0, measured 2026-12-29. BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.10248); 13th Gen Intel Core i7-1355U 1.70GHz, 1 CPU, 12 logical and 10 physical cores.

| Scenario | Mapper | Mean | Error (99.9% CI) | StdDev | Allocated |
|:--|:--|--:|--:|--:|--:|
| Mapping one user | Hand-written | 191.0 ns | 26.5 ns | 39.6 ns | 744 B |
| Mapping one user | Mapperly | 200.1 ns | 25.6 ns | 37.5 ns | 864 B |
| Mapping one user | Mapster | 209.2 ns | 18.1 ns | 26.5 ns | 744 B |
| Mapping one user | AutoMapper | 233.8 ns | 17.6 ns | 25.2 ns | 800 B |
| Mapping one user | Twinify | 291.1 ns | 28.5 ns | 40.0 ns | 808 B |
| Mapping 1,000 users | Hand-written | 262.57 µs | 19.40 µs | 27.83 µs | 742.17 KB |
| Mapping 1,000 users | Mapster | 277.04 µs | 18.79 µs | 26.95 µs | 742.17 KB |
| Mapping 1,000 users | Mapperly | 350.31 µs | 40.28 µs | 60.30 µs | 859.36 KB |
| Mapping 1,000 users | Twinify | 365.28 µs | 50.45 µs | 75.52 µs | 804.67 KB |
| Mapping 1,000 users | AutoMapper | 539.99 µs | 131.72 µs | 197.15 µs | 796.86 KB |

</details>

<details><summary>.NET 10: error, standard deviation and environment</summary>

.NET 10.0.15, measured 2026-12-29. BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.10248); 13th Gen Intel Core i7-1355U 1.70GHz, 1 CPU, 12 logical and 10 physical cores.

| Scenario | Mapper | Mean | Error (99.9% CI) | StdDev | Allocated |
|:--|:--|--:|--:|--:|--:|
| Mapping one user | AutoMapper | 334.4 ns | 29.0 ns | 40.7 ns | 800 B |
| Mapping one user | Mapster | 404.0 ns | 65.3 ns | 89.3 ns | 744 B |
| Mapping one user | Mapperly | 454.1 ns | 86.1 ns | 128.8 ns | 864 B |
| Mapping one user | Twinify | 454.3 ns | 48.0 ns | 70.4 ns | 808 B |
| Mapping one user | Hand-written | 460.0 ns | 38.1 ns | 57.0 ns | 664 B |
| Mapping 1,000 users | Mapster | 442.24 µs | 33.18 µs | 48.63 µs | 742.17 KB |
| Mapping 1,000 users | Mapperly | 526.30 µs | 59.00 µs | 86.48 µs | 859.36 KB |
| Mapping 1,000 users | Hand-written | 548.65 µs | 37.86 µs | 55.50 µs | 664.05 KB |
| Mapping 1,000 users | Twinify | 556.03 µs | 45.68 µs | 66.96 µs | 804.67 KB |
| Mapping 1,000 users | AutoMapper | 591.66 µs | 87.09 µs | 124.90 µs | 796.86 KB |

</details>

<details><summary>.NET 9: error, standard deviation and environment</summary>

.NET 9.0.23, measured 2026-12-29. BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.10248); 13th Gen Intel Core i7-1355U 1.70GHz, 1 CPU, 12 logical and 10 physical cores.

| Scenario | Mapper | Mean | Error (99.9% CI) | StdDev | Allocated |
|:--|:--|--:|--:|--:|--:|
| Mapping one user | Mapperly | 442.5 ns | 66.5 ns | 99.6 ns | 864 B |
| Mapping one user | Mapster | 524.2 ns | 73.2 ns | 109.6 ns | 744 B |
| Mapping one user | Twinify | 553.2 ns | 93.6 ns | 140.1 ns | 808 B |
| Mapping one user | Hand-written | 585.4 ns | 38.9 ns | 58.2 ns | 744 B |
| Mapping one user | AutoMapper | 951.4 ns | 72.0 ns | 107.7 ns | 800 B |
| Mapping 1,000 users | Twinify | 541.19 µs | 63.58 µs | 87.02 µs | 804.67 KB |
| Mapping 1,000 users | Mapster | 657.41 µs | 107.21 µs | 160.47 µs | 742.17 KB |
| Mapping 1,000 users | Mapperly | 687.17 µs | 72.49 µs | 108.50 µs | 859.36 KB |
| Mapping 1,000 users | Hand-written | 764.75 µs | 21.32 µs | 31.25 µs | 742.17 KB |
| Mapping 1,000 users | AutoMapper | 1.08 ms | 135.07 µs | 202.16 µs | 796.86 KB |

</details>

<details><summary>.NET 8: error, standard deviation and environment</summary>

.NET 8.0.34, measured 2026-12-29. BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.10248); 13th Gen Intel Core i7-1355U 1.70GHz, 1 CPU, 12 logical and 10 physical cores.

| Scenario | Mapper | Mean | Error (99.9% CI) | StdDev | Allocated |
|:--|:--|--:|--:|--:|--:|
| Mapping one user | AutoMapper | 386.3 ns | 64.3 ns | 94.2 ns | 800 B |
| Mapping one user | Hand-written | 389.4 ns | 71.3 ns | 106.7 ns | 744 B |
| Mapping one user | Mapperly | 415.7 ns | 59.9 ns | 87.8 ns | 864 B |
| Mapping one user | Twinify | 649.9 ns | 98.9 ns | 148.1 ns | 808 B |
| Mapping one user | Mapster | 713.2 ns | 40.5 ns | 60.6 ns | 744 B |
| Mapping 1,000 users | Mapperly | 500.09 µs | 88.85 µs | 132.98 µs | 859.36 KB |
| Mapping 1,000 users | Mapster | 578.69 µs | 59.01 µs | 88.33 µs | 742.17 KB |
| Mapping 1,000 users | AutoMapper | 643.66 µs | 194.53 µs | 291.17 µs | 796.86 KB |
| Mapping 1,000 users | Hand-written | 763.36 µs | 120.78 µs | 180.78 µs | 742.17 KB |
| Mapping 1,000 users | Twinify | 1.06 ms | 219.51 µs | 328.56 µs | 804.67 KB |

</details>

<!-- BENCHMARKS:END -->

## What is measured

Every mapper turns the same `User` into a `UserDto` ([Models.cs](Models.cs)). That involves:

- copying simple properties
- flattening `Address.City` into `AddressCity`
- computing `FullName` and each order's `Total`
- mapping a list of orders, each with its own list of items

It is measured for one user, and for a loop over 1,000 users.

### Keeping it fair

- **Correctness comes first.** Every mapper's output must match the hand-written code exactly, or nothing runs.
- **Setup is not timed.** Configuration and compilation happen before measurement starts.
- **Computed values are shared.** `FullName` and `Total` come from the same methods for every mapper
  ([ComputedValues.cs](ComputedValues.cs)), so the results show the cost of the mapper, not of the calculation.
- **One machine per run.** In CI, all frameworks run one after another in the same job, so columns are comparable.
- **Everyone pays the same overhead.** Each mapper, including the hand-written code, is called through one small interface.
- **Disclosure:** this repo is maintained by the author of [Twinify](https://github.com/stevenkamwaza/twinify). If you
  think any mapper is configured unfairly, please open an issue or a pull request.

The numbers above are means. Each framework's error and standard deviation are shown below its table. Shared CI
machines and laptops are noisy, so a gap that is smaller than the error is not a real difference. Compare results
within one run rather than against numbers from elsewhere, and measure your own models before choosing a mapper on
speed alone.

## Run it yourself

```bash
git clone https://github.com/StevenKamwaza/BenchmarkDotNetMappers.git
cd BenchmarkDotNetMappers
dotnet run -c Release -f net10.0
```

The project targets every measured framework, so building it needs the newest .NET SDK. If you don't have that, set the
`BenchmarkFrameworks` environment variable to the ones you do have, for example `net10.0`.

| Command | What it does |
|:--|:--|
| `dotnet run -c Release -f net10.0` | Runs the benchmarks; full output goes to `BenchmarkResults/` |
| `dotnet run -c Release -f net10.0 -- --filter "*SingleUser*"` | Runs one scenario |
| `dotnet run -c Release -f net10.0 -- verify` | Checks that every mapper produces correct output |
| `dotnet run -c Release -f net10.0 -- --save` | Runs the benchmarks and saves them to `results/net10.0.json` |
| `dotnet run -c Release -f net10.0 -- report` | Rewrites the results above from `results/` |

## Contributing

New mappers, new scenarios and fairer configurations are all welcome. See [CONTRIBUTING.md](CONTRIBUTING.md).

## License

[MIT](LICENSE). The mappers have their own licenses; AutoMapper 15 and later is RPL-1.5 or commercial.
