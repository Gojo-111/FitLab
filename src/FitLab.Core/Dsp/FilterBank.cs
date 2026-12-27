using System.Numerics;
using FitLab.Core.Audiology;

namespace FitLab.Core.Dsp;

/// <summary>
/// Splits a signal into one band per audiometric frequency with 8th-order Linkwitz-Riley crossovers.
/// Each crossover peels off one band and passes the rest on to the next. The bands add back up to
/// the input at the same level at every frequency.
/// </summary>
public sealed class FilterBank
{
    public const int BandCount = AudiometricFrequencies.Count;

    // Pole Qs of a 4th-order Butterworth filter. Two of those in series make the Linkwitz-Riley filter.
    private static readonly double[] ButterworthQs =
        [1 / (2 * Math.Cos(Math.PI / 8)), 1 / (2 * Math.Cos(3 * Math.PI / 8))];

    private readonly int _sampleRate;
    private readonly FilterCascade[] _lowPasses;
    private readonly FilterCascade[] _highPasses;

    // A band skips the crossovers above it, so it needs their phase shift added to stay aligned with the rest.
    private readonly FilterCascade[] _phaseCorrections;

    public FilterBank(int sampleRate)
    {
        _sampleRate = sampleRate;

        var crossovers = CrossoverFrequencies;
        _lowPasses = [.. crossovers.Select(hz => LinkwitzRiley(hz, BiquadCoefficients.LowPass))];
        _highPasses = [.. crossovers.Select(hz => LinkwitzRiley(hz, BiquadCoefficients.HighPass))];
        _phaseCorrections =
        [
            .. Enumerable.Range(0, BandCount).Select(band => new FilterCascade(
                crossovers.Skip(band + 1).SelectMany(hz =>
                    ButterworthQs.Select(q => BiquadCoefficients.AllPass(sampleRate, hz, q))))),
        ];
    }

    /// <summary>Band edges, halfway between neighbouring audiometric frequencies on a log scale.</summary>
    public static IReadOnlyList<double> CrossoverFrequencies { get; } =
    [
        .. AudiometricFrequencies.Hz
            .Zip(AudiometricFrequencies.Hz.Skip(1), (lower, upper) => Math.Sqrt((double)lower * upper)),
    ];

    /// <summary>Splits one sample into <see cref="BandCount"/> band samples.</summary>
    public void Split(double sample, Span<double> bands)
    {
        var remaining = sample;
        for (var i = 0; i < _lowPasses.Length; i++)
        {
            bands[i] = _phaseCorrections[i].Process(_lowPasses[i].Process(remaining));
            remaining = _highPasses[i].Process(remaining);
        }

        bands[BandCount - 1] = remaining;
    }

    /// <summary>The complex gain from the input to one band for a sine at the given frequency.</summary>
    public Complex BandResponseAt(int band, double frequencyHz)
    {
        var response = _phaseCorrections[band].ResponseAt(frequencyHz, _sampleRate);
        for (var i = 0; i < band; i++)
        {
            response *= _highPasses[i].ResponseAt(frequencyHz, _sampleRate);
        }

        return band < _lowPasses.Length
            ? response * _lowPasses[band].ResponseAt(frequencyHz, _sampleRate)
            : response;
    }

    private FilterCascade LinkwitzRiley(double frequencyHz, Func<double, double, double, BiquadCoefficients> design)
    {
        var butterworth = ButterworthQs.Select(q => design(_sampleRate, frequencyHz, q)).ToArray();
        return new FilterCascade([.. butterworth, .. butterworth]);
    }
}
