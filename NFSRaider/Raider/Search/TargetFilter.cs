using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace NFSRaider.Raider.Search
{
    public class TargetFilter
    {
        private const int BitsLog2 = 22;
        private const ulong Mask = (1UL << BitsLog2) - 1;

        private ulong[] Bits { get; } = new ulong[(1 << BitsLog2) / 64];
        private HashSet<ulong> Hashes { get; }

        public TargetFilter(HashSet<ulong> hashes)
        {
            Hashes = hashes;

            foreach (var hash in hashes)
            {
                var index = Index(hash);
                Bits[index >> 6] |= 1UL << (int)(index & 63);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(ulong hash)
        {
            var index = Index(hash);
            return (Bits[index >> 6] & (1UL << (int)(index & 63))) != 0 && Hashes.Contains(hash);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static ulong Index(ulong hash)
        {
            return (hash ^ (hash >> 32)) & Mask;
        }
    }
}
