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
        private string TxtStartOffset { get; }
        private string TxtEndOffset { get; }
        private string TxtReadHashes { get; }
        private string TxtSkipHashes { get; }

        public FileUnhash(IRaiderSender sender, HashFactory hashFactory, string filePath, Endianness unhashingEndianness, BuildKeys buildKeys,
            string txtStartOffset, string txtEndOffset, string txtReadHashes, string txtSkipHashes)
        {
            Sender = sender;
            HashFactory = hashFactory;
            FilePath = filePath;
            UnhashingEndianness = unhashingEndianness;
            BuildKeys = buildKeys;
            TxtStartOffset = txtStartOffset;
            TxtEndOffset = txtEndOffset;
            TxtReadHashes = txtReadHashes;
            TxtSkipHashes = txtSkipHashes;
        }

        public void UnhashFromFile(List<RaiderResult> results, CancellationToken cancellationToken = default)
        {
            var arrayFromFile = ReadHashes();
            var arrayFromFileReversed = arrayFromFile.Select(h => Hashes.Reverse(h, HashFactory.IsHash64));
            IEnumerable<ulong> hashes;

            switch (UnhashingEndianness)
            {
                case Endianness.BigEndian:
                    hashes = arrayFromFile;
                    break;
                case Endianness.LittleEndian:
                    hashes = arrayFromFileReversed;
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
            var unresolvedKeys = new Dictionary<ulong, List<(string Value, string KnownStart)>>();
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
            var startOffset = Numeric.ParseOffset(TxtStartOffset);
            var endOffset = Numeric.ParseOffset(TxtEndOffset);
            var readHashes = Convert.ToInt32(TxtReadHashes);
            var skipHashes = Convert.ToInt32(TxtSkipHashes);

            var arrayFromFile = FileRead.ReadFile(FilePath, startOffset, endOffset, HashFactory.IsHash64);
            var arrayFromFileWithHashesSkipped = new List<ulong>();

            var countHashesRead = 1;

            for (int i = 0; i < arrayFromFile.Length; i++)
            {
                arrayFromFileWithHashesSkipped.Add(arrayFromFile[i]);

                if (countHashesRead >= readHashes)
                {
                    i += skipHashes;
                    countHashesRead = 1;
                }
                else
                    countHashesRead++;
            }

            return arrayFromFileWithHashesSkipped.ToArray();
        }
    }
}
