using System.Xml.Linq;
using FitLab.Core.Audiology;
using FitLab.Core.HearingAid;
using FitLab.Core.Prescription;
using FitLab.Core.Reports;

namespace FitLab.Core.Tests.Reports;

public class HtmlReportWriterTests
{
    private static readonly FittingReport Report = new(
        new Patient("Test <Patient>", new DateOnly(1950, 1, 2), ""),
        new Audiogram(EarAudiogram.Flat(40), EarAudiogram.Flat(60)),
        new HalfGainFormula(),
        HearingAidSettings.Default.With(
            Ear.Right, EarSettings.Default.WithBand(0, new BandSettings { GainDb = 23.5 })),
        new DateOnly(2030, 5, 6));

    private readonly string _html = HtmlReportWriter.Write(Report);

    [Fact]
    public void Shows_patient_formula_date_and_disclaimer()
    {
        Assert.Contains("1950-01-02", _html);
        Assert.Contains("2030-05-06", _html);
        Assert.Contains("Half-gain rule", _html);
        Assert.Contains(Disclaimer.Text, _html);
    }

    [Fact]
    public void Shows_how_far_programmed_gain_is_from_target()
    {
        Assert.Contains("<td>Target gain (dB)</td><td>20.0</td>", _html);
        Assert.Contains("<td>Programmed gain (dB)</td><td>23.5</td>", _html);
        Assert.Contains("<td>Difference (dB)</td><td>+3.5</td><td>-20.0</td>", _html);
    }

    [Fact]
    public void Escapes_text_typed_by_the_user()
    {
        Assert.Contains("Test &lt;Patient&gt;", _html);
        Assert.DoesNotContain("<Patient>", _html);
    }

    [Fact]
    public void Audiogram_drawing_is_well_formed()
    {
        var svg = XElement.Parse(_html[_html.IndexOf("<svg", StringComparison.Ordinal)..(_html.IndexOf("</svg>", StringComparison.Ordinal) + 6)]);

        Assert.Equal(AudiometricFrequencies.Count, svg.Descendants("circle").Count());
    }
}
