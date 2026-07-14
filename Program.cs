using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Exporters;
using BenchmarkDotNet.Exporters.Csv;
using BenchmarkDotNet.Loggers;
using BenchmarkDotNet.Running;
using TwinifyBenchmarks;

// Everything lands in a fixed, predictable folder next to the project (not buried under
// bin/Release/net10.0/...), so results are easy to find after the terminal/IDE closes:
//   BenchmarkResults/
//     benchmark-log-<timestamp>.txt   <- full raw console output, written live as it runs
//     results/                        <- BenchmarkDotNet's own CSV/HTML/Markdown/JSON exports
var artifactsPath = Path.Combine(Directory.GetCurrentDirectory(), "BenchmarkResults");
Directory.CreateDirectory(artifactsPath);

var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
var logFilePath = Path.Combine(artifactsPath, $"benchmark-log-{timestamp}.txt");

// AutoFlush + FileShare.Read means you can tail -f the log file (or open it in a text editor) while
// the benchmark is still running, and the data already written survives even if the process is killed.
using var logWriter = new StreamWriter(File.Open(logFilePath, FileMode.Create, FileAccess.Write, FileShare.Read))
{
    AutoFlush = true,
};

var config = ManualConfig.Create(DefaultConfig.Instance)
    .WithArtifactsPath(artifactsPath)
    .AddLogger(ConsoleLogger.Default)       // still prints to the console as usual
    .AddLogger(new StreamLogger(logWriter)) // ...and simultaneously mirrors everything to the log file
    .AddExporter(CsvExporter.Default)
    .AddExporter(HtmlExporter.Default)
    .AddExporter(MarkdownExporter.GitHub);

Console.WriteLine($"Full run log will be written to: {logFilePath}");
Console.WriteLine($"CSV/HTML/Markdown results will be written under: {Path.Combine(artifactsPath, "results")}");
Console.WriteLine();

BenchmarkRunner.Run<MapperBenchmarks>(config);
