using System.Text;
using TwinifyBenchmarks.Mappers;

namespace TwinifyBenchmarks.Reporting;

/// <summary>Rewrites the generated section of README.md, and the charts, from results/*.json.</summary>
public static class ReadmeReport
{
    private const string StartMarker = "<!-- BENCHMARKS:START -->";
    private const string EndMarker = "<!-- BENCHMARKS:END -->";

    private static readonly (string Method, string Title, string ChartFile)[] Scenarios =
    [
        (nameof(MapperBenchmarks.SingleUser), "Mapping one user", "single-user.svg"),
        (nameof(MapperBenchmarks.ThousandUsers), "Mapping 1,000 users", "thousand-users.svg"),
    ];

    public static void Update(string repositoryRoot)
    {
        var resultsDirectory = Path.Combine(repositoryRoot, "results");
        var results = FrameworkResults.LoadAll(resultsDirectory);
        if (results.Count == 0)
        {
            throw new InvalidOperationException($"No results found in {resultsDirectory}.");
        }

        var latest = results[^1];
        foreach (var (method, title, chartFile) in Scenarios)
        {
            var baseline = latest.Find(method, MapperRegistry.Baseline);
            File.WriteAllText(
                Path.Combine(resultsDirectory, chartFile),
                BarChart.Render(
                    $"{title} on {latest.DisplayName}",
                    "Mean time, fastest first. Lower is better. Grey is the hand-written baseline.",
                    Ranked(latest, method).Select(m => (
                        m.Mapper,
                        m.MeanNs,
                        ChartValue(m, baseline),
                        m.Mapper == MapperRegistry.Baseline)).ToList()));
        }

        var readmePath = Path.Combine(repositoryRoot, "README.md");
        var readme = File.ReadAllText(readmePath).ReplaceLineEndings("\n");
        var start = readme.IndexOf(StartMarker, StringComparison.Ordinal);
        var end = readme.IndexOf(EndMarker, StringComparison.Ordinal);
        if (start < 0 || end < start)
        {
            throw new InvalidOperationException($"README.md must contain {StartMarker} followed by {EndMarker}.");
        }

        File.WriteAllText(readmePath, readme[..(start + StartMarker.Length)] + "\n" + Render(results) + readme[end..]);
    }

