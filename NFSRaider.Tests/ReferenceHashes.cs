using NFSRaider.Enums;
using System;
using System.Buffers.Binary;
using System.Text;

namespace NFSRaider.Tests
{
    public static class ReferenceHashes
    {
        public static ulong Hash(HashType hashType, string value)
        {
            return hashType switch
            {
                HashType.Bin => Bin(value),
                HashType.Vlt => Vlt(value),
                HashType.Vlt64 => Vlt64(value),
                HashType.VltBin => Vlt("0x" + Bin(value).ToString("x8")),
                HashType.VltVlt => Vlt("0x" + Vlt(value).ToString("x8")),
                _ => throw new ArgumentOutOfRangeException(nameof(hashType)),
            };
        }

        public static uint Bin(string value)
        {
            var bytes = Encoding.GetEncoding("ISO-8859-1").GetBytes(value);
            var hash = uint.MaxValue;

            foreach (var b in bytes)
            {
                hash = hash * 33 + b;
            }

            return hash;
        }

        public static uint Vlt(string value)
        {
            var bytes = Encoding.ASCII.GetBytes(value);
            uint a = 0x9E3779B9;
            uint b = 0x9E3779B9;
            uint c = 0xABCDEF00;
            var offset = 0;

            while (bytes.Length - offset >= 12)
            {
                a += BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(offset));
                b += BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(offset + 4));
                c += BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(offset + 8));
                Mix32(ref a, ref b, ref c);
                offset += 12;
            }

            c += (uint)bytes.Length;

            for (int i = 0; i < bytes.Length - offset; i++)
            {
                uint current = bytes[offset + i];

                if (i < 4)
                    a += current << (8 * i);
                else if (i < 8)
                    b += current << (8 * (i - 4));
                else
                    c += current << (8 * (i - 7));
            }

            Mix32(ref a, ref b, ref c);

            return c;
        }

        public static ulong Vlt64(string value)
        {
            if (string.IsNullOrEmpty(value))
                return 0;

            var bytes = Encoding.UTF8.GetBytes(value);
            ulong a = 0xABCDEF0011223344;
            ulong b = 0xABCDEF0011223344;
            ulong c = 0x9E3779B97F4A7C13;
            var offset = 0;

            while (bytes.Length - offset >= 24)
            {
                a += BinaryPrimitives.ReadUInt64LittleEndian(bytes.AsSpan(offset));
                b += BinaryPrimitives.ReadUInt64LittleEndian(bytes.AsSpan(offset + 8));
                c += BinaryPrimitives.ReadUInt64LittleEndian(bytes.AsSpan(offset + 16));
                Mix64(ref a, ref b, ref c);
                offset += 24;
            }

            c += (ulong)bytes.Length;

            for (int i = 0; i < bytes.Length - offset; i++)
            {
                ulong current = bytes[offset + i];

                if (i < 8)
                    a += current << (8 * i);
                else if (i < 16)
                    b += current << (8 * (i - 8));
                else
                    c += current << (8 * (i - 15));
            }

            Mix64(ref a, ref b, ref c);

            return c;
        }

        private static void Mix32(ref uint a, ref uint b, ref uint c)
        {
            a -= b; a -= c; a ^= c >> 13;
            b -= c; b -= a; b ^= a << 8;
            c -= a; c -= b; c ^= b >> 13;
            a -= b; a -= c; a ^= c >> 12;
            b -= c; b -= a; b ^= a << 16;
            c -= a; c -= b; c ^= b >> 5;
            a -= b; a -= c; a ^= c >> 3;
            b -= c; b -= a; b ^= a << 10;
            c -= a; c -= b; c ^= b >> 15;
        }

        private static void Mix64(ref ulong a, ref ulong b, ref ulong c)
        {
            a -= b; a -= c; a ^= c >> 43;
            b -= c; b -= a; b ^= a << 9;
            c -= a; c -= b; c ^= b >> 8;
            a -= b; a -= c; a ^= c >> 38;
            b -= c; b -= a; b ^= a << 23;
            c -= a; c -= b; c ^= b >> 5;
            a -= b; a -= c; a ^= c >> 35;
            b -= c; b -= a; b ^= a << 49;
            c -= a; c -= b; c ^= b >> 11;
            a -= b; a -= c; a ^= c >> 12;
            b -= c; b -= a; b ^= a << 18;
            c -= a; c -= b; c ^= b >> 22;
        }
    }
}
