namespace FitLab.Core.Device;

/// <summary>Carries raw bytes to the device and back. It may lose or damage them.</summary>
public interface IDeviceLink
{
    /// <summary>Sends a request and waits for the reply. Waits until cancelled if no reply arrives.</summary>
    Task<byte[]> ExchangeAsync(byte[] request, CancellationToken cancellationToken);
}
