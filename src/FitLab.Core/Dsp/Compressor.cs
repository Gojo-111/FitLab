using FitLab.Core.HearingAid;

namespace FitLab.Core.Dsp;

/// <summary>Wide dynamic range compression for one band.</summary>
public sealed class Compressor(BandSettings settings, int sampleRate)
{
    private readonly LevelDetector _detector = new(settings.AttackMs, settings.ReleaseMs, sampleRate);
    private readonly double _linearGain = SoundLevel.DbToRatio(settings.GainDb);
    private readonly double _threshold = SoundLevel.DbSplToAmplitude(settings.CompressionThresholdDbSpl);

    // CompressionCurve in linear units: gain falls as (level / threshold) ^ (1/ratio - 1).
    private readonly double _slope = 1 / settings.CompressionRatio - 1;

    public double Process(double sample)
    {
        var level = _detector.Process(sample);
        var gain = level > _threshold
            ? _linearGain * Math.Pow(level / _threshold, _slope)
            : _linearGain;
        return sample * gain;
    }
}
