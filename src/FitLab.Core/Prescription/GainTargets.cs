using System.Collections.Immutable;
using FitLab.Core.Audiology;

namespace FitLab.Core.Prescription;

/// <summary>Target insertion gain in dB for one ear, in <see cref="AudiometricFrequencies"/> order.</summary>
public sealed class GainTargets
{
    public GainTargets(ImmutableArray<double> gainsDb)
    {
        if (gainsDb.IsDefault || gainsDb.Length != AudiometricFrequencies.Count)
        {
            throw new ArgumentException($"Expected {AudiometricFrequencies.Count} gains.", nameof(gainsDb));
        }

        GainsDb = gainsDb;
    }

    public ImmutableArray<double> GainsDb { get; }

    public double At(int frequencyHz) => GainsDb[AudiometricFrequencies.IndexOf(frequencyHz)];
}
