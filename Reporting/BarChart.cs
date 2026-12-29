using System.Net;
using System.Text;

namespace TwinifyBenchmarks.Reporting;

/// <summary>A small horizontal bar chart. Draws its own background so it reads in light and dark themes.</summary>
public static class BarChart
{
    private const int Width = 760;
    private const int LabelWidth = 130;
    private const int ValueWidth = 90;
    private const int Top = 60;
    private const int RowHeight = 36;

    public static string Render(string title, IReadOnlyList<(string Label, double Value, string Text)> bars)
    {
        var height = Top + bars.Count * RowHeight + 14;
        var max = bars.Max(b => b.Value);
        var svg = new StringBuilder();

        svg.Append($"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{Width}\" height=\"{height}\" viewBox=\"0 0 {Width} {height}\" font-family=\"Segoe UI, Helvetica, Arial, sans-serif\" font-size=\"14\">\n");
        svg.Append($"  <rect width=\"{Width}\" height=\"{height}\" rx=\"8\" fill=\"#ffffff\"/>\n");
        svg.Append($"  <text x=\"20\" y=\"34\" font-size=\"17\" font-weight=\"600\" fill=\"#1f2328\">{WebUtility.HtmlEncode(title)}</text>\n");

        for (var i = 0; i < bars.Count; i++)
        {
            var (label, value, text) = bars[i];
            var y = Top + i * RowHeight;
            var barWidth = Math.Max(2, value / max * (Width - LabelWidth - ValueWidth));

            svg.Append($"  <text x=\"{LabelWidth - 10}\" y=\"{y + 17}\" text-anchor=\"end\" fill=\"#1f2328\">{WebUtility.HtmlEncode(label)}</text>\n");
            svg.Append($"  <rect x=\"{LabelWidth}\" y=\"{y}\" width=\"{barWidth:0.#}\" height=\"24\" rx=\"3\" fill=\"#0969da\"/>\n");
            svg.Append($"  <text x=\"{LabelWidth + barWidth + 8:0.#}\" y=\"{y + 17}\" fill=\"#59636e\">{WebUtility.HtmlEncode(text)}</text>\n");
        }

        return svg.Append("</svg>\n").ToString();
    }
}
