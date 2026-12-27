using System.Globalization;
using System.Text;
using FitLab.Core.Audiology;

namespace FitLab.Core.Reports;

/// <summary>Draws an audiogram as SVG: O for the right ear in red, X for the left ear in blue.</summary>
internal static class AudiogramSvg
{
    private const int Width = 560;
    private const int Height = 270;
    private const int MarginLeft = 45;
    private const int MarginTop = 20;
    private const int PlotWidth = Width - MarginLeft - 15;
    private const int PlotHeight = Height - MarginTop - 35;

    private const string RightColour = "#c62828";
    private const string LeftColour = "#1565c0";

    public static string Draw(Audiogram audiogram)
    {
        var svg = new StringBuilder();
        svg.AppendLine($"<svg viewBox=\"0 0 {Width} {Height}\" width=\"{Width}\" role=\"img\" aria-label=\"Audiogram\"");
        svg.AppendLine("     font-family=\"Segoe UI, sans-serif\" font-size=\"10\">");
        AppendGrid(svg);
        AppendEar(svg, audiogram.Right, RightColour, RightMarker);
        AppendEar(svg, audiogram.Left, LeftColour, LeftMarker);
        svg.AppendLine("</svg>");
        return svg.ToString();
    }

    private static void AppendGrid(StringBuilder svg)
    {
        for (var level = 0; level <= EarAudiogram.MaxThresholdDbHl; level += 20)
        {
            var y = Y(level);
            svg.AppendLine(Line(MarginLeft, y, MarginLeft + PlotWidth, y, "#d9e2ec"));
            svg.AppendLine($"<text x=\"{MarginLeft - 6}\" y=\"{Format(y + 3)}\" text-anchor=\"end\">{level}</text>");
        }

        foreach (var hz in AudiometricFrequencies.Hz)
        {
            var x = X(hz);
            svg.AppendLine(Line(x, MarginTop, x, MarginTop + PlotHeight, "#d9e2ec"));
            svg.AppendLine(
                $"<text x=\"{Format(x)}\" y=\"{MarginTop + PlotHeight + 14}\" text-anchor=\"middle\">{hz}</text>");
        }

        svg.AppendLine($"<text x=\"{Width / 2}\" y=\"{Height - 4}\" text-anchor=\"middle\">Frequency (Hz)</text>");
        svg.AppendLine($"<text x=\"{MarginLeft}\" y=\"11\">Threshold (dB HL)</text>");
        svg.AppendLine($"<text x=\"{Width - 15}\" y=\"11\" text-anchor=\"end\">" +
            $"<tspan fill=\"{RightColour}\">O right</tspan>  <tspan fill=\"{LeftColour}\">X left</tspan></text>");
    }

    private static void AppendEar(
        StringBuilder svg, EarAudiogram audiogram, string colour, Func<double, double, string> marker)
    {
        var points = AudiometricFrequencies.Hz
            .Zip(audiogram.Thresholds, (hz, threshold) => (X: X(hz), Y: Y(threshold)))
            .ToArray();
        var path = string.Join(' ', points.Select(point => $"{Format(point.X)},{Format(point.Y)}"));

        svg.AppendLine($"<g stroke=\"{colour}\" stroke-width=\"1.5\" fill=\"none\"><polyline points=\"{path}\"/>");
        svg.AppendJoin("", points.Select(point => marker(point.X, point.Y))).AppendLine("</g>");
    }

    private static string RightMarker(double x, double y) =>
        $"<circle cx=\"{Format(x)}\" cy=\"{Format(y)}\" r=\"5\" fill=\"white\"/>";

    private static string LeftMarker(double x, double y) =>
        $"<path d=\"M{Format(x - 4)} {Format(y - 4)}l8 8m0 -8l-8 8\"/>";

    private static string Line(double x1, double y1, double x2, double y2, string colour) =>
        $"<line x1=\"{Format(x1)}\" y1=\"{Format(y1)}\" x2=\"{Format(x2)}\" y2=\"{Format(y2)}\" stroke=\"{colour}\"/>";

    private static double X(int hz)
    {
        const double lowestHz = 200;
        const double octavesShown = 5.6;
        return MarginLeft + Math.Log2(hz / lowestHz) / octavesShown * PlotWidth;
    }

    private static double Y(double level) =>
        MarginTop + (level - EarAudiogram.MinThresholdDbHl)
            / (EarAudiogram.MaxThresholdDbHl - EarAudiogram.MinThresholdDbHl) * PlotHeight;

    private static string Format(double value) => value.ToString("0.#", CultureInfo.InvariantCulture);
}
