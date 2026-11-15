using NFSRaider.Enums;
using System;
using System.Text;

namespace NFSRaider.Hash
{
    public class VltBin : HashFactory
    {
        public override bool IsHash64 => false;
        public override HashType HashType => HashType.VltBin;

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
            return Bin.Begin32();
        }

        public override void Absorb(ref HashState state, ReadOnlySpan<byte> bytesToHash)
        {
            Bin.Absorb32(ref state, bytesToHash);
        }

        public override ulong Finish(HashState state, ReadOnlySpan<byte> bytesToHash)
        {
            return Vlt.HashHex32(Bin.Finish32(state, bytesToHash));
        }

        public static uint Hash32(string stringToHash)
        {
            return Vlt.HashHex32(Bin.Hash32(stringToHash));
        }

        public static uint Hash32(ReadOnlySpan<byte> bytesToHash)
        {
            return Vlt.HashHex32(Bin.Hash32(bytesToHash));
        }
    }
}
