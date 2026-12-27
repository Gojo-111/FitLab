using System.Buffers.Binary;
using System.Collections.Immutable;
using FitLab.Core.Audiology;
using FitLab.Core.HearingAid;

namespace FitLab.Core.Device;

/// <summary>
/// Converts settings to and from the packet payload: right ear, then left ear.
/// Each ear is eight 10-byte bands followed by the maximum output. All fields are unsigned 16-bit.
/// <code>
/// band:  gain (0.1 dB) | threshold (0.1 dB) | ratio (0.01) | attack (0.1 ms) | release (0.1 ms)
/// ear:   band x 8      | maximum output (0.1 dB)
/// </code>
/// </summary>
public static class SettingsCodec
{
    private const int BandLength = 10;
    private const int EarLength = BandLength * AudiometricFrequencies.Count + 2;

    public const int PayloadLength = 2 * EarLength;

    private const double Tenths = 10;
    private const double Hundredths = 100;

    public static byte[] Encode(HearingAidSettings settings)
    {
        var payload = new byte[PayloadLength];
        WriteEar(payload.AsSpan(0, EarLength), settings.Right);
        WriteEar(payload.AsSpan(EarLength), settings.Left);
        return payload;
    }

    /// <exception cref="PacketException">Wrong length, or a value the hearing aid does not support.</exception>
    public static HearingAidSettings Decode(ReadOnlySpan<byte> payload)
    {
        if (payload.Length != PayloadLength)
        {
            throw new PacketException($"Expected {PayloadLength} bytes of settings but received {payload.Length}.");
        }

        try
        {
            return new HearingAidSettings(ReadEar(payload[..EarLength]), ReadEar(payload[EarLength..]));
        }
        catch (ArgumentOutOfRangeException exception)
        {
            throw new PacketException("The settings contain an unsupported value.", exception);
        }
    }

    private static void WriteEar(Span<byte> target, EarSettings ear)
    {
        foreach (var band in ear.Bands)
        {
            WriteScaled(target, band.GainDb, Tenths);
            WriteScaled(target[2..], band.CompressionThresholdDbSpl, Tenths);
            WriteScaled(target[4..], band.CompressionRatio, Hundredths);
            WriteScaled(target[6..], band.AttackMs, Tenths);
            WriteScaled(target[8..], band.ReleaseMs, Tenths);
            target = target[BandLength..];
        }

        WriteScaled(target, ear.MaxOutputDbSpl, Tenths);
    }

    private static EarSettings ReadEar(ReadOnlySpan<byte> source)
    {
        var bands = ImmutableArray.CreateBuilder<BandSettings>(AudiometricFrequencies.Count);
        for (var i = 0; i < AudiometricFrequencies.Count; i++)
        {
            bands.Add(new BandSettings
            {
                GainDb = ReadScaled(source, Tenths),
                CompressionThresholdDbSpl = ReadScaled(source[2..], Tenths),
                CompressionRatio = ReadScaled(source[4..], Hundredths),
                AttackMs = ReadScaled(source[6..], Tenths),
                ReleaseMs = ReadScaled(source[8..], Tenths),
            });
            source = source[BandLength..];
        }

        return new EarSettings(bands.MoveToImmutable(), ReadScaled(source, Tenths));
    }

    private static void WriteScaled(Span<byte> target, double value, double scale) =>
        BinaryPrimitives.WriteUInt16LittleEndian(target, checked((ushort)Math.Round(value * scale)));

    private static double ReadScaled(ReadOnlySpan<byte> source, double scale) =>
        BinaryPrimitives.ReadUInt16LittleEndian(source) / scale;
}
