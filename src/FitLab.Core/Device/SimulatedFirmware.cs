using FitLab.Core.HearingAid;

namespace FitLab.Core.Device;

/// <summary>The device end of the protocol: remembers the programmed settings and answers packets.</summary>
public sealed class SimulatedFirmware
{
    private byte[] _settingsPayload = SettingsCodec.Encode(HearingAidSettings.Default);

    /// <summary>Returns the reply, or null when the request is damaged and therefore ignored.</summary>
    public byte[]? Handle(byte[] requestBytes)
    {
        try
        {
            var request = Packet.Decode(requestBytes);
            return (request with { Payload = Execute(request) }).Encode();
        }
        catch (PacketException)
        {
            return null;
        }
    }

    private byte[] Execute(Packet request)
    {
        switch (request.Command)
        {
            case DeviceCommand.Hello:
                return [];
            case DeviceCommand.ReadSettings:
                return _settingsPayload;
            case DeviceCommand.WriteSettings:
                SettingsCodec.Decode(request.Payload);
                _settingsPayload = request.Payload;
                return [];
            default:
                throw new PacketException($"Unknown command {request.Command}.");
        }
    }
}
