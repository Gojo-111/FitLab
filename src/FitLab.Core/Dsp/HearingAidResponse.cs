using System.Numerics;
using FitLab.Core.HearingAid;

namespace FitLab.Core.Dsp;

/// <summary>Predicts the hearing aid's gain curve for steady tones, without processing any audio.</summary>
public sealed class HearingAidResponse(int sampleRate)
{
    private readonly FilterBank _filterBank = new(sampleRate);

    /// <summary>Gain in dB for a tone at the given frequency and input level.</summary>
    public double GainDbAt(EarSettings settings, double frequencyHz, double inputDbSpl)
    {
        var sum = Complex.Zero;
        for (var band = 0; band < FilterBank.BandCount; band++)
        {
            var response = _filterBank.BandResponseAt(band, frequencyHz);
            var bandLevel = inputDbSpl + 20 * Math.Log10(Math.Max(response.Magnitude, 1e-9));
            sum += response * SoundLevel.DbToRatio(CompressionCurve.GainDb(settings.Bands[band], bandLevel));
        }

        var gain = 20 * Math.Log10(sum.Magnitude);
        return Math.Min(gain, settings.MaxOutputDbSpl - inputDbSpl);
    }

    /// <summary>The gain curve over <see cref="FrequencyGrid"/>.</summary>
    public IReadOnlyList<double> GainCurve(EarSettings settings, double inputDbSpl) =>
        [.. FrequencyGrid.Hz.Select(frequency => GainDbAt(settings, frequency, inputDbSpl))];
}
