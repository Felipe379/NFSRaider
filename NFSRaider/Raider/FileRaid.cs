using NFSRaider.Case;
using NFSRaider.Consts;
using NFSRaider.Enums;
using NFSRaider.Hash;
using NFSRaider.Helpers;
using NFSRaider.Keys;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;

namespace NFSRaider.Raider
{
    public static class FileRaid
    {
        public static ulong[] Open(string txtStartOffset, string txtEndOffset, string txtReadHashes, string txtSkipHashes, string filePath, bool isHash64)
        {
            var startOffset = Convert.ToInt64(txtStartOffset);
            var endOffset = Convert.ToInt64(txtEndOffset);
            var readHashes = Convert.ToInt32(txtReadHashes);
            var skipHashes = Convert.ToInt32(txtSkipHashes);

            var arrayFromFile = FileRead.ReadFile(filePath, startOffset, endOffset, isHash64);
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

        public static string[] Open(string filePath)
        {
            var listString = new List<string>();

            using (var fileStream = System.IO.File.OpenRead(filePath))
            using (var streamReader = new StreamReader(fileStream, Encoding.UTF8, true))
            {
                var line = string.Empty;

                while ((line = streamReader.ReadLine()) != null)
                {
                    listString.Add(line);
                }
            }

            return listString.ToArray();
        }

        public static int CountUniqueHashes(Endianness unhashingEndianness, bool isHash64, ulong[] arrayFromFile)
        {
            if (unhashingEndianness == Endianness.Both)
                return arrayFromFile.Concat(arrayFromFile.Select(h => Hashes.Reverse(h, isHash64))).Distinct().Count();

            return arrayFromFile.Distinct().Count();
        }

        public static List<RaiderResult> UnhashFromFile(Endianness unhashingEndianness, HashFactory hashFactory, ulong[] arrayFromFile, BuildKeys buildKeys, CancellationToken cancellationToken = default)
        {
            var allKeys = buildKeys.GetKeyValue(cancellationToken: cancellationToken);
            var listBox = new List<RaiderResult>();
            var isKnown = false;

            void AddResult(ulong hash)
            {
                if (allKeys.TryGetValue(hash, out var result))
                {
                    isKnown = true;
                }
                else
                {
                    result = RaiderConsts.HashUnknown;
                    isKnown = false;
                }

                listBox.Add(new RaiderResult() { Hash = hash, Value = result, IsKnown = isKnown, IsHash64 = hashFactory.IsHash64 });
            }

            var arrayFromFileReversed = arrayFromFile.Select(h => Hashes.Reverse(h, hashFactory.IsHash64));
            IEnumerable<ulong> hashes;

            switch (unhashingEndianness)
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
                    throw new ArgumentOutOfRangeException(nameof(unhashingEndianness), unhashingEndianness, "Invalid endianness.");
            }

            foreach (var hash in hashes)
            {
                AddResult(hash);
            }

            return listBox;
        }

        public static void HashFromFile(HashFactory hashFactory, string[] arrayFromFile, List<RaiderResult> results, CancellationToken cancellationToken = default)
        {
            foreach (var hashString in arrayFromFile)
            {
                cancellationToken.ThrowIfCancellationRequested();
                results.Add(new RaiderResult() { Hash = hashFactory.Hash(hashString), Value = hashString, IsKnown = true, IsHash64 = hashFactory.IsHash64 });
            }
        }
    }
}
