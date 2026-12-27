namespace FitLab.Core.Audio;

public sealed class AudioDeviceException(string message, Exception? innerException = null)
    : Exception(message, innerException);
