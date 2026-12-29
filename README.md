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
_Last measured 2026-12-29. BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon); INTEL XEON PLATINUM 8573C 3.10GHz, 1 CPU, 4 logical and 2 physical cores._

![Bar chart: time to map one user with each mapper on .NET 11](results/single-user.svg)

### Mapping one user

| Mapper | .NET 8 | .NET 9 | .NET 10 | .NET 11 | vs hand-written | Allocated |
|:--|--:|--:|--:|--:|--:|--:|
| Hand-written | 244.1 ns | 251.9 ns | 157.9 ns | 169.3 ns | 1.00x | 744 B |
| Mapperly | 304.0 ns | 291.3 ns | 210.7 ns | 204.4 ns | 1.21x | 864 B |
| Mapster | 326.3 ns | 330.0 ns | 242.3 ns | 226.5 ns | 1.34x | 744 B |
| Twinify | 379.3 ns | 361.3 ns | 268.8 ns | 260.5 ns | 1.54x | 808 B |
| AutoMapper | 405.3 ns | 349.2 ns | 276.7 ns | 273.3 ns | 1.61x | 800 B |

### Mapping 1,000 users

| Mapper | .NET 8 | .NET 9 | .NET 10 | .NET 11 | vs hand-written | Allocated |
|:--|--:|--:|--:|--:|--:|--:|
| Hand-written | 259.11 µs | 261.73 µs | 170.25 µs | 175.44 µs | 1.00x | 742.17 KB |
| Mapperly | 295.46 µs | 297.62 µs | 218.30 µs | 218.10 µs | 1.24x | 859.36 KB |
| Mapster | 341.33 µs | 325.31 µs | 235.36 µs | 239.21 µs | 1.36x | 742.17 KB |
| AutoMapper | 407.09 µs | 373.99 µs | 282.82 µs | 266.40 µs | 1.52x | 796.86 KB |
| Twinify | 427.66 µs | 344.70 µs | 272.67 µs | 267.35 µs | 1.52x | 804.67 KB |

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

.NET 11.0.1, measured 2026-12-29. BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon); INTEL XEON PLATINUM 8573C 3.10GHz, 1 CPU, 4 logical and 2 physical cores.

| Scenario | Mapper | Mean | Error (99.9% CI) | StdDev | Allocated |
|:--|:--|--:|--:|--:|--:|
| Mapping one user | Hand-written | 169.3 ns | 1.3 ns | 1.2 ns | 744 B |
| Mapping one user | Mapperly | 204.4 ns | 0.9 ns | 0.8 ns | 864 B |
| Mapping one user | Mapster | 226.5 ns | 1.0 ns | 0.9 ns | 744 B |
| Mapping one user | Twinify | 260.5 ns | 3.4 ns | 3.0 ns | 808 B |
| Mapping one user | AutoMapper | 273.3 ns | 4.0 ns | 3.5 ns | 800 B |
| Mapping 1,000 users | Hand-written | 175.44 µs | 1.72 µs | 1.52 µs | 742.17 KB |
| Mapping 1,000 users | Mapperly | 218.10 µs | 2.04 µs | 1.91 µs | 859.36 KB |
| Mapping 1,000 users | Mapster | 239.21 µs | 2.72 µs | 2.55 µs | 742.17 KB |
| Mapping 1,000 users | AutoMapper | 266.40 µs | 2.11 µs | 1.98 µs | 796.86 KB |
| Mapping 1,000 users | Twinify | 267.35 µs | 2.49 µs | 2.33 µs | 804.67 KB |

</details>

<details><summary>.NET 10: error, standard deviation and environment</summary>

.NET 10.0.16, measured 2026-12-29. BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon); INTEL XEON PLATINUM 8573C 3.10GHz, 1 CPU, 4 logical and 2 physical cores.

