# .NET object mapper benchmarks

[![Benchmarks](https://github.com/StevenKamwaza/TwinifyBenchmarks/actions/workflows/benchmarks.yml/badge.svg)](https://github.com/StevenKamwaza/TwinifyBenchmarks/actions/workflows/benchmarks.yml)
[![CI](https://github.com/StevenKamwaza/TwinifyBenchmarks/actions/workflows/ci.yml/badge.svg)](https://github.com/StevenKamwaza/TwinifyBenchmarks/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)
[![PRs welcome](https://img.shields.io/badge/PRs-welcome-brightgreen.svg)](CONTRIBUTING.md)

How fast are the popular .NET object mappers, and how do they compare with writing the mapping by hand? This repo
measures them with [BenchmarkDotNet](https://benchmarkdotnet.org) on every .NET release from .NET 8 to the latest.
GitHub Actions re-runs everything monthly, and whenever a mapper is updated or added, then rewrites the results below.

**Is your favourite mapper missing?** [Adding one](CONTRIBUTING.md#add-a-mapper) takes a single small file.

## Results

<!-- BENCHMARKS:START -->
_Last measured 2026-12-29. BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon); AMD EPYC 7763 3.20GHz, 1 CPU, 4 logical and 2 physical cores._

![Bar chart: time to map one user with each mapper on .NET 11](results/single-user.svg)

### Mapping one user

| Mapper | .NET 8 | .NET 9 | .NET 10 | .NET 11 | vs hand-written | Allocated |
|:--|--:|--:|--:|--:|--:|--:|
| Hand-written | 246.6 ns | 238.6 ns | 171.8 ns | 202.3 ns | 1.00x | 744 B |
| Mapperly | 286.7 ns | 268.1 ns | 256.9 ns | 239.1 ns | 1.18x | 864 B |
| Mapster | 326.0 ns | 302.4 ns | 271.8 ns | 268.8 ns | 1.33x | 744 B |
| Twinify | 399.4 ns | 353.9 ns | 324.7 ns | 294.9 ns | 1.46x | 808 B |
| AutoMapper | 379.4 ns | 355.1 ns | 339.2 ns | 315.2 ns | 1.56x | 800 B |

### Mapping 1,000 users

| Mapper | .NET 8 | .NET 9 | .NET 10 | .NET 11 | vs hand-written | Allocated |
|:--|--:|--:|--:|--:|--:|--:|
| Hand-written | 274.71 µs | 263.89 µs | 202.89 µs | 227.64 µs | 1.00x | 742.17 KB |
| Mapster | 348.53 µs | 326.10 µs | 294.42 µs | 288.40 µs | 1.27x | 742.17 KB |
| Mapperly | 325.88 µs | 310.07 µs | 301.70 µs | 294.40 µs | 1.29x | 859.36 KB |
| Twinify | 461.80 µs | 397.71 µs | 376.93 µs | 366.62 µs | 1.61x | 804.67 KB |
| AutoMapper | 404.06 µs | 390.47 µs | 363.45 µs | 371.32 µs | 1.63x | 796.86 KB |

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

.NET 11.0.1, measured 2026-12-29. BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon); AMD EPYC 7763 3.20GHz, 1 CPU, 4 logical and 2 physical cores.

| Scenario | Mapper | Mean | Error (99.9% CI) | StdDev | Allocated |
|:--|:--|--:|--:|--:|--:|
| Mapping one user | Hand-written | 202.3 ns | 1.6 ns | 1.3 ns | 744 B |
| Mapping one user | Mapperly | 239.1 ns | 1.8 ns | 1.6 ns | 864 B |
| Mapping one user | Mapster | 268.8 ns | 1.5 ns | 1.4 ns | 744 B |
| Mapping one user | Twinify | 294.9 ns | 3.2 ns | 2.7 ns | 808 B |
| Mapping one user | AutoMapper | 315.2 ns | 1.9 ns | 1.8 ns | 800 B |
| Mapping 1,000 users | Hand-written | 227.64 µs | 712.4 ns | 666.3 ns | 742.17 KB |
| Mapping 1,000 users | Mapster | 288.40 µs | 2.03 µs | 1.89 µs | 742.17 KB |
| Mapping 1,000 users | Mapperly | 294.40 µs | 1.86 µs | 1.74 µs | 859.36 KB |
| Mapping 1,000 users | Twinify | 366.62 µs | 2.56 µs | 2.40 µs | 804.67 KB |
| Mapping 1,000 users | AutoMapper | 371.32 µs | 1.92 µs | 1.79 µs | 796.86 KB |

</details>

<details><summary>.NET 10: error, standard deviation and environment</summary>

.NET 10.0.16, measured 2026-12-29. BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon); AMD EPYC 7763 3.13GHz, 1 CPU, 4 logical and 2 physical cores.

| Scenario | Mapper | Mean | Error (99.9% CI) | StdDev | Allocated |
|:--|:--|--:|--:|--:|--:|
| Mapping one user | Hand-written | 171.8 ns | 0.6 ns | 0.5 ns | 664 B |
| Mapping one user | Mapperly | 256.9 ns | 1.4 ns | 1.3 ns | 864 B |
| Mapping one user | Mapster | 271.8 ns | 0.9 ns | 0.9 ns | 744 B |
| Mapping one user | Twinify | 324.7 ns | 0.8 ns | 0.7 ns | 808 B |
| Mapping one user | AutoMapper | 339.2 ns | 2.1 ns | 1.8 ns | 800 B |
| Mapping 1,000 users | Hand-written | 202.89 µs | 677.7 ns | 600.8 ns | 664.05 KB |
| Mapping 1,000 users | Mapster | 294.42 µs | 2.24 µs | 2.10 µs | 742.17 KB |
| Mapping 1,000 users | Mapperly | 301.70 µs | 983.5 ns | 871.8 ns | 859.36 KB |
| Mapping 1,000 users | AutoMapper | 363.45 µs | 3.63 µs | 3.03 µs | 796.86 KB |
| Mapping 1,000 users | Twinify | 376.93 µs | 5.93 µs | 5.26 µs | 804.67 KB |

</details>

<details><summary>.NET 9: error, standard deviation and environment</summary>

.NET 9.0.23, measured 2026-12-29. BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon); AMD EPYC 7763 3.13GHz, 1 CPU, 4 logical and 2 physical cores.

| Scenario | Mapper | Mean | Error (99.9% CI) | StdDev | Allocated |
|:--|:--|--:|--:|--:|--:|
| Mapping one user | Hand-written | 238.6 ns | 1.9 ns | 1.7 ns | 744 B |
| Mapping one user | Mapperly | 268.1 ns | 1.3 ns | 1.2 ns | 864 B |
| Mapping one user | Mapster | 302.4 ns | 1.0 ns | 0.8 ns | 744 B |
| Mapping one user | Twinify | 353.9 ns | 2.0 ns | 1.8 ns | 808 B |
| Mapping one user | AutoMapper | 355.1 ns | 2.9 ns | 2.4 ns | 800 B |
| Mapping 1,000 users | Hand-written | 263.89 µs | 1.41 µs | 1.32 µs | 742.17 KB |
| Mapping 1,000 users | Mapperly | 310.07 µs | 1.86 µs | 1.74 µs | 859.36 KB |
| Mapping 1,000 users | Mapster | 326.10 µs | 904.8 ns | 802.1 ns | 742.17 KB |
| Mapping 1,000 users | AutoMapper | 390.47 µs | 2.02 µs | 1.79 µs | 796.86 KB |
| Mapping 1,000 users | Twinify | 397.71 µs | 2.23 µs | 2.08 µs | 804.67 KB |

</details>

<details><summary>.NET 8: error, standard deviation and environment</summary>

.NET 8.0.34, measured 2026-12-29. BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon); AMD EPYC 7763 2.70GHz, 1 CPU, 4 logical and 2 physical cores.

| Scenario | Mapper | Mean | Error (99.9% CI) | StdDev | Allocated |
|:--|:--|--:|--:|--:|--:|
| Mapping one user | Hand-written | 246.6 ns | 1.6 ns | 1.4 ns | 744 B |
| Mapping one user | Mapperly | 286.7 ns | 4.0 ns | 3.7 ns | 864 B |
| Mapping one user | Mapster | 326.0 ns | 1.9 ns | 1.6 ns | 744 B |
| Mapping one user | AutoMapper | 379.4 ns | 2.9 ns | 2.5 ns | 800 B |
| Mapping one user | Twinify | 399.4 ns | 1.6 ns | 1.4 ns | 808 B |
| Mapping 1,000 users | Hand-written | 274.71 µs | 1.08 µs | 1.01 µs | 742.17 KB |
| Mapping 1,000 users | Mapperly | 325.88 µs | 2.02 µs | 1.89 µs | 859.36 KB |
| Mapping 1,000 users | Mapster | 348.53 µs | 1.49 µs | 1.39 µs | 742.17 KB |
| Mapping 1,000 users | AutoMapper | 404.06 µs | 2.26 µs | 2.11 µs | 796.86 KB |
| Mapping 1,000 users | Twinify | 461.80 µs | 3.77 µs | 3.34 µs | 804.67 KB |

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

CI runs on shared GitHub machines, so small differences between mappers are noise. Compare results within one run
rather than against numbers from elsewhere, and measure your own models before choosing a mapper on speed alone.

## Run it yourself

```bash
git clone https://github.com/StevenKamwaza/TwinifyBenchmarks.git
cd TwinifyBenchmarks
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
