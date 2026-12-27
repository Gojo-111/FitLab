namespace FitLab.Core.Audio;

/// <summary>The same recording rendered for each <see cref="ListeningMode"/>, all equally long.</summary>
public sealed record ListeningClips(AudioClip Original, AudioClip Processed, AudioClip Unaided, AudioClip Aided)
{
    public AudioClip this[ListeningMode mode] => mode switch
    {
        ListeningMode.Original => Original,
        ListeningMode.Processed => Processed,
        ListeningMode.Unaided => Unaided,
        ListeningMode.Aided => Aided,
        _ => throw new ArgumentOutOfRangeException(nameof(mode)),
    };
}
