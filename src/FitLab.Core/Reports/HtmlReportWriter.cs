using System.Globalization;
using System.Net;
using System.Text;
using FitLab.Core.Audiology;

namespace FitLab.Core.Reports;

/// <summary>Writes a report as one self-contained HTML page that prints on a single A4 or Letter sheet.</summary>
public static class HtmlReportWriter
{
    private const string Style = """
        @page { margin: 12mm; }
        body { font: 12px "Segoe UI", sans-serif; color: #1f2933; max-width: 720px; margin: 24px auto; }
        h1 { font-size: 20px; margin: 0 0 4px; }
        h2 { font-size: 14px; margin: 16px 0 6px; }
        table { border-collapse: collapse; width: 100%; }
        th, td { border: 1px solid #cbd2d9; padding: 3px 6px; text-align: right; }
        th:first-child, td:first-child { text-align: left; }
        th { background: #f0f4f8; }
        .details td { border: 0; text-align: left; padding: 2px 12px 2px 0; }
        .notes { white-space: pre-wrap; }
        .disclaimer { margin-top: 16px; color: #52606d; font-size: 11px; }
        @media print { body { margin: 0 auto; } }
        """;

    public static string Write(FittingReport report)
    {
        var html = new StringBuilder();
        html.AppendLine("<!DOCTYPE html>");
        html.AppendLine("<html lang=\"en\"><head><meta charset=\"utf-8\"><title>FitLab fitting report</title>");
        html.AppendLine($"<style>{Style}</style></head><body>");
        html.AppendLine("<h1>Hearing aid fitting report</h1>");
        AppendPatient(html, report);
        html.AppendLine("<h2>Audiogram</h2>");
        html.AppendLine(AudiogramSvg.Draw(report.Audiogram));
        AppendEar(html, report, Ear.Right);
        AppendEar(html, report, Ear.Left);
        html.AppendLine($"<p class=\"disclaimer\">{Encode(Disclaimer.Text)}</p>");
        html.AppendLine("</body></html>");
        return html.ToString();
    }

    private static void AppendPatient(StringBuilder html, FittingReport report)
    {
        var patient = report.Patient;
        var name = string.IsNullOrWhiteSpace(patient.Name) ? "Not entered" : patient.Name;
        html.AppendLine("<table class=\"details\">");
        html.AppendLine($"<tr><td><b>Patient</b> {Encode(name)}</td>");
        html.AppendLine($"<td><b>Date of birth</b> {FormatDate(patient.DateOfBirth)}</td></tr>");
        html.AppendLine($"<tr><td><b>Report date</b> {FormatDate(report.Date)}</td>");
        html.AppendLine($"<td><b>Prescription</b> {Encode(report.Formula.DisplayName)}</td></tr></table>");
        if (!string.IsNullOrWhiteSpace(patient.Notes))
        {
            html.AppendLine($"<p class=\"notes\"><b>Notes</b> {Encode(patient.Notes)}</p>");
        }
    }

    private static void AppendEar(StringBuilder html, FittingReport report, Ear ear)
    {
        var audiogram = report.Audiogram[ear];
        var settings = report.Settings[ear];
        var targets = report.Formula.Calculate(audiogram).GainsDb;

        html.AppendLine($"<h2>{ear} ear (maximum output {Number(settings.MaxOutputDbSpl, "0")} dB SPL)</h2>");
        html.Append("<table><tr><th>Frequency (Hz)</th>");
        html.AppendJoin("", AudiometricFrequencies.Hz.Select(hz => $"<th>{hz}</th>")).AppendLine("</tr>");
        AppendRow(html, "Threshold (dB HL)", audiogram.Thresholds.Select(value => (double)value), "0");
        AppendRow(html, "Target gain (dB)", targets, "0.0");
        AppendRow(html, "Programmed gain (dB)", settings.Bands.Select(band => band.GainDb), "0.0");
        AppendRow(
            html,
            "Difference (dB)",
            settings.Bands.Zip(targets, (band, target) => band.GainDb - target),
            "+0.0;-0.0;0.0");
        AppendRow(
            html,
            "Compression threshold (dB SPL)",
            settings.Bands.Select(band => band.CompressionThresholdDbSpl),
            "0");
        AppendRow(html, "Compression ratio", settings.Bands.Select(band => band.CompressionRatio), "0.0");
        AppendRow(html, "Attack (ms)", settings.Bands.Select(band => band.AttackMs), "0");
        AppendRow(html, "Release (ms)", settings.Bands.Select(band => band.ReleaseMs), "0");
        html.AppendLine("</table>");
    }

    private static void AppendRow(StringBuilder html, string label, IEnumerable<double> values, string format) =>
        html.Append($"<tr><td>{label}</td>")
            .AppendJoin("", values.Select(value => $"<td>{Number(value, format)}</td>"))
            .AppendLine("</tr>");

    private static string Number(double value, string format) => value.ToString(format, CultureInfo.InvariantCulture);

    private static string FormatDate(DateOnly? date) =>
        date?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? "Not entered";

    private static string Encode(string text) => WebUtility.HtmlEncode(text);
}
