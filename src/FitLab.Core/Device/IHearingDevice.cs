using FitLab.Core.HearingAid;

namespace FitLab.Core.Device;

/// <summary>
/// A programmable pair of hearing aids. Every method throws <see cref="DeviceCommunicationException"/>
/// when the device cannot be reached.
/// </summary>
public interface IHearingDevice
{
    bool IsConnected { get; }

    Task ConnectAsync(CancellationToken cancellationToken = default);

    Task<HearingAidSettings> ReadSettingsAsync(CancellationToken cancellationToken = default);

    Task WriteSettingsAsync(HearingAidSettings settings, CancellationToken cancellationToken = default);

    Task DisconnectAsync(CancellationToken cancellationToken = default);
}
