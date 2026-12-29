using System.Globalization;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Environments;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Loggers;
using BenchmarkDotNet.Running;
using BenchmarkDotNet.Toolchains.CsProj;
using BenchmarkDotNet.Toolchains.DotNetCli;
using TwinifyBenchmarks;
using TwinifyBenchmarks.Reporting;

// Usage (always with -c Release and -f <framework>):
//   dotnet run -c Release -f net10.0              run the benchmarks
//   dotnet run -c Release -f net10.0 -- --save    ...and save them to results/net10.0.json
//   dotnet run -c Release -f net10.0 -- verify    check that every mapper produces correct output
//   dotnet run -c Release -f net10.0 -- report    regenerate README.md from results/
// Any other arguments go to BenchmarkDotNet, e.g. --job Dry or --filter *SingleUser*

// Keeps the generated README identical whatever the machine's locale is.
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var repositoryRoot = FindRepositoryRoot();

switch (args.FirstOrDefault())
{
    case "verify":
        return Verification.Run() ? 0 : 1;

    case "report":
        ReadmeReport.Update(repositoryRoot);
        Console.WriteLine("README.md updated.");
        return 0;
}

if (!Verification.Run())
{
    return 1;
}

// BenchmarkResults/ is git-ignored scratch output: the full log plus BenchmarkDotNet's own exports.
var artifactsPath = Path.Combine(repositoryRoot, "BenchmarkResults");
Directory.CreateDirectory(artifactsPath);
var logFilePath = Path.Combine(artifactsPath, $"benchmark-log-{DateTime.Now:yyyyMMdd_HHmmss}.txt");

// AutoFlush + FileShare.Read means the log can be followed during the run, and survives an interruption.
using var logWriter = new StreamWriter(File.Open(logFilePath, FileMode.Create, FileAccess.Write, FileShare.Read))
{
    AutoFlush = true,
};

// BenchmarkDotNet 0.15.8 throws on .NET versions newer than 10, because it can't look up their names. For
// those, label the job as .NET 10 but build and run it on the real framework. The label only shows up in
// BenchmarkDotNet's own output; results/ and the README record the actual runtime.
//
// Capping the iterations (the default is 100) keeps a run on a noisy machine to a reasonable length.
var job = Job.Default.WithMaxIterationCount(30);
if (Environment.Version.Major > 10)
{
    var framework = $"net{Environment.Version.ToString(2)}";
    job = job
        .WithRuntime(CoreRuntime.Core10_0)
        .WithToolchain(CsProjCoreToolchain.From(new NetCoreAppSettings(framework, null!, framework)));
}

// DefaultConfig already logs to the console and exports CSV, HTML and GitHub Markdown.
var config = ManualConfig.Create(DefaultConfig.Instance)
    .WithArtifactsPath(artifactsPath)
    .AddJob(job.AsMutator()) // a mutator also applies to jobs chosen on the command line, e.g. --job Dry
    .AddLogger(new StreamLogger(logWriter));

var summary = BenchmarkRunner.Run<MapperBenchmarks>(config, args.Where(a => a != "--save").ToArray());

if (args.Contains("--save"))
{
    var path = FrameworkResults.FromSummary(summary).Save(Path.Combine(repositoryRoot, "results"));
    Console.WriteLine($"Saved {path}");
}

return summary.HasCriticalValidationErrors || summary.Reports.Any(r => !r.Success) ? 1 : 0;

static string FindRepositoryRoot()
{
    var directory = new DirectoryInfo(Directory.GetCurrentDirectory());
    while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "TwinifyBenchmarks.csproj")))
    {
        directory = directory.Parent;
    }

    return directory?.FullName
        ?? throw new InvalidOperationException("Run this from inside the TwinifyBenchmarks repository.");
}
