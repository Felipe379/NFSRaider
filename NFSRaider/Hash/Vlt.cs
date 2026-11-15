using NFSRaider.Enums;
using System;
using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using System.Text;

namespace NFSRaider.Hash
{
    public class Vlt : HashFactory
    {
        public override bool IsHash64 => false;
        public override HashType HashType => HashType.Vlt;

        public override ulong Hash(string stringToHash)
        {
            return Hash32(stringToHash);
        }

        public override byte[] GetBytes(string stringToHash)
        {
            return Encoding.ASCII.GetBytes(stringToHash);
        }

        public override ulong Hash(ReadOnlySpan<byte> bytesToHash)
        {
            return Hash32(bytesToHash);
        }

        public override HashState Begin()
        {
            return Begin32();
        }

        public override void Absorb(ref HashState state, ReadOnlySpan<byte> bytesToHash)
        {
            Absorb32(ref state, bytesToHash);
        }

        public override ulong Finish(HashState state, ReadOnlySpan<byte> bytesToHash)
        {
            return Finish32(state, bytesToHash);
        }

        public static uint Hash32(string str)
        {
            return Hash32(Encoding.ASCII.GetBytes(str));
        }

        public static uint HashHex32(uint value)
        {
            Span<byte> hex = stackalloc byte[10];
            hex[0] = (byte)'0';
            hex[1] = (byte)'x';

            for (int i = hex.Length - 1; i >= 2; i--)
            {
                var nibble = value & 0xF;
                hex[i] = (byte)(nibble < 10 ? '0' + nibble : 'a' + nibble - 10);
                value >>= 4;
            }

            return Hash32(hex);
        }

        public static uint Hash32(ReadOnlySpan<byte> arr)
        {
            return Finish32(Begin32(), arr);
        }

        public static HashState Begin32()
        {
            return new HashState { A = 0x9E3779B9, B = 0x9E3779B9, C = 0xABCDEF00 };
        }

        public static void Absorb32(ref HashState state, ReadOnlySpan<byte> arr)
        {
            var a = (uint)state.A;
            var b = (uint)state.B;
            var c = (uint)state.C;
            var offset = state.Length;

            while (arr.Length - offset >= 12)
            {
                a += BinaryPrimitives.ReadUInt32LittleEndian(arr[offset..]);
                b += BinaryPrimitives.ReadUInt32LittleEndian(arr[(offset + 4)..]);
                c += BinaryPrimitives.ReadUInt32LittleEndian(arr[(offset + 8)..]);
                Mix32_1(ref a, ref b, ref c);
                offset += 12;
            }

            state.A = a;
            state.B = b;
            state.C = c;
            state.Length = offset;
        }

        public static uint Finish32(HashState state, ReadOnlySpan<byte> arr)
        {
            Absorb32(ref state, arr);

            Span<byte> tail = stackalloc byte[12];
            arr[state.Length..].CopyTo(tail);

            var a = (uint)state.A + BinaryPrimitives.ReadUInt32LittleEndian(tail);
            var b = (uint)state.B + BinaryPrimitives.ReadUInt32LittleEndian(tail[4..]);
            var c = (uint)state.C + (uint)arr.Length + (BinaryPrimitives.ReadUInt32LittleEndian(tail[8..]) << 8);

            return Mix32_2(a, b, c);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void Mix32_1(ref uint a, ref uint b, ref uint c)
        {
            a = c >> 13 ^ (a - b - c);
            b = a << 8 ^ (b - c - a);
            c = b >> 13 ^ (c - a - b);
            a = c >> 12 ^ (a - b - c);
            b = a << 16 ^ (b - c - a);
            c = b >> 5 ^ (c - a - b);
            a = c >> 3 ^ (a - b - c);
            b = a << 10 ^ (b - c - a);
            c = b >> 15 ^ (c - a - b);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static uint Mix32_2(uint a, uint b, uint c)
        {
            a = c >> 13 ^ (a - b - c);
            b = a << 8 ^ (b - c - a);
            c = b >> 13 ^ (c - a - b);
            a = c >> 12 ^ (a - b - c);
            b = a << 16 ^ (b - c - a);
            c = b >> 5 ^ (c - a - b);
            a = c >> 3 ^ (a - b - c);
            b = a << 10 ^ (b - c - a);
            return b >> 15 ^ (c - a - b);
        }
    }
}
