using NFSRaider.Enums;
using NFSRaider.Hash;
using System;
using System.Collections.Concurrent;
using System.Threading;

namespace NFSRaider.Tests
{
    public class RecordingHashFactory : HashFactory
    {
        private HashFactory HashFactory { get; } = GetHashType(HashType.Bin);
        private TimeSpan Delay { get; }
        private int _running;
        private int _maxRunning;

        public RecordingHashFactory(TimeSpan delay = default)
        {
            Delay = delay;
        }

        public ConcurrentQueue<string> HashedValues { get; } = new ConcurrentQueue<string>();

        public int MaxRunning => _maxRunning;

        public override bool IsHash64 => HashFactory.IsHash64;

        public override HashType HashType => HashFactory.HashType;

        public override ulong Hash(string stringToHash)
        {
            var running = Interlocked.Increment(ref _running);
            int max;

            while (running > (max = _maxRunning) && Interlocked.CompareExchange(ref _maxRunning, running, max) != max)
            {
            }

            HashedValues.Enqueue(stringToHash);

            if (Delay > TimeSpan.Zero)
                Thread.Sleep(Delay);

            Interlocked.Decrement(ref _running);

            return HashFactory.Hash(stringToHash);
        }
    }
}
