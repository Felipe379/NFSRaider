using NFSRaider.Enums;
using NFSRaider.Hash;
using System.Collections.Concurrent;

namespace NFSRaiderTests
{
    public class RecordingHashFactory : HashFactory
    {
        private HashFactory HashFactory { get; } = GetHashType(HashType.Bin);

        public ConcurrentQueue<string> HashedValues { get; } = new ConcurrentQueue<string>();

        public override bool IsHash64 => HashFactory.IsHash64;

        public override HashType HashType => HashFactory.HashType;

        public override ulong Hash(string stringToHash)
        {
            HashedValues.Enqueue(stringToHash);

            return HashFactory.Hash(stringToHash);
        }
    }
}
