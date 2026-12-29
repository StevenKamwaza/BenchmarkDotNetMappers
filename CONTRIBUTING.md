# Contributing

Thanks for helping! New mappers, new scenarios, fairer configurations and documentation fixes are all welcome.
For anything large, please open an issue first so we can agree on the approach.

## Set up

You need the newest .NET SDK, because the project targets every measured framework. If you have an older one, limit the
project to what you have:

```bash
export BenchmarkFrameworks=net10.0        # bash
$env:BenchmarkFrameworks = "net10.0"      # PowerShell
```

Then check that everything works:

```bash
dotnet run -c Release -f net10.0 -- verify
```

## Add a mapper

**1. Reference the package** in `TwinifyBenchmarks.csproj`:

```xml
<PackageReference Include="MyMapper" Version="1.2.3" />
```

**2. Add an adapter** in `Mappers/MyMapperContender.cs`:

```csharp
using TwinifyBenchmarks.Models;

namespace TwinifyBenchmarks.Mappers;

public sealed class MyMapperContender : IMapperContender
{
    // Configure the mapper here or in the constructor. Setup is not timed.
    private readonly MyMapper _mapper = new();

    public string Approach => "Source generator"; // or "Compiled expressions", "Reflection", ...

    public string? Package => "MyMapper"; // the NuGet package id

    public UserDto Map(User user) => _mapper.Map<UserDto>(user);
}
```

`MapsterContender.cs` and `MapperlyContender.cs` are good examples to copy.

**3. Register it** in `Mappers/MapperRegistry.cs`:

```csharp
["MyMapper"] = () => new MyMapperContender(),
```

**4. Check it:**

```bash
dotnet run -c Release -f net10.0 -- verify       # is the output correct?
dotnet run -c Release -f net10.0 -- --job Dry    # do the benchmarks start?
```

Then open a pull request. After it is merged, CI runs the full benchmarks and adds the mapper to the README.

### Rules for mappers

- Use a published, stable NuGet package that works on every measured framework.
- The package must be an optimized (Release) build; BenchmarkDotNet refuses to run otherwise. AgileMapper 1.8.1 is
  not included for this reason.
- Configure it the way its documentation recommends. Don't hand-write the mapping inside the adapter.
- The library must do all of the mapping. For `FullName` and `Total`, configure it to call the shared methods in
  `ComputedValues.cs`, so that the calculation costs the same for everyone.

## Add a scenario

Add a `[Benchmark]` method to `MapperBenchmarks.cs`, then give it a title in `Scenarios` in
`Reporting/ReadmeReport.cs`. If it needs new models, extend `IMapperContender`, and cover the new output in
`Verification.cs`.

## Automated updates

Dependabot checks NuGet and GitHub Actions once a day, which is the fastest schedule GitHub allows. A separate
workflow checks NuGet and generally available .NET releases every 6 hours, then opens or refreshes one pull request
when a package or target framework is behind. Twinify and Twinify.Abstractions are updated together.

Dependabot pull requests stay open for 48 hours. During that time, and again just before merge, the repository
inspects the changed files, scans for known vulnerabilities, and checks that every mapper still produces the
hand-written result on every measured framework. If those gates pass, the Dependabot pull request is merged
automatically. If any gate fails, it stays open for manual review.

The 6-hour NuGet and target-framework pull request is not merged automatically.

## Please don't commit results

`results/` and the generated part of `README.md` are updated by CI, so that all published numbers come from the same
kind of machine.