| Scenario | Mapper | Mean | Error (99.9% CI) | StdDev | Allocated |
|:--|:--|--:|--:|--:|--:|
| Mapping one user | Hand-written | 157.9 ns | 0.8 ns | 0.7 ns | 664 B |
| Mapping one user | Mapperly | 210.7 ns | 1.1 ns | 0.9 ns | 864 B |
| Mapping one user | Mapster | 242.3 ns | 1.8 ns | 1.7 ns | 744 B |
| Mapping one user | Twinify | 268.8 ns | 2.5 ns | 2.4 ns | 808 B |
| Mapping one user | AutoMapper | 276.7 ns | 3.7 ns | 3.3 ns | 800 B |
| Mapping 1,000 users | Hand-written | 170.25 µs | 1.24 µs | 1.22 µs | 664.05 KB |
| Mapping 1,000 users | Mapperly | 218.30 µs | 2.71 µs | 2.54 µs | 859.36 KB |
| Mapping 1,000 users | Mapster | 235.36 µs | 1.92 µs | 1.80 µs | 742.17 KB |
| Mapping 1,000 users | Twinify | 272.67 µs | 2.39 µs | 2.24 µs | 804.67 KB |
| Mapping 1,000 users | AutoMapper | 282.82 µs | 3.15 µs | 2.95 µs | 796.86 KB |

</details>

<details><summary>.NET 9: error, standard deviation and environment</summary>

.NET 9.0.23, measured 2026-12-29. BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon); INTEL XEON PLATINUM 8573C 3.10GHz, 1 CPU, 4 logical and 2 physical cores.

| Scenario | Mapper | Mean | Error (99.9% CI) | StdDev | Allocated |
|:--|:--|--:|--:|--:|--:|
| Mapping one user | Hand-written | 251.9 ns | 1.5 ns | 1.4 ns | 744 B |
| Mapping one user | Mapperly | 291.3 ns | 2.5 ns | 2.2 ns | 864 B |
| Mapping one user | Mapster | 330.0 ns | 3.9 ns | 3.7 ns | 744 B |
| Mapping one user | AutoMapper | 349.2 ns | 2.2 ns | 2.0 ns | 800 B |
| Mapping one user | Twinify | 361.3 ns | 5.5 ns | 5.2 ns | 808 B |
| Mapping 1,000 users | Hand-written | 261.73 µs | 2.43 µs | 1.90 µs | 742.17 KB |
| Mapping 1,000 users | Mapperly | 297.62 µs | 5.77 µs | 6.87 µs | 859.36 KB |
| Mapping 1,000 users | Mapster | 325.31 µs | 2.78 µs | 2.47 µs | 742.17 KB |
| Mapping 1,000 users | Twinify | 344.70 µs | 3.19 µs | 2.83 µs | 804.67 KB |
| Mapping 1,000 users | AutoMapper | 373.99 µs | 4.73 µs | 4.43 µs | 796.86 KB |

</details>

<details><summary>.NET 8: error, standard deviation and environment</summary>

.NET 8.0.34, measured 2026-12-29. BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon); INTEL XEON PLATINUM 8573C 3.07GHz, 1 CPU, 4 logical and 2 physical cores.

| Scenario | Mapper | Mean | Error (99.9% CI) | StdDev | Allocated |
|:--|:--|--:|--:|--:|--:|
| Mapping one user | Hand-written | 244.1 ns | 2.6 ns | 2.4 ns | 744 B |
| Mapping one user | Mapperly | 304.0 ns | 3.3 ns | 3.1 ns | 864 B |
| Mapping one user | Mapster | 326.3 ns | 5.2 ns | 4.9 ns | 744 B |
| Mapping one user | Twinify | 379.3 ns | 3.5 ns | 3.3 ns | 808 B |
| Mapping one user | AutoMapper | 405.3 ns | 5.7 ns | 5.4 ns | 800 B |
| Mapping 1,000 users | Hand-written | 259.11 µs | 2.01 µs | 1.78 µs | 742.17 KB |
| Mapping 1,000 users | Mapperly | 295.46 µs | 1.52 µs | 1.35 µs | 859.36 KB |
| Mapping 1,000 users | Mapster | 341.33 µs | 3.70 µs | 3.28 µs | 742.17 KB |
| Mapping 1,000 users | AutoMapper | 407.09 µs | 7.98 µs | 11.70 µs | 796.86 KB |
| Mapping 1,000 users | Twinify | 427.66 µs | 5.78 µs | 5.12 µs | 804.67 KB |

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
