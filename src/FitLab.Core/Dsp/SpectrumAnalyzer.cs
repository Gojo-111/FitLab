using System.Numerics;

namespace FitLab.Core.Dsp;

/// <summary>Measures how much sound falls in each sixth-octave band of <see cref="FrequencyGrid"/>.</summary>
public sealed class SpectrumAnalyzer
{
    public const int FrameLength = 4096;

    private readonly double[] _window;
    private readonly double _windowPower;
    private readonly (int First, int Last)[] _binRanges;

    public SpectrumAnalyzer(int sampleRate)
    {
        _window =
        [
            .. Enumerable.Range(0, FrameLength)
                .Select(i => 0.5 - 0.5 * Math.Cos(2 * Math.PI * i / FrameLength)),
        ];
        _windowPower = _window.Sum(value => value * value);

        var hzPerBin = (double)sampleRate / FrameLength;
        var halfBand = Math.Pow(2, 0.5 / FrequencyGrid.PointsPerOctave);
        _binRanges =
        [
            .. FrequencyGrid.Hz.Select(centre => (
                (int)Math.Round(centre / halfBand / hzPerBin),
                (int)Math.Round(centre * halfBand / hzPerBin))),
        ];
    }

    /// <summary>
    /// Band levels in dB SPL for the frame starting at <paramref name="start"/>.
    /// Samples past the end of the signal count as silence.
    /// </summary>
    public IReadOnlyList<double> Analyze(ReadOnlySpan<float> samples, int start)
    {
        var bins = new Complex[FrameLength];
        var available = Math.Clamp(samples.Length - start, 0, FrameLength);
        for (var i = 0; i < available; i++)
        {
            bins[i] = samples[start + i] * _window[i];
        }

        FastFourierTransform.Forward(bins);
        return [.. _binRanges.Select(range => SoundLevel.MeanSquareToDbSpl(MeanSquare(bins, range)))];
    }

    private double MeanSquare(Complex[] bins, (int First, int Last) range)
    {
        var power = 0.0;
        for (var bin = range.First; bin <= range.Last; bin++)
        {
            power += bins[bin].Real * bins[bin].Real + bins[bin].Imaginary * bins[bin].Imaginary;
        }

        // Doubled because a real signal has a mirrored copy of each bin above the Nyquist frequency.
        return 2 * power / (FrameLength * _windowPower);
    }
}
