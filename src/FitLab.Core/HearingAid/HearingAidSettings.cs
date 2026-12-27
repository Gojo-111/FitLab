using FitLab.Core.Audiology;

namespace FitLab.Core.HearingAid;

/// <summary>The complete program for a pair of hearing aids.</summary>
public sealed record HearingAidSettings(EarSettings Right, EarSettings Left)
{
    public static HearingAidSettings Default { get; } = new(EarSettings.Default, EarSettings.Default);

    public EarSettings this[Ear ear] => ear == Ear.Right ? Right : Left;

    public HearingAidSettings With(Ear ear, EarSettings settings) =>
        ear == Ear.Right ? this with { Right = settings } : this with { Left = settings };
}
