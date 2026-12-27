namespace FitLab.Core.Audiology;

public sealed record Audiogram(EarAudiogram Right, EarAudiogram Left)
{
    public static Audiogram NormalHearing { get; } = new(EarAudiogram.Flat(0), EarAudiogram.Flat(0));

    public EarAudiogram this[Ear ear] => ear == Ear.Right ? Right : Left;

    public Audiogram With(Ear ear, EarAudiogram audiogram) =>
        ear == Ear.Right ? this with { Right = audiogram } : this with { Left = audiogram };
}
