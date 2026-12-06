using NFSRaider.Enums;
using System;
using System.Text;

namespace NFSRaider.Hash
{
    public class Bin : HashFactory
    {
        public const uint Multiplier = 0x21;
        public const uint InverseMultiplier = 0x3E0F83E1;

        public override bool IsHash64 => false;

        public override HashType HashType => HashType.Bin;

        public override ulong Hash(string stringToHash)
        {
            return Hash32(stringToHash);
        }

        public override byte[] GetBytes(string stringToHash)
        {
            return Encoding.Latin1.GetBytes(stringToHash);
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

        public static uint Hash32(string stringToHash)
        {
            var hash = uint.MaxValue;

            foreach (var value in stringToHash)
            {
                if (value > 0xFF)
                    return Hash32(Encoding.Latin1.GetBytes(stringToHash));

                hash = hash * Multiplier + value;
            }

            return hash;
        }

        public static uint Hash32(ReadOnlySpan<byte> bytesToHash)
        {
            return Continue(uint.MaxValue, bytesToHash);
        }

        public static HashState Begin32()
        {
            return new HashState { A = uint.MaxValue };
        }

        public static void Absorb32(ref HashState state, ReadOnlySpan<byte> bytesToHash)
        {
            state.A = Continue((uint)state.A, bytesToHash[state.Length..]);
            state.Length = bytesToHash.Length;
        }

        public static uint Finish32(HashState state, ReadOnlySpan<byte> bytesToHash)
        {
            return Continue((uint)state.A, bytesToHash[state.Length..]);
        }

        public static uint Continue(uint hash, ReadOnlySpan<byte> bytesToHash)
        {
            foreach (var value in bytesToHash)
            {
                hash *= Multiplier;
                hash += value;
            }

            return hash;
        }

        public static uint Power(int length)
        {
            return Power(Multiplier, length);
        }

        public static uint InversePower(int length)
        {
            return Power(InverseMultiplier, length);
        }

        private static uint Power(uint factor, int length)
        {
            var power = 1u;

            while (length > 0)
            {
                if ((length & 1) != 0)
                    power *= factor;

                factor *= factor;
                length >>= 1;
            }

            return power;
        }
    }
}
