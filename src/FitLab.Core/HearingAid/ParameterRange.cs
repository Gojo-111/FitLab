namespace FitLab.Core.HearingAid;

/// <summary>The values a hearing aid parameter may take. Shared by validation, the UI sliders and the tests.</summary>
public readonly record struct ParameterRange(double Min, double Max, double Step)
{
    public double Clamp(double value) => Math.Clamp(value, Min, Max);

    /// <summary>Clamps to the range and rounds to the nearest step the device can store.</summary>
    public double Snap(double value) => Math.Round(Clamp(Min + Math.Round((value - Min) / Step) * Step), 6);

    public double Require(double value, string parameterName) =>
        value >= Min && value <= Max
            ? value
            : throw new ArgumentOutOfRangeException(parameterName, value, $"Must be between {Min} and {Max}.");
}
