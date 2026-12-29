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
_Last measured 2026-12-29. BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.10248); 13th Gen Intel Core i7-1355U 1.70GHz, 1 CPU, 12 logical and 10 physical cores._

![Bar chart: time to map one user with each mapper on .NET 11](results/single-user.svg)

### Mapping one user

| Mapper | .NET 11 | vs hand-written | Allocated |
|:--|--:|--:|--:|
| Hand-written | 263.3 ns | 1.00x | 744 B |
| Twinify | 324.0 ns | 1.23x | 808 B |
| Mapster | 330.6 ns | 1.26x | 744 B |
| AutoMapper | 379.4 ns | 1.44x | 800 B |
| Mapperly | 474.9 ns | 1.80x | 864 B |

### Mapping 1,000 users

| Mapper | .NET 11 | vs hand-written | Allocated |
|:--|--:|--:|--:|
| Hand-written | 328.75 µs | 1.00x | 742.17 KB |
| Mapster | 466.79 µs | 1.42x | 742.17 KB |
| Mapperly | 467.87 µs | 1.42x | 859.36 KB |
| Twinify | 475.17 µs | 1.45x | 804.67 KB |
| AutoMapper | 520.02 µs | 1.58x | 796.86 KB |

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
| Mapping one user | Hand-written | 263.3 ns | 738.2 ns | 40.5 ns | 744 B |
| Mapping one user | Twinify | 324.0 ns | 530.7 ns | 29.1 ns | 808 B |
| Mapping one user | Mapster | 330.6 ns | 364.4 ns | 20.0 ns | 744 B |
| Mapping one user | AutoMapper | 379.4 ns | 484.6 ns | 26.6 ns | 800 B |
| Mapping one user | Mapperly | 474.9 ns | 772.8 ns | 42.4 ns | 864 B |
| Mapping 1,000 users | Hand-written | 328.75 µs | 273.54 µs | 14.99 µs | 742.17 KB |
| Mapping 1,000 users | Mapster | 466.79 µs | 2.23 ms | 122.30 µs | 742.17 KB |
| Mapping 1,000 users | Mapperly | 467.87 µs | 958.47 µs | 52.54 µs | 859.36 KB |
| Mapping 1,000 users | Twinify | 475.17 µs | 447.32 µs | 24.52 µs | 804.67 KB |
| Mapping 1,000 users | AutoMapper | 520.02 µs | 1.86 ms | 102.15 µs | 796.86 KB |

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
