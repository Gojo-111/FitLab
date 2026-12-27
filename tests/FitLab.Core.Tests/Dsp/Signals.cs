using FitLab.Core.Audio;
using FitLab.Core.Dsp;

namespace FitLab.Core.Tests.Dsp;

internal static class Signals
{
    public const int SampleRate = AudioClip.SampleRate;

    public static float[] Sine(double frequencyHz, double levelDbSpl, double seconds = 1)
    {
        var amplitude = SoundLevel.DbSplToAmplitude(levelDbSpl);
        return
        [
            .. Enumerable.Range(0, (int)(seconds * SampleRate))
                .Select(i => (float)(amplitude * Math.Sin(2 * Math.PI * frequencyHz * i / SampleRate))),
        ];
    }

    /// <summary>Level of the second half of the signal, after filters and compressors have settled.</summary>
    public static double SettledLevel(IReadOnlyList<float> samples)
    {
        var settled = samples.Skip(samples.Count / 2).ToArray();
        return SoundLevel.MeanSquareToDbSpl(settled.Average(sample => (double)sample * sample));
    }

    public static float[] Run(this IEarProcessor processor, float[] input)
    {
        var output = new float[input.Length];
        processor.Process(input, output);
        return output;
    }
}
