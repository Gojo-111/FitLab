using FitLab.Core.Audiology;

namespace FitLab.App.ViewModels;

/// <summary>A ready-made hearing loss for trying the app. The values are invented, not from real patients.</summary>
public sealed record ExampleAudiogram(string Name, Audiogram Audiogram)
{
    public static IReadOnlyList<ExampleAudiogram> All { get; } =
    [
        new("Age-related, sloping", new Audiogram(
            Right: new EarAudiogram([15, 20, 30, 45, 55, 60, 70, 75]),
            Left: new EarAudiogram([20, 25, 30, 50, 60, 65, 70, 80]))),
        new("Mild high-frequency loss", new Audiogram(
            Right: new EarAudiogram([10, 15, 20, 30, 35, 40, 45, 50]),
            Left: new EarAudiogram([10, 15, 25, 30, 40, 45, 50, 50]))),
        new("Noise-induced, 4 kHz notch", new Audiogram(
            Right: new EarAudiogram([5, 5, 10, 20, 45, 60, 45, 30]),
            Left: new EarAudiogram([5, 10, 10, 25, 50, 65, 50, 35]))),
        new("Flat, moderate", new Audiogram(
            Right: new EarAudiogram([45, 45, 50, 50, 50, 55, 55, 55]),
            Left: new EarAudiogram([45, 50, 50, 50, 55, 55, 55, 60]))),
        new("Normal hearing", Audiogram.NormalHearing),
    ];
}
