using FitLab.Core.Audiology;
using FitLab.Core.Dsp;
using FitLab.Core.HearingAid;

namespace FitLab.Core.Audio;

/// <summary>Renders a recording for every listening mode so the app can switch between them instantly.</summary>
public sealed class ListeningRenderer
{
    private const int BlockLength = 4096;

    public async Task<ListeningClips> RenderAsync(
        AudioClip original,
        Audiogram audiogram,
        HearingAidSettings settings,
        CancellationToken cancellationToken = default)
    {
        var leftTask = Task.Run(
            () => RenderEar(original.Left, audiogram.Left, settings.Left, cancellationToken), cancellationToken);
        var rightTask = Task.Run(
            () => RenderEar(original.Right, audiogram.Right, settings.Right, cancellationToken), cancellationToken);
        var ears = await Task.WhenAll(leftTask, rightTask);
        var (left, right) = (ears[0], ears[1]);

        return new ListeningClips(
            original,
            new AudioClip(left.Processed, right.Processed),
            new AudioClip(left.Unaided, right.Unaided),
            new AudioClip(left.Aided, right.Aided));
    }

    private static EarRender RenderEar(
        float[] input, EarAudiogram audiogram, EarSettings settings, CancellationToken cancellationToken)
    {
        var processed = Run(new HearingAidProcessor(settings, AudioClip.SampleRate), input, cancellationToken);
        var unaided = Run(new HearingLossSimulator(audiogram, AudioClip.SampleRate), input, cancellationToken);
        var aided = Run(new HearingLossSimulator(audiogram, AudioClip.SampleRate), processed, cancellationToken);
        return new EarRender(processed, unaided, aided);
    }

    private static float[] Run(IEarProcessor processor, float[] input, CancellationToken cancellationToken)
    {
        var output = new float[input.Length];
        for (var start = 0; start < input.Length; start += BlockLength)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var length = Math.Min(BlockLength, input.Length - start);
            processor.Process(input.AsSpan(start, length), output.AsSpan(start, length));
        }

        return output;
    }

    private sealed record EarRender(float[] Processed, float[] Unaided, float[] Aided);
}
