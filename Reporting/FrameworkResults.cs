using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.Json;
using BenchmarkDotNet.Reports;

namespace TwinifyBenchmarks.Reporting;

public sealed record Measurement(
    string Scenario,
    string Mapper,
    double MeanNs,
    double ErrorNs,
    double StdDevNs,
    long AllocatedBytes);

/// <summary>One framework's results, stored as results/net{version}.json.</summary>
public sealed record FrameworkResults(
    string Framework,
    string Runtime,
    string Environment,
    string Date,
    SortedDictionary<string, string> Packages,
    List<Measurement> Measurements)
{
    private const string PackagePrefix = "Package:";

    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public Version Version => Version.Parse(Framework["net".Length..]);

    public string DisplayName => $".NET {Version.Major}";

    public Measurement? Find(string scenario, string mapper) =>
        Measurements.Find(m => m.Scenario == scenario && m.Mapper == mapper);

    /// <summary>Throws if any benchmark failed, so that incomplete results are never published.</summary>
    public static FrameworkResults FromSummary(Summary summary)
    {
        var measurements = new List<Measurement>();
        foreach (var benchmark in summary.BenchmarksCases)
        {
            var report = summary[benchmark];
            var statistics = report?.ResultStatistics
                ?? throw new InvalidOperationException($"No results for {benchmark.DisplayInfo}.");

            if (statistics.N < 2)
            {
                throw new InvalidOperationException("Single-iteration runs, such as --job Dry, can't be saved.");
            }

            measurements.Add(new Measurement(
                benchmark.Descriptor.WorkloadMethod.Name,
                (string)benchmark.Parameters[nameof(MapperBenchmarks.Mapper)],
                Math.Round(statistics.Mean, 3),
                Math.Round(statistics.GetConfidenceInterval(Perfolizer.Mathematics.Common.ConfidenceLevel.L999).Margin, 3),
                Math.Round(statistics.StandardDeviation, 3),
                report.GcStats.GetBytesAllocatedPerOperation(benchmark) ?? 0));
        }

        if (measurements.Count == 0)
        {
            throw new InvalidOperationException("No benchmarks were run.");
        }

        var packages = typeof(FrameworkResults).Assembly
            .GetCustomAttributes<AssemblyMetadataAttribute>()
            .Where(a => a.Key.StartsWith(PackagePrefix, StringComparison.Ordinal))
            .ToDictionary(a => a.Key[PackagePrefix.Length..], a => a.Value ?? "");

        // The first two lines are the BenchmarkDotNet version + OS, and the CPU.
        var environment = string.Join("; ", summary.HostEnvironmentInfo.ToFormattedString().Take(2));

        return new FrameworkResults(
            $"net{System.Environment.Version.ToString(2)}",
            RuntimeInformation.FrameworkDescription,
            environment,
            DateTime.UtcNow.ToString("yyyy-MM-dd"),
            new SortedDictionary<string, string>(packages, StringComparer.Ordinal),
            measurements);
    }

    public string Save(string directory)
    {
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, $"{Framework}.json");
        File.WriteAllText(path, JsonSerializer.Serialize(this, JsonOptions).ReplaceLineEndings("\n") + "\n");
        return path;
    }

    /// <summary>All saved results, oldest framework first.</summary>
    public static List<FrameworkResults> LoadAll(string directory) =>
        Directory.EnumerateFiles(directory, "net*.json")
            .Select(path => JsonSerializer.Deserialize<FrameworkResults>(File.ReadAllText(path))!)
            .OrderBy(r => r.Version)
            .ToList();
}
