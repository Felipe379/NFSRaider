using NFSRaider;
using NFSRaider.Case;
using NFSRaider.Enums;
using NFSRaider.Hash;
using NFSRaider.Keys;
using NFSRaider.Raider;
using NFSRaider.Raider.Model;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Xunit;

namespace NFSRaiderTests
{
    public class FileUnhashTests
    {
        public static IEnumerable<object[]> InstancesToReadAndSkipHashesCorrectly => new List<object[]>
        {
            new object[] { 0L, 2, 1, new[] { 0UL, 1UL, 3UL, 4UL, 6UL, 7UL, 9UL } },
            new object[] { 0L, 1, 2, new[] { 0UL, 3UL, 6UL, 9UL } },
            new object[] { 0L, 0, 0, Enumerable.Range(0, 10).Select(i => (ulong)i).ToArray() },
            new object[] { 8L, 0, 0, Enumerable.Range(2, 8).Select(i => (ulong)i).ToArray() },
        };

        [Theory]
        [MemberData(nameof(InstancesToReadAndSkipHashesCorrectly))]
        public void ShouldReadAndSkipHashesCorrectly(long startOffset, int readHashes, int skipHashes, ulong[] expected)
        {
            var file = Path.GetTempFileName();

            try
            {
                File.WriteAllBytes(file, Enumerable.Range(0, 10).SelectMany(i => BitConverter.GetBytes((uint)i)).ToArray());

                var results = new List<RaiderResult>();
                CreateFileUnhash(file, Endianness.LittleEndian, startOffset, readHashes, skipHashes).UnhashFromFile(results);

                var actual = results.Select(r => r.Hash);

                Assert.Equal(expected, actual);
            }
            finally
            {
                File.Delete(file);
            }
        }

        [Theory]
        [InlineData(Endianness.BigEndian)]
        [InlineData(Endianness.LittleEndian)]
        public void ShouldResolveSameHashFromFileAndTextWithSameBytes(Endianness endianness)
        {
            var hash = ReferenceHashes.Hash(HashType.Bin, "ab");
            var bytes = new byte[4];

            if (endianness == Endianness.BigEndian)
                BinaryPrimitives.WriteUInt32BigEndian(bytes, (uint)hash);
            else
                BinaryPrimitives.WriteUInt32LittleEndian(bytes, (uint)hash);

            var file = Path.GetTempFileName();

            try
            {
                File.WriteAllBytes(file, bytes);

                var fromFile = new List<RaiderResult>();
                CreateFileUnhash(file, endianness, 0, 0, 0).UnhashFromFile(fromFile);

                var sender = new FakeRaiderSender();
                var unhash = new Unhash(sender, HashFactory.GetHashType(HashType.Bin), CaseFactory.GetCaseType(CaseOptions.None), new UnhashOptions
                {
                    GenerateOption = GenerateOption.WithRepetition,
                    Endianness = endianness,
                    Hashes = Convert.ToHexString(bytes),
                    NumericBase = 16,
                    TryBruteForce = true,
                    Prefixes = "",
                    Suffixes = "",
                    Variations = "a,b",
                    WordsBetweenVariations = "",
                    MinVariations = 2,
                    MaxVariations = 2,
                    ProcessorCount = 1,
                });
                unhash.Raid(default);

                Assert.Equal(new[] { hash }, fromFile.Select(r => r.Hash));
                Assert.Contains(sender.Results, r => r.Hash == hash && r.Value == "ab");
            }
            finally
            {
                File.Delete(file);
            }
        }

        private static FileUnhash CreateFileUnhash(string file, Endianness endianness, long startOffset, int readHashes, int skipHashes)
        {
            var hashFactory = HashFactory.GetHashType(HashType.Bin);
            var buildKeys = new BuildKeys(hashFactory, CaseFactory.GetCaseType(CaseOptions.None), false, false, false, 1);

            return new FileUnhash(new FakeRaiderSender(), hashFactory, file, endianness, buildKeys, startOffset, 0, readHashes, skipHashes);
        }
    }
}
