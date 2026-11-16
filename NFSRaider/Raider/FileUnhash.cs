using NFSRaider.Enums;
using NFSRaider.Hash;
using NFSRaider.Helpers;
using NFSRaider.Keys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace NFSRaider.Raider
{
    public class FileUnhash
    {
        private IRaiderSender Sender { get; }
        private HashFactory HashFactory { get; }
        private string FilePath { get; }
        private Endianness UnhashingEndianness { get; }
        private BuildKeys BuildKeys { get; }
        private long StartOffset { get; }
        private long EndOffset { get; }
        private int ReadCount { get; }
        private int SkipCount { get; }

        public FileUnhash(IRaiderSender sender, HashFactory hashFactory, string filePath, Endianness unhashingEndianness, BuildKeys buildKeys,
            long startOffset, long endOffset, int readCount, int skipCount)
        {
            Sender = sender;
            HashFactory = hashFactory;
            FilePath = filePath;
            UnhashingEndianness = unhashingEndianness;
            BuildKeys = buildKeys;
            StartOffset = startOffset;
            EndOffset = endOffset;
            ReadCount = readCount;
            SkipCount = skipCount;
        }

        public void UnhashFromFile(List<RaiderResult> results, CancellationToken cancellationToken = default)
        {
            var arrayFromFile = ReadHashes();
            var arrayFromFileReversed = arrayFromFile.Select(h => Hashes.Reverse(h, HashFactory.IsHash64));
            IEnumerable<ulong> hashes;

            switch (UnhashingEndianness)
            {
                case Endianness.BigEndian:
                    hashes = arrayFromFileReversed;
                    break;
                case Endianness.LittleEndian:
                    hashes = arrayFromFile;
                    break;
                case Endianness.Both:
                    hashes = arrayFromFile.Concat(arrayFromFileReversed);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(UnhashingEndianness), UnhashingEndianness, "Invalid endianness.");
            }

            var targets = hashes.ToHashSet();
            Sender.GenericMessageBoxDuringBruteForce("Info", $"{targets.Count} unique hashes identified");

            var allKeys = new Dictionary<ulong, List<string>>();
            var unresolvedKeys = new Dictionary<ulong, List<RaiderResult>>();
            var completed = false;

            try
            {
                BuildKeys.GetKeyValue(targets, allKeys, unresolvedKeys, cancellationToken: cancellationToken);
                completed = true;
            }
            finally
            {
                BuildKeys.AddResults(results, hashes, allKeys, unresolvedKeys, HashFactory.HashType, completed);
            }
        }

        private ulong[] ReadHashes()
        {
            var readCount = (long)Math.Max(1, ReadCount);

            return FileRead.ReadFile(FilePath, StartOffset, EndOffset, HashFactory.IsHash64)
                .Where((_, index) => index % (readCount + SkipCount) < readCount)
                .ToArray();
        }
    }
}
