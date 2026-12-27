using FitLab.Core.Dsp;

namespace FitLab.Core.Audio;

/// <summary>A stereo recording held in memory. The left channel is for the left ear.</summary>
public sealed class AudioClip
{
    /// <summary>Everything in FitLab runs at this rate. File readers resample to it.</summary>
    public const int SampleRate = 48_000;

    public AudioClip(float[] left, float[] right)
    {
        if (left.Length != right.Length)
        {
            throw new ArgumentException("Both channels must have the same length.", nameof(right));
        }

        Left = left;
        Right = right;
    }

    public float[] Left { get; }

    public float[] Right { get; }

    public int Length => Left.Length;

    public TimeSpan Duration => TimeSpan.FromSeconds((double)Length / SampleRate);

    /// <summary>Average level of the louder channel.</summary>
    public double LevelDbSpl => SoundLevel.MeanSquareToDbSpl(Math.Max(MeanSquare(Left), MeanSquare(Right)));

    /// <summary>Returns a copy scaled so its average level matches the requested one.</summary>
    public AudioClip AtLevel(double dbSpl)
    {
        var gain = (float)SoundLevel.DbToRatio(dbSpl - LevelDbSpl);
        return new AudioClip(Scale(Left, gain), Scale(Right, gain));
    }

    private static double MeanSquare(float[] samples)
    {
        var sum = 0.0;
        foreach (var sample in samples)
        {
            sum += (double)sample * sample;
        }

        return samples.Length == 0 ? 0 : sum / samples.Length;
    }

    private static float[] Scale(float[] samples, float gain) => Array.ConvertAll(samples, sample => sample * gain);
}
