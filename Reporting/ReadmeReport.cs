using System.Text;
using TwinifyBenchmarks.Mappers;

namespace TwinifyBenchmarks.Reporting;

/// <summary>Rewrites the generated section of README.md, and the chart, from results/*.json.</summary>
public static class ReadmeReport
{
    private const string StartMarker = "<!-- BENCHMARKS:START -->";
    private const string EndMarker = "<!-- BENCHMARKS:END -->";
    private const string ChartFile = "single-user.svg";

    private static readonly (string Method, string Title)[] Scenarios =
    [
        (nameof(MapperBenchmarks.SingleUser), "Mapping one user"),
        (nameof(MapperBenchmarks.ThousandUsers), "Mapping 1,000 users"),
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
        File.WriteAllText(
            Path.Combine(resultsDirectory, ChartFile),
            BarChart.Render(
                $"Mapping one user on {latest.DisplayName} (lower is better)",
                Ranked(latest, Scenarios[0].Method).Select(m => (m.Mapper, m.MeanNs, FormatTime(m.MeanNs))).ToList()));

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
        var md = new StringBuilder();

        Line(md, $"_Last measured {latest.Date}. {latest.Environment}._");
        Line(md);
        Line(md, $"![Bar chart: time to map one user with each mapper on {latest.DisplayName}](results/{ChartFile})");
        Line(md);

        foreach (var (method, title) in Scenarios)
        {
            var baseline = latest.Find(method, MapperRegistry.Baseline);

            Line(md, $"### {title}");
            Line(md);
            Line(md, $"| Mapper | {string.Join(" | ", results.Select(r => r.DisplayName))} | vs hand-written | Allocated |");
            Line(md, $"|:--|{string.Concat(results.Select(_ => "--:|"))}--:|--:|");

            foreach (var row in Ranked(latest, method))
            {
                var times = results.Select(r => r.Find(method, row.Mapper) is { } m ? FormatTime(m.MeanNs) : "-");
                var ratio = baseline is null ? "-" : $"{row.MeanNs / baseline.MeanNs:0.00}x";
                Line(md, $"| {row.Mapper} | {string.Join(" | ", times)} | {ratio} | {FormatBytes(row.AllocatedBytes)} |");
            }

            Line(md);
        }

        Line(md, $"Times are means. Ordering, \"vs hand-written\" and \"Allocated\" are for {latest.DisplayName}.");
        Line(md);
        Line(md, "### Versions measured");
        Line(md);
        Line(md, "| Mapper | Version | Approach |");
        Line(md, "|:--|:--|:--|");
        foreach (var name in MapperRegistry.Names)
        {
            var contender = MapperRegistry.Create(name);
            var version = contender.Package is { } id
                ? $"[{latest.Packages.GetValueOrDefault(id, "?")}](https://www.nuget.org/packages/{id})"
                : "-";
            Line(md, $"| {name} | {version} | {contender.Approach} |");
        }

        Line(md);
        foreach (var result in Enumerable.Reverse(results))
        {
            Line(md, $"<details><summary>{result.DisplayName}: error, standard deviation and environment</summary>");
            Line(md);
            Line(md, $"{result.Runtime}, measured {result.Date}. {result.Environment}.");
            Line(md);
            Line(md, "| Scenario | Mapper | Mean | Error (99.9% CI) | StdDev | Allocated |");
            Line(md, "|:--|:--|--:|--:|--:|--:|");
            foreach (var (method, title) in Scenarios)
            {
                foreach (var m in Ranked(result, method))
                {
                    Line(md, $"| {title} | {m.Mapper} | {FormatTime(m.MeanNs)} | {FormatTime(m.ErrorNs)} | {FormatTime(m.StdDevNs)} | {FormatBytes(m.AllocatedBytes)} |");
                }
            }

            Line(md);
            Line(md, "</details>");
            Line(md);
        }

        return md.ToString();
    }

    private static IEnumerable<Measurement> Ranked(FrameworkResults results, string scenario) =>
        results.Measurements.Where(m => m.Scenario == scenario).OrderBy(m => m.MeanNs);

    private static string FormatTime(double ns) => ns switch
    {
        >= 1_000_000 => $"{ns / 1_000_000:0.00} ms",
        >= 1_000 => $"{ns / 1_000:0.00} µs",
        _ => $"{ns:0.0} ns",
    };

    private static string FormatBytes(long bytes) => bytes >= 1024 ? $"{bytes / 1024.0:0.00} KB" : $"{bytes} B";

    private static void Line(StringBuilder md, string text = "") => md.Append(text).Append('\n');
}
