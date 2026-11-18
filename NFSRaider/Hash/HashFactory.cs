using NFSRaider.Enums;
using System;
using System.Text;

namespace NFSRaider.Hash
{
    public abstract class HashFactory
    {
        public abstract bool IsHash64 { get; }
        public abstract HashType HashType { get; }

        public abstract ulong Hash(string stringToHash);

        public virtual byte[] GetBytes(string stringToHash)
        {
            return Encoding.Unicode.GetBytes(stringToHash);
        }

        public virtual ulong Hash(ReadOnlySpan<byte> bytesToHash)
        {
            return Hash(Encoding.Unicode.GetString(bytesToHash));
        }

        public virtual HashState Begin()
        {
            return default;
        }

        public virtual void Absorb(ref HashState state, ReadOnlySpan<byte> bytesToHash)
        {
        }

        public virtual ulong Finish(HashState state, ReadOnlySpan<byte> bytesToHash)
        {
            return Hash(bytesToHash);
        }

        public static HashFactory GetHashType(HashType hashType)
        {
            return hashType switch
            {
                HashType.Bin => new Bin(),
                HashType.Vlt => new Vlt(),
                HashType.Vlt64 => new Vlt64(),
                HashType.VltBin => VltHex.FromBin(),
                HashType.VltVlt => VltHex.FromVlt(),
                _ => throw new NotImplementedException(),
            };
        }
    }
}
