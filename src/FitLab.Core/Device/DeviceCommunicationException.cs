namespace FitLab.Core.Device;

/// <summary>The device did not answer, or its answer was unusable. Trying again may help.</summary>
public class DeviceCommunicationException(string message, Exception? innerException = null)
    : Exception(message, innerException);
