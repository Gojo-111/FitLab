using FitLab.Core.Audiology;

namespace FitLab.Core.Dsp;

/// <summary>
/// Approximates what a patient hears by attenuating each band by the hearing threshold there.
/// It models lost audibility only, not loudness recruitment or reduced clarity.
/// </summary>
public sealed class HearingLossSimulator(EarAudiogram audiogram, int sampleRate) : IEarProcessor
{
    private readonly FilterBank _filterBank = new(sampleRate);
    private readonly double[] _gains =
        [.. audiogram.Thresholds.Select(threshold => SoundLevel.DbToRatio(-Math.Max(0, threshold)))];

    public void Process(ReadOnlySpan<float> input, Span<float> output)
    {
        Span<double> bands = stackalloc double[FilterBank.BandCount];
        for (var i = 0; i < input.Length; i++)
        {
            _filterBank.Split(input[i], bands);

            var sum = 0.0;
            for (var band = 0; band < bands.Length; band++)
            {
                sum += bands[band] * _gains[band];
            }

            output[i] = (float)sum;
        }
    }
}
