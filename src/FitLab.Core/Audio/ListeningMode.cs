namespace FitLab.Core.Audio;

public enum ListeningMode
{
    /// <summary>The recording as a person with normal hearing hears it.</summary>
    Original,

    /// <summary>The hearing aid's output, without the patient's hearing loss.</summary>
    Processed,

    /// <summary>The recording through the patient's hearing loss.</summary>
    Unaided,

    /// <summary>The hearing aid's output through the patient's hearing loss.</summary>
    Aided,
}
