namespace FitLab.App.ViewModels;

/// <summary>What a curve means. The chart control decides how each meaning looks.</summary>
public enum SeriesKind
{
    RightEar,
    LeftEar,
    Target,
    SoftInput,
    NormalInput,
    LoudInput,
    ReferenceSpectrum,
    CurrentSpectrum,
}

/// <summary>One labelled curve over frequency.</summary>
public sealed record ChartSeries(
    string Label, SeriesKind Kind, IReadOnlyList<double> FrequenciesHz, IReadOnlyList<double> Values);
