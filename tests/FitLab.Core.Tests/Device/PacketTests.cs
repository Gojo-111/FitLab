using System.Text;
using FitLab.Core.Audiology;
using FitLab.Core.Device;
using FitLab.Core.HearingAid;

namespace FitLab.Core.Tests.Device;

public class PacketTests
{
    [Fact]
    public void Crc_matches_the_published_check_value() =>
        Assert.Equal(0x29B1, Crc16.Compute(Encoding.ASCII.GetBytes("123456789")));

    [Fact]
    public void Encoded_bytes_follow_the_documented_layout()
    {
        var bytes = new Packet(DeviceCommand.ReadSettings, 7, [0xAA, 0xBB]).Encode();

        Assert.Equal([0x46, 0x4C, 1, 0x02, 7, 2, 0, 0xAA, 0xBB], bytes[..^2]);
        Assert.Equal(Crc16.Compute(bytes.AsSpan(..^2)), BitConverter.ToUInt16(bytes, bytes.Length - 2));
    }

    [Fact]
    public void Decoding_restores_the_packet()
    {
        var decoded = Packet.Decode(new Packet(DeviceCommand.WriteSettings, 200, [1, 2, 3]).Encode());

        Assert.Equal(DeviceCommand.WriteSettings, decoded.Command);
        Assert.Equal(200, decoded.Sequence);
        Assert.Equal([1, 2, 3], decoded.Payload);
    }

    [Fact]
    public void Any_single_flipped_bit_is_detected()
    {
        var original = new Packet(DeviceCommand.WriteSettings, 1, [1, 2, 3, 4]).Encode();

        for (var bit = 0; bit < original.Length * 8; bit++)
        {
            byte[] damaged = [.. original];
            damaged[bit / 8] ^= (byte)(1 << (bit % 8));
            Assert.Throws<PacketException>(() => Packet.Decode(damaged));
        }
    }

    [Fact]
    public void Truncated_packets_are_rejected() =>
        Assert.Throws<PacketException>(() => Packet.Decode([0x46, 0x4C, 1]));

    [Fact]
    public void Settings_survive_a_round_trip()
    {
        var band = new BandSettings
        {
            GainDb = 23.5,
            CompressionThresholdDbSpl = 48,
            CompressionRatio = 2.3,
            AttackMs = 7,
            ReleaseMs = 250,
        };
        var settings = HearingAidSettings.Default
            .With(Ear.Left, EarSettings.Default.WithBand(3, band).WithMaxOutput(88));

        Assert.Equal(settings, SettingsCodec.Decode(SettingsCodec.Encode(settings)));
    }

    [Fact]
    public void Settings_the_device_does_not_support_are_rejected()
    {
        var payload = SettingsCodec.Encode(HearingAidSettings.Default);
        payload[0] = 0xFF;
        payload[1] = 0xFF;

        Assert.Throws<PacketException>(() => SettingsCodec.Decode(payload));
        Assert.Throws<PacketException>(() => SettingsCodec.Decode(payload.AsSpan(1)));
    }
}
