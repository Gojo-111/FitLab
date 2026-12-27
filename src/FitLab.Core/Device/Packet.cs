using System.Buffers.Binary;

namespace FitLab.Core.Device;

/// <summary>
/// One message to or from the device. Multi-byte numbers are little-endian.
/// <code>
/// offset  size  field
/// 0       2     magic "FL"
/// 2       1     protocol version
/// 3       1     command
/// 4       1     sequence number, echoed in the reply
/// 5       2     payload length N
/// 7       N     payload
/// 7+N     2     CRC-16 of all bytes before it
/// </code>
/// </summary>
public sealed record Packet(DeviceCommand Command, byte Sequence, byte[] Payload)
{
    public const int HeaderLength = 7;
    public const int ChecksumLength = 2;

    private const byte ProtocolVersion = 1;

    // The u8 suffix makes a byte sequence directly, without going through a UTF-16 string.
    private static ReadOnlySpan<byte> Magic => "FL"u8;

    public byte[] Encode()
    {
        var bytes = new byte[HeaderLength + Payload.Length + ChecksumLength];
        Magic.CopyTo(bytes);
        bytes[2] = ProtocolVersion;
        bytes[3] = (byte)Command;
        bytes[4] = Sequence;
        BinaryPrimitives.WriteUInt16LittleEndian(bytes.AsSpan(5), checked((ushort)Payload.Length));
        Payload.CopyTo(bytes, HeaderLength);
        BinaryPrimitives.WriteUInt16LittleEndian(
            bytes.AsSpan(HeaderLength + Payload.Length), Crc16.Compute(bytes.AsSpan(..^ChecksumLength)));
        return bytes;
    }

    /// <exception cref="PacketException">The bytes are damaged or not a FitLab packet.</exception>
    public static Packet Decode(ReadOnlySpan<byte> bytes)
    {
        if (bytes.Length < HeaderLength + ChecksumLength)
        {
            throw new PacketException("Packet is too short.");
        }

        // The checksum comes first: until it passes, no other field can be trusted.
        var expected = BinaryPrimitives.ReadUInt16LittleEndian(bytes[^ChecksumLength..]);
        if (Crc16.Compute(bytes[..^ChecksumLength]) != expected)
        {
            throw new PacketException("Checksum mismatch.");
        }

        if (!bytes.StartsWith(Magic))
        {
            throw new PacketException("Not a FitLab packet.");
        }

        if (bytes[2] != ProtocolVersion)
        {
            throw new PacketException($"Unsupported protocol version {bytes[2]}.");
        }

        var payload = bytes[HeaderLength..^ChecksumLength];
        if (BinaryPrimitives.ReadUInt16LittleEndian(bytes[5..]) != payload.Length)
        {
            throw new PacketException("Payload length does not match the header.");
        }

        return new Packet((DeviceCommand)bytes[3], bytes[4], payload.ToArray());
    }
}
