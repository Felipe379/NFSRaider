using NFSRaider.Enums;
using System;

namespace NFSRaider.Hash
{
    public class VltHex : HashFactory
    {
        public HashFactory Inner { get; }
        public override bool IsHash64 => false;
        public override HashType HashType { get; }

        private VltHex(HashType hashType, HashFactory inner)
        {
            HashType = hashType;
            Inner = inner;
        }

        public static VltHex FromBin()
        {
            return new VltHex(HashType.VltBin, new Bin());
        }

        public static VltHex FromVlt()
        {
            return new VltHex(HashType.VltVlt, new Vlt());
        }

        public override ulong Hash(string stringToHash)
        {
            return Vlt.HashHex32((uint)Inner.Hash(stringToHash));
        }

        public override byte[] GetBytes(string stringToHash)
        {
            return Inner.GetBytes(stringToHash);
        }

        public override ulong Hash(ReadOnlySpan<byte> bytesToHash)
        {
            return Vlt.HashHex32((uint)Inner.Hash(bytesToHash));
        }

        public override HashState Begin()
        {
            return Inner.Begin();
        }

        public override void Absorb(ref HashState state, ReadOnlySpan<byte> bytesToHash)
        {
            Inner.Absorb(ref state, bytesToHash);
        }

        public override ulong Finish(HashState state, ReadOnlySpan<byte> bytesToHash)
        {
            return Vlt.HashHex32((uint)Inner.Finish(state, bytesToHash));
        }
    }
}
