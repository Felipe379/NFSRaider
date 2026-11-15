using NFSRaider.Enums;
using System;
using System.Text;

namespace NFSRaider.Hash
{
    public class VltVlt : HashFactory
    {
        public override bool IsHash64 => false;
        public override HashType HashType => HashType.VltVlt;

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
            return Vlt.Begin32();
        }

        public override void Absorb(ref HashState state, ReadOnlySpan<byte> bytesToHash)
        {
            Vlt.Absorb32(ref state, bytesToHash);
        }

        public override ulong Finish(HashState state, ReadOnlySpan<byte> bytesToHash)
        {
            return Vlt.HashHex32(Vlt.Finish32(state, bytesToHash));
        }

        public static uint Hash32(string StringToHash)
        {
            return Vlt.HashHex32(Vlt.Hash32(StringToHash));
        }

        public static uint Hash32(ReadOnlySpan<byte> bytesToHash)
        {
            return Vlt.HashHex32(Vlt.Hash32(bytesToHash));
        }
    }
}
