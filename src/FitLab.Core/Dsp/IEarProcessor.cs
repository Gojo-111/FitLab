namespace FitLab.Core.Dsp;

/// <summary>Processes one ear's audio. Keeps filter state between calls, so blocks must arrive in order.</summary>
public interface IEarProcessor
{
    void Process(ReadOnlySpan<float> input, Span<float> output);
}
