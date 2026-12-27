namespace FitLab.Core.Dsp;

/// <summary>
/// Follows a signal's peak amplitude with separate attack and release times.
/// This is the "smooth decoupled peak detector" from Giannoulis, Massberg and Reiss (2012),
/// "Digital Dynamic Range Compressor Design", J. Audio Eng. Soc. 60(6).
/// </summary>
public sealed class LevelDetector(double attackMs, double releaseMs, int sampleRate)
{
    private readonly double _attack = SmoothingFactor(attackMs, sampleRate);
    private readonly double _release = SmoothingFactor(releaseMs, sampleRate);
    private double _peak;
    private double _level;

    public double Process(double sample)
    {
        _peak = Math.Max(SoundLevel.SilenceAmplitude, Math.Max(Math.Abs(sample), _release * _peak));
        _level = _attack * _level + (1 - _attack) * _peak;
        return _level;
    }

    /// <summary>One-pole coefficient that covers 63% of a step in the given time.</summary>
    private static double SmoothingFactor(double timeMs, int sampleRate) =>
        Math.Exp(-1 / (timeMs / 1000 * sampleRate));
}
