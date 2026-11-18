using NFSRaider.Enums;
using NFSRaider.Hash;
using System.Threading;

namespace NFSRaider.Tests
{
    public class CancellingHashFactory : HashFactory
    {
        private HashFactory HashFactory { get; } = GetHashType(HashType.Bin);
        private CancellationTokenSource CancellationTokenSource { get; }
        private string CancelWhenHashing { get; }

        public CancellingHashFactory(CancellationTokenSource cancellationTokenSource, string cancelWhenHashing)
        {
            CancellationTokenSource = cancellationTokenSource;
            CancelWhenHashing = cancelWhenHashing;
        }

        public override bool IsHash64 => HashFactory.IsHash64;

        public override HashType HashType => HashFactory.HashType;

        public override ulong Hash(string stringToHash)
        {
            if (stringToHash == CancelWhenHashing)
                CancellationTokenSource.Cancel();

            return HashFactory.Hash(stringToHash);
        }
    }
}
