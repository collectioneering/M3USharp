using System;

namespace M3USharper;

/// <summary>
/// Hex conversion utility, in lieu of Convert.FromHexString
/// </summary>
internal static class HexConversion
{
    public static unsafe byte[] DecodeHex(string source)
    {
        int sourceOffset = 0;
        int sourceLength = source.Length;
        if ((sourceLength & 1) != 0)
        {
            throw new ArgumentException("Invalid hex data length, expected multiple of 2");
        }
        if (source.StartsWith("0x", StringComparison.InvariantCultureIgnoreCase))
        {
            sourceOffset += 2;
            sourceLength -= 2;
        }
        if (sourceLength == 0)
        {
            return Array.Empty<byte>();
        }
        fixed (char* sourcePtr = source)
        {
            byte[] result = new byte[sourceLength >> 1];
            fixed (byte* resultPtr = result)
            {
                DecodeHexPtrValidatedInternal(sourcePtr + sourceOffset, resultPtr, result.Length);
            }
            return result;
        }
    }

    private static unsafe void DecodeHexPtrValidatedInternal(char* hex, byte* target, int byteCount)
    {
        char* rBuf = hex;
        byte* rRes = target;
        for (int i = 0; i < byteCount; i++)
        {
            byte v;
            char c = *rBuf++;
            if (c > 0x66)
            {
                throw new ArgumentException($"Illegal character {c} at position {rBuf - hex - 1}", nameof(hex));
            }
            if (c > 0x60)
            {
                v = (byte)((c + 9) << 4);
            }
            else if (c > 0x46)
            {
                throw new ArgumentException($"Illegal character {c} at position {rBuf - hex - 1}", nameof(hex));
            }
            else if (c > 0x40)
            {
                v = (byte)((c + 9) << 4);
            }
            else if (c > 0x39)
            {
                throw new ArgumentException($"Illegal character {c} at position {rBuf - hex - 1}", nameof(hex));
            }
            else if (c > 0x2F)
            {
                v = (byte)(c << 4);
            }
            else
            {
                throw new ArgumentException($"Illegal character {c} at position {rBuf - hex - 1}", nameof(hex));
            }
            c = *rBuf++;
            if (c > 0x66)
            {
                throw new ArgumentException($"Illegal character {c} at position {rBuf - hex - 1}", nameof(hex));
            }
            if (c > 0x60)
            {
                v |= (byte)((c + 9) & 0xf);
            }
            else if (c > 0x46)
            {
                throw new ArgumentException($"Illegal character {c} at position {rBuf - hex - 1}", nameof(hex));
            }
            else if (c > 0x40)
            {
                v |= (byte)((c + 9) & 0xf);
            }
            else if (c > 0x39)
            {
                throw new ArgumentException($"Illegal character {c} at position {rBuf - hex - 1}", nameof(hex));
            }
            else if (c > 0x2F)
            {
                v |= (byte)(c & 0xf);
            }
            else
            {
                throw new ArgumentException($"Illegal character {c} at position {rBuf - hex - 1}", nameof(hex));
            }
            *rRes = v;
            rRes++;
        }
    }
}
