namespace FitLab.Core.Device;

/// <summary>CRC-16/CCITT-FALSE: polynomial 0x1021, initial value 0xFFFF.</summary>
public static class Crc16
{
    private const ushort Polynomial = 0x1021;
    private const ushort InitialValue = 0xFFFF;

    public static ushort Compute(ReadOnlySpan<byte> data)
    {
        var crc = InitialValue;
        foreach (var value in data)
        {
            crc ^= (ushort)(value << 8);
            for (var bit = 0; bit < 8; bit++)
            {
                var topBitSet = (crc & 0x8000) != 0;
                crc = (ushort)(crc << 1);
                if (topBitSet)
                {
                    crc ^= Polynomial;
                }
            }
        }

        return crc;
    }
}
