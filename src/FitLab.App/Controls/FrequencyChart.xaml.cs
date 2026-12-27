using System.Windows;
using System.Windows.Controls;
using FitLab.App.ViewModels;
using FitLab.Core.Audiology;
using ScottPlot;
using ScottPlot.TickGenerators;

namespace FitLab.App.Controls;

/// <summary>
/// Draws <see cref="ChartSeries"/> over a logarithmic frequency axis. Set <see cref="Top"/> below
/// <see cref="Bottom"/> to make values grow downwards, as on an audiogram.
/// </summary>
public partial class FrequencyChart : UserControl
{
    public static readonly DependencyProperty SeriesProperty = Register<IReadOnlyList<ChartSeries>>(nameof(Series), []);
    public static readonly DependencyProperty TopProperty = Register(nameof(Top), 60.0);
    public static readonly DependencyProperty BottomProperty = Register(nameof(Bottom), 0.0);
    public static readonly DependencyProperty ValueLabelProperty = Register(nameof(ValueLabel), "");

    private const double LowestHz = 180;
    private const double HighestHz = 10_500;

    public FrequencyChart()
    {
        InitializeComponent();
        Chart.UserInputProcessor.Disable();
        Chart.Plot.ShowLegend(Edge.Top);
        Draw();
    }

    public IReadOnlyList<ChartSeries> Series
    {
        get => (IReadOnlyList<ChartSeries>)GetValue(SeriesProperty);
        set => SetValue(SeriesProperty, value);
    }

    public double Top
    {
        get => (double)GetValue(TopProperty);
        set => SetValue(TopProperty, value);
    }

    public double Bottom
    {
        get => (double)GetValue(BottomProperty);
        set => SetValue(BottomProperty, value);
    }

    public string ValueLabel
    {
        get => (string)GetValue(ValueLabelProperty);
        set => SetValue(ValueLabelProperty, value);
    }

    private static DependencyProperty Register<T>(string name, T defaultValue) =>
        DependencyProperty.Register(
            name,
            typeof(T),
            typeof(FrequencyChart),
            new PropertyMetadata(defaultValue, (chart, _) => ((FrequencyChart)chart).Draw()));

    private void Draw()
    {
        var plot = Chart.Plot;
        plot.Clear();
        foreach (var series in Series)
        {
            var scatter = plot.Add.Scatter(
                series.FrequenciesHz.Select(Math.Log10).ToArray(), series.Values.ToArray());
            scatter.LegendText = series.Label;
            ApplyStyle(scatter, series.Kind);
        }

        plot.Axes.Bottom.TickGenerator = new NumericManual(
            AudiometricFrequencies.Hz.Select(hz => Math.Log10(hz)).ToArray(),
            AudiometricFrequencies.Hz.Select(hz => hz < 1000 ? $"{hz}" : $"{hz / 1000}k").ToArray());
        plot.XLabel("Frequency (Hz)");
        plot.YLabel(ValueLabel);
        plot.Axes.SetLimitsX(Math.Log10(LowestHz), Math.Log10(HighestHz));
        plot.Axes.SetLimitsY(Bottom, Top);
        Chart.Refresh();
    }

    private static void ApplyStyle(ScottPlot.Plottables.Scatter scatter, SeriesKind kind)
    {
        var (colour, width, pattern, marker) = kind switch
        {
            SeriesKind.RightEar => ("#C62828", 2, LinePattern.Solid, MarkerShape.OpenCircle),
            SeriesKind.LeftEar => ("#1565C0", 2, LinePattern.Solid, MarkerShape.Eks),
            SeriesKind.Target => ("#1F2933", 2, LinePattern.Dashed, MarkerShape.FilledDiamond),
            SeriesKind.SoftInput => ("#2E7D32", 2, LinePattern.Solid, MarkerShape.None),
            SeriesKind.NormalInput => ("#EF6C00", 2, LinePattern.Solid, MarkerShape.None),
            SeriesKind.LoudInput => ("#6A1B9A", 2, LinePattern.Solid, MarkerShape.None),
            SeriesKind.ReferenceSpectrum => ("#9AA5B1", 2, LinePattern.Solid, MarkerShape.None),
            SeriesKind.CurrentSpectrum => ("#00796B", 3, LinePattern.Solid, MarkerShape.None),
            _ => throw new ArgumentOutOfRangeException(nameof(kind)),
        };
        scatter.Color = ScottPlot.Color.FromHex(colour);
        scatter.LineWidth = width;
        scatter.LinePattern = pattern;
        scatter.MarkerShape = marker;
        scatter.MarkerSize = 11;
        scatter.MarkerLineWidth = 2;
    }
}
