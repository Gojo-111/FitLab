using System.Numerics;

namespace FitLab.Core.Dsp;

/// <summary>Several biquads in series, which is how steeper filters are built.</summary>
public sealed class FilterCascade(IEnumerable<BiquadCoefficients> sections)
{
    private readonly BiquadFilter[] _filters = [.. sections.Select(section => new BiquadFilter(section))];

    public double Process(double sample)
    {
        foreach (var filter in _filters)
        {
            sample = filter.Process(sample);
        }

        return sample;
    }

    public Complex ResponseAt(double frequencyHz, double sampleRate) =>
        _filters.Aggregate(
            Complex.One,
            (response, filter) => response * filter.Coefficients.ResponseAt(frequencyHz, sampleRate));
}
