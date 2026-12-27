namespace FitLab.Core.Device;

/// <summary>Received bytes are not a valid packet.</summary>
public sealed class PacketException(string message, Exception? innerException = null)
    : DeviceCommunicationException(message, innerException);
