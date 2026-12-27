namespace FitLab.Core.Dsp;

/// <summary>
/// Enforces the maximum power output. The attack is instant, so no sample ever exceeds the ceiling.
/// </summary>
public sealed class OutputLimiter(double maxOutputDbSpl, int sampleRate)
{
    private const double ReleaseMs = 50;

    private readonly double _ceiling = SoundLevel.DbSplToAmplitude(maxOutputDbSpl);
    private readonly double _release = Math.Exp(-1 / (ReleaseMs / 1000 * sampleRate));
    private double _peak;

    public double Process(double sample)
    {
        _peak = Math.Max(SoundLevel.SilenceAmplitude, Math.Max(Math.Abs(sample), _release * _peak));
        return _peak > _ceiling ? sample * _ceiling / _peak : sample;
    }
}
