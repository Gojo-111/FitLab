using FitLab.Core.HearingAid;

namespace FitLab.Core.Dsp;

/// <summary>The virtual hearing aid: band split, compress each band, add the bands, limit the output.</summary>
public sealed class HearingAidProcessor(EarSettings settings, int sampleRate) : IEarProcessor
{
    private readonly FilterBank _filterBank = new(sampleRate);
    private readonly Compressor[] _compressors =
        [.. settings.Bands.Select(band => new Compressor(band, sampleRate))];
    private readonly OutputLimiter _limiter = new(settings.MaxOutputDbSpl, sampleRate);

    public void Process(ReadOnlySpan<float> input, Span<float> output)
    {
        Span<double> bands = stackalloc double[FilterBank.BandCount];
        for (var i = 0; i < input.Length; i++)
        {
            _filterBank.Split(input[i], bands);

            var sum = 0.0;
            for (var band = 0; band < bands.Length; band++)
            {
                sum += _compressors[band].Process(bands[band]);
            }

            output[i] = (float)_limiter.Process(sum);
        }
    }
}
