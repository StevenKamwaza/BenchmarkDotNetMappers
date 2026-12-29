using System.Net;
using System.Text;

namespace TwinifyBenchmarks.Reporting;

/// <summary>A small horizontal bar chart. Draws its own background so it reads in light and dark themes.</summary>
public static class BarChart
{
    private const int Width = 800;
    private const int RankWidth = 36;
    private const int LabelWidth = 128;
    private const int ValueWidth = 168;
    private const int Top = 78;
    private const int RowHeight = 38;
    private const int Left = 20;

    public static string Render(
        string title,
        string subtitle,
        IReadOnlyList<(string Label, double Value, string Text, bool Baseline)> bars)
    {
        var height = Top + bars.Count * RowHeight + 18;
        var max = bars.Max(b => b.Value);
        var plotLeft = Left + RankWidth + LabelWidth;
        var plotWidth = Width - plotLeft - ValueWidth;
        var svg = new StringBuilder();

        svg.Append($"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{Width}\" height=\"{height}\" viewBox=\"0 0 {Width} {height}\" font-family=\"Segoe UI, Helvetica, Arial, sans-serif\">\n");
        svg.Append($"  <rect width=\"{Width}\" height=\"{height}\" rx=\"10\" fill=\"#ffffff\"/>\n");
        svg.Append($"  <rect x=\"0.5\" y=\"0.5\" width=\"{Width - 1}\" height=\"{height - 1}\" rx=\"10\" fill=\"none\" stroke=\"#d0d7de\"/>\n");
        svg.Append($"  <text x=\"{Left}\" y=\"32\" font-size=\"18\" font-weight=\"650\" fill=\"#1f2328\">{WebUtility.HtmlEncode(title)}</text>\n");
        svg.Append($"  <text x=\"{Left}\" y=\"54\" font-size=\"12\" fill=\"#656d76\">{WebUtility.HtmlEncode(subtitle)}</text>\n");

        for (var i = 0; i < bars.Count; i++)
        {
            var (label, value, text, baseline) = bars[i];
            var y = Top + i * RowHeight;
            var barWidth = Math.Max(3, value / max * plotWidth);
            var fill = baseline ? "#57606a" : "#0969da";

            svg.Append($"  <text x=\"{Left + RankWidth - 8}\" y=\"{y + 18}\" text-anchor=\"end\" font-size=\"12\" fill=\"#656d76\">{i + 1}</text>\n");
            svg.Append($"  <text x=\"{Left + RankWidth + LabelWidth - 12}\" y=\"{y + 18}\" text-anchor=\"end\" font-size=\"13\" fill=\"#1f2328\">{WebUtility.HtmlEncode(label)}</text>\n");
            svg.Append($"  <rect x=\"{plotLeft}\" y=\"{y}\" width=\"{barWidth:0.#}\" height=\"24\" rx=\"4\" fill=\"{fill}\"/>\n");
            svg.Append($"  <text x=\"{plotLeft + barWidth + 10:0.#}\" y=\"{y + 17}\" font-size=\"12\" fill=\"#59636e\">{WebUtility.HtmlEncode(text)}</text>\n");
        }

        return svg.Append("</svg>\n").ToString();
    }
}
