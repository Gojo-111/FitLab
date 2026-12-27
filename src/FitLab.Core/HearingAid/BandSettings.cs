namespace FitLab.Core.HearingAid;

/// <summary>Amplification and compression settings for one frequency band.</summary>
public sealed record BandSettings
{
    public static ParameterRange GainRange { get; } = new(0, 60, 0.5);
    public static ParameterRange ThresholdRange { get; } = new(30, 90, 1);
    public static ParameterRange RatioRange { get; } = new(1, 4, 0.1);
    public static ParameterRange AttackRange { get; } = new(1, 50, 1);
    public static ParameterRange ReleaseRange { get; } = new(20, 1000, 10);

    /// <summary>Gain applied to sounds below the compression threshold.</summary>
    public double GainDb
    {
        get;
        init => field = GainRange.Require(value, nameof(GainDb));
    }

    public double CompressionThresholdDbSpl
    {
        get;
        init => field = ThresholdRange.Require(value, nameof(CompressionThresholdDbSpl));
    } = 60;

    /// <summary>Input dB per output dB above the threshold. 1 means linear.</summary>
    public double CompressionRatio
    {
        get;
        init => field = RatioRange.Require(value, nameof(CompressionRatio));
    } = 1.5;

    public double AttackMs
    {
        get;
        init => field = AttackRange.Require(value, nameof(AttackMs));
    } = 5;

    public double ReleaseMs
    {
        get;
        init => field = ReleaseRange.Require(value, nameof(ReleaseMs));
    } = 100;
}
