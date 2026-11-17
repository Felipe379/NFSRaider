using NFSRaider.Enums;
using NFSRaider.Hash;
using NFSRaider.Helpers;
using NFSRaider.Keys;
using NFSRaider.Raider.Model;
using System;
using System.Collections.Generic;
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
        private IReadOnlyList<FileLayoutField> Layout { get; }
        private bool RemoveDuplicates { get; }
        private Game? GameFilter { get; }

        public FileUnhash(IRaiderSender sender, HashFactory hashFactory, string filePath, Endianness unhashingEndianness, BuildKeys buildKeys,
            long startOffset, long endOffset, IReadOnlyList<FileLayoutField> layout, bool removeDuplicates, Game? gameFilter = null)
        {
            Sender = sender;
            HashFactory = hashFactory;
            FilePath = filePath;
            UnhashingEndianness = unhashingEndianness;
            BuildKeys = buildKeys;
            StartOffset = startOffset;
            EndOffset = endOffset;
            Layout = layout;
            RemoveDuplicates = removeDuplicates;
            GameFilter = gameFilter;
        }

        public void UnhashFromFile(List<RaiderResult> results, CancellationToken cancellationToken = default)
        {
            var arrayFromFile = FileRead.ReadFile(FilePath, StartOffset, EndOffset, HashFactory.IsHash64, Layout, cancellationToken);

            if (arrayFromFile.Length == 0)
            {
                Sender.GenericMessageBoxDuringBruteForce("Info", "No hashes were read: the layout record doesn't fit between the start and end offsets.");
                return;
            }

            ulong[] hashes;

            switch (UnhashingEndianness)
            {
                case Endianness.BigEndian:
                    hashes = arrayFromFile;
                    for (var i = 0; i < hashes.Length; ++i)
                        hashes[i] = Hashes.Reverse(hashes[i], HashFactory.IsHash64);
                    break;
                case Endianness.LittleEndian:
                    hashes = arrayFromFile;
                    break;
                case Endianness.Both:
                    hashes = new ulong[2 * arrayFromFile.Length];
                    arrayFromFile.CopyTo(hashes, 0);
                    for (var i = 0; i < arrayFromFile.Length; ++i)
                        hashes[arrayFromFile.Length + i] = Hashes.Reverse(arrayFromFile[i], HashFactory.IsHash64);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(UnhashingEndianness), UnhashingEndianness, "Invalid endianness.");
            }

            HashSet<ulong> targets;

            if (RemoveDuplicates)
            {
                targets = new HashSet<ulong>(hashes.Length);
                var written = 0;

                foreach (var hash in hashes)
                {
                    if (targets.Add(hash))
                        hashes[written++] = hash;
                }

                Array.Resize(ref hashes, written);
            }
            else
            {
                targets = new HashSet<ulong>(hashes);
            }

            Sender.GenericMessageBoxDuringBruteForce("Info", $"{targets.Count} unique hashes identified");

            var allKeys = new Dictionary<ulong, List<string>>();
            var unresolvedKeys = new Dictionary<ulong, List<RaiderResult>>();
            var completed = false;

            try
            {
                BuildKeys.GetKeyValue(targets, allKeys, unresolvedKeys, GameFilter, cancellationToken);
                completed = true;
            }
            finally
            {
                BuildKeys.AddResults(results, hashes, allKeys, unresolvedKeys, HashFactory.HashType, completed);
            }
        }
    }
}
