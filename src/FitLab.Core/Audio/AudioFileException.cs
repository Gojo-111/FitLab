namespace FitLab.Core.Audio;

public sealed class AudioFileException(string message, Exception? innerException = null)
    : Exception(message, innerException);
