using NFSRaider.Enums;
using System;
using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using System.Text;

namespace NFSRaider.Hash
{
    public class Vlt64 : HashFactory
    {
        private const ulong DefaultInitVal = 0xABCDEF0011223344;
        private const ulong GoldenRatio = 0x9e3779b97f4a7c13;

        public override bool IsHash64 => true;

        public override HashType HashType => HashType.Vlt64;

        public override ulong Hash(string stringToHash)
        {
            return Hash64(stringToHash);
        }

        public override byte[] GetBytes(string stringToHash)
        {
            return Encoding.UTF8.GetBytes(stringToHash);
        }

        public override ulong Hash(ReadOnlySpan<byte> bytesToHash)
        {
            return Hash64(bytesToHash);
        }

        public override HashState Begin()
        {
            return Begin64(DefaultInitVal);
        }

        public override void Absorb(ref HashState state, ReadOnlySpan<byte> bytesToHash)
        {
            Absorb64(ref state, bytesToHash);
        }

        public override ulong Finish(HashState state, ReadOnlySpan<byte> bytesToHash)
        {
            return bytesToHash.IsEmpty ? 0 : Finish64(state, bytesToHash);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void Mix64(ref ulong a, ref ulong b, ref ulong c)
        {
            a -= b;
            a -= c;
            a ^= (c >> 43);
            b -= c;
            b -= a;
            b ^= (a << 9);
            c -= a;
            c -= b;
            c ^= (b >> 8);
            a -= b;
            a -= c;
            a ^= (c >> 38);
            b -= c;
            b -= a;
            b ^= (a << 23);
            c -= a;
            c -= b;
            c ^= (b >> 5);
            a -= b;
            a -= c;
            a ^= (c >> 35);
            b -= c;
            b -= a;
            b ^= (a << 49);
            c -= a;
            c -= b;
            c ^= (b >> 11);
            a -= b;
            a -= c;
            a ^= (c >> 12);
            b -= c;
            b -= a;
            b ^= (a << 18);
            c -= a;
            c -= b;
            c ^= (b >> 22);
        }

        public static ulong Hash64(string str, ulong initVal = DefaultInitVal, bool returnZeroForEmpty = true)
        {
            if (string.IsNullOrEmpty(str) && (str == null || returnZeroForEmpty))
                return 0;

            return Hash64(Encoding.UTF8.GetBytes(str), initVal, returnZeroForEmpty);
        }

        public static ulong Hash64(ReadOnlySpan<byte> stringBytes, ulong initVal = DefaultInitVal, bool returnZeroForEmpty = true)
        {
            if (stringBytes.IsEmpty && returnZeroForEmpty)
                return 0;

            return Finish64(Begin64(initVal), stringBytes);
        }

        public static HashState Begin64(ulong initVal)
        {
            return new HashState { A = initVal, B = initVal, C = GoldenRatio };
        }

        public static void Absorb64(ref HashState state, ReadOnlySpan<byte> stringBytes)
        {
            var a = state.A;
            var b = state.B;
            var c = state.C;
            var offset = state.Length;

            while (stringBytes.Length - offset >= 24)
            {
                a += BinaryPrimitives.ReadUInt64LittleEndian(stringBytes[offset..]);
                b += BinaryPrimitives.ReadUInt64LittleEndian(stringBytes[(offset + 8)..]);
                c += BinaryPrimitives.ReadUInt64LittleEndian(stringBytes[(offset + 16)..]);
                Mix64(ref a, ref b, ref c);
                offset += 24;
            }

            state.A = a;
            state.B = b;
            state.C = c;
            state.Length = offset;
        }

        public static ulong Finish64(HashState state, ReadOnlySpan<byte> stringBytes)
        {
            Absorb64(ref state, stringBytes);

            Span<byte> tail = stackalloc byte[24];
            stringBytes[state.Length..].CopyTo(tail);

            var a = state.A + BinaryPrimitives.ReadUInt64LittleEndian(tail);
            var b = state.B + BinaryPrimitives.ReadUInt64LittleEndian(tail[8..]);
            var c = state.C + (ulong)stringBytes.Length + (BinaryPrimitives.ReadUInt64LittleEndian(tail[16..]) << 8);

            Mix64(ref a, ref b, ref c);

            return c;
        }
    }
}