    private static string Render(List<FrameworkResults> results)
    {
        var latest = results[^1];
        var newestFirst = Enumerable.Reverse(results).ToList();
        var md = new StringBuilder();

        Line(md, $"_Last measured {latest.Date}. {latest.Environment}._");
        Line(md);
        Line(md, Snapshot(latest));
        Line(md);

        Line(md, "### At a glance");
        Line(md);
        Line(md, $"| Scenario | Fastest library | Mean | vs hand-written | Allocated |");
        Line(md, "|:--|:--|--:|--:|--:|");
        foreach (var (method, title, _) in Scenarios)
        {
            var baseline = latest.Find(method, MapperRegistry.Baseline);
            var leader = Ranked(latest, method).FirstOrDefault(m => m.Mapper != MapperRegistry.Baseline);
            if (leader is null || baseline is null)
            {
                continue;
            }

            Line(md, $"| {title} | {leader.Mapper} | {FormatTime(leader.MeanNs)} | {leader.MeanNs / baseline.MeanNs:0.00}x | {FormatBytes(leader.AllocatedBytes)} |");
        }

        Line(md);
        foreach (var (method, title, chartFile) in Scenarios)
        {
            Line(md, $"![{title} on {latest.DisplayName}](results/{chartFile})");
            Line(md);
        }

        foreach (var (method, title, _) in Scenarios)
        {
            var baseline = latest.Find(method, MapperRegistry.Baseline);

            Line(md, $"### {title}");
            Line(md);
            Line(md, $"| Rank | Mapper | {string.Join(" | ", newestFirst.Select(r => r.DisplayName))} | vs hand-written | Allocated |");
            Line(md, $"|--:|:--|{string.Concat(newestFirst.Select(_ => "--:|"))}--:|--:|");

            var rank = 1;
            foreach (var row in Ranked(latest, method))
            {
                var times = newestFirst.Select(r => r.Find(method, row.Mapper) is { } m ? FormatTime(m.MeanNs) : "-");
                var ratio = baseline is null ? "-" : $"{row.MeanNs / baseline.MeanNs:0.00}x";
                Line(md, $"| {rank++} | {row.Mapper} | {string.Join(" | ", times)} | {ratio} | {FormatBytes(row.AllocatedBytes)} |");
            }

            Line(md);
        }

        Line(md, $"Times are means. Columns start with the latest framework. Rank, \"vs hand-written\" and \"Allocated\" follow mean time on {latest.DisplayName}, fastest first. Equal means keep a stable name order.");
        Line(md);
        Line(md, "### Versions measured");
        Line(md);
        Line(md, "| Mapper | Version | Approach |");
        Line(md, "|:--|:--|:--|");
        foreach (var name in MapperRegistry.Names.OrderBy(n => n == MapperRegistry.Baseline ? 0 : 1).ThenBy(n => n, StringComparer.Ordinal))
        {
            var contender = MapperRegistry.Create(name);
            var version = contender.Package is { } id
                ? $"[{latest.Packages.GetValueOrDefault(id, "?")}](https://www.nuget.org/packages/{id})"
                : "—";
            Line(md, $"| {name} | {version} | {contender.Approach} |");
        }

        Line(md);
        Line(md, "### Detailed results");
        Line(md);
        foreach (var result in newestFirst)
        {
            Line(md, $"<details><summary>{result.DisplayName}: error, standard deviation and environment</summary>");
            Line(md);
            Line(md, $"{result.Runtime}, measured {result.Date}. {result.Environment}.");
            Line(md);
            Line(md, "| Scenario | Rank | Mapper | Mean | Error (99.9% CI) | StdDev | Allocated |");
            Line(md, "|:--|--:|:--|--:|--:|--:|--:|");
            foreach (var (method, title, _) in Scenarios)
            {
                var rank = 1;
                foreach (var m in Ranked(result, method))
                {
                    Line(md, $"| {title} | {rank++} | {m.Mapper} | {FormatTime(m.MeanNs)} | {FormatTime(m.ErrorNs)} | {FormatTime(m.StdDevNs)} | {FormatBytes(m.AllocatedBytes)} |");
                }
            }

            Line(md);
            Line(md, "</details>");
            Line(md);
        }

        return md.ToString();
    }

    private static string Snapshot(FrameworkResults latest)
    {
        var parts = new List<string>();
        foreach (var (method, title, _) in Scenarios)
        {
            var leader = Ranked(latest, method).FirstOrDefault(m => m.Mapper != MapperRegistry.Baseline);
            var baseline = latest.Find(method, MapperRegistry.Baseline);
            if (leader is null || baseline is null)
            {
                continue;
            }

            parts.Add($"{leader.Mapper} leads {title.ToLowerInvariant()} at {FormatTime(leader.MeanNs)} ({leader.MeanNs / baseline.MeanNs:0.00}x hand-written)");
        }

        return parts.Count == 0
            ? ""
            : $"On {latest.DisplayName}, {string.Join(", and ", parts)}. Hand-written C# is the baseline for every ratio.";
    }

    private static IEnumerable<Measurement> Ranked(FrameworkResults results, string scenario) =>
        results.Measurements
            .Where(m => m.Scenario == scenario)
            .OrderBy(m => m.MeanNs)
            .ThenBy(m => m.Mapper, StringComparer.Ordinal);

    private static string ChartValue(Measurement measurement, Measurement? baseline)
    {
        var time = FormatTime(measurement.MeanNs);
        return baseline is null ? time : $"{time}  ·  {measurement.MeanNs / baseline.MeanNs:0.00}x";
    }

    private static string FormatTime(double ns) => ns switch
    {
        >= 1_000_000 => $"{ns / 1_000_000:0.00} ms",
        >= 1_000 => $"{ns / 1_000:0.00} µs",
        _ => $"{ns:0.0} ns",
    };

    private static string FormatBytes(long bytes) => bytes >= 1024 ? $"{bytes / 1024.0:0.00} KB" : $"{bytes} B";

    private static void Line(StringBuilder md, string text = "") => md.Append(text).Append('\n');
}
