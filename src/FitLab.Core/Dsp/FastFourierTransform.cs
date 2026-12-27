using System.Numerics;

namespace FitLab.Core.Dsp;

/// <summary>In-place radix-2 FFT.</summary>
public static class FastFourierTransform
{
    public static void Forward(Span<Complex> data)
    {
        if (!BitOperations.IsPow2(data.Length))
        {
            throw new ArgumentException("Length must be a power of two.", nameof(data));
        }

        ReorderByReversedBits(data);
        for (var size = 2; size <= data.Length; size *= 2)
        {
            CombineHalves(data, size);
        }
    }

    private static void ReorderByReversedBits(Span<Complex> data)
    {
        var reversed = 0;
        for (var i = 1; i < data.Length; i++)
        {
            var bit = data.Length >> 1;
            while ((reversed & bit) != 0)
            {
                reversed ^= bit;
                bit >>= 1;
            }

            reversed |= bit;
            if (i < reversed)
            {
                (data[i], data[reversed]) = (data[reversed], data[i]);
            }
        }
    }

    private static void CombineHalves(Span<Complex> data, int size)
    {
        var half = size / 2;
        for (var k = 0; k < half; k++)
        {
            var twiddle = Complex.FromPolarCoordinates(1, -2 * Math.PI * k / size);
            for (var start = k; start < data.Length; start += size)
            {
                var even = data[start];
                var odd = twiddle * data[start + half];
                data[start] = even + odd;
                data[start + half] = even - odd;
            }
        }
    }
}
