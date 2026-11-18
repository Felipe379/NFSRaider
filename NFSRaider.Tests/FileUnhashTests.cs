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
        [Theory]
        [InlineData(true, new[] { 1UL, 2UL, 3UL })]
        [InlineData(false, new[] { 1UL, 2UL, 1UL, 3UL, 2UL })]
        public void ShouldRemoveDuplicatedHashesOnlyWhenAsked(bool removeDuplicates, ulong[] expected)
        {
            var file = Path.GetTempFileName();

            try
            {
                File.WriteAllBytes(file, new uint[] { 1, 2, 1, 3, 2 }.SelectMany(i => BitConverter.GetBytes(i)).ToArray());

                var results = new List<RaiderResult>();
                CreateFileUnhash(file, Endianness.LittleEndian, removeDuplicates).UnhashFromFile(results);

                Assert.Equal(expected, results.Select(r => r.Hash));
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
                CreateFileUnhash(file, endianness, true).UnhashFromFile(fromFile);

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

        [Fact]
        public void ShouldNotResolveWhenNoHashesAreRead()
        {
            var file = Path.GetTempFileName();

            try
            {
                File.WriteAllBytes(file, new byte[2]);

                var sender = new FakeRaiderSender();
                var results = new List<RaiderResult>();
                CreateFileUnhash(file, Endianness.LittleEndian, true, sender).UnhashFromFile(results);

                Assert.Empty(results);
                Assert.Equal(new[] { ("Info", "No hashes were read: the layout record doesn't fit between the start and end offsets.") }, sender.Messages);
            }
            finally
            {
                File.Delete(file);
            }
        }

        [Fact]
        public void ShouldUseGameFilterForKeyFiles()
        {
            var hashFactory = HashFactory.GetHashType(HashType.Bin);
            var key = "NOT_IN_ANY_KEY_FILE_game";
            var hash = hashFactory.Hash(key);
            var file = Path.GetTempFileName();

            try
            {
                File.WriteAllBytes(file, BitConverter.GetBytes((uint)hash));

                var fileKeysCache = new KeysCache();
                fileKeysCache.Store(new[] { key }, new List<RaiderResult>(), false, false, false, Game.Carbon);
                var buildKeys = new BuildKeys(hashFactory, CaseFactory.GetCaseType(CaseOptions.None), false, false, false, 1, fileKeysCache);
                var fromFile = new List<RaiderResult>();
                new FileUnhash(new FakeRaiderSender(), hashFactory, file, Endianness.LittleEndian, buildKeys, 0, 0, Array.Empty<FileLayoutField>(), true, Game.Carbon).UnhashFromFile(fromFile);

                var textKeysCache = new KeysCache();
                textKeysCache.Store(new[] { key }, new List<RaiderResult>(), false, true, false, Game.Carbon);
                var sender = new FakeRaiderSender();
                new Unhash(sender, hashFactory, CaseFactory.GetCaseType(CaseOptions.None), new UnhashOptions
                {
                    Endianness = Endianness.Both,
                    Hashes = "0x" + hash.ToString("x8"),
                    NumericBase = 16,
                    CheckUserKeys = true,
                    Prefixes = "",
                    Suffixes = "",
                    Variations = "",
                    WordsBetweenVariations = "",
                    ProcessorCount = 1,
                    GameFilter = Game.Carbon,
                }, textKeysCache).Raid(default);

                Assert.Contains(fromFile, r => r.Hash == hash && r.Value == key);
                Assert.Contains(sender.Results, r => r.Hash == hash && r.Value == key);
            }
            finally
            {
                File.Delete(file);
            }
        }

        private static FileUnhash CreateFileUnhash(string file, Endianness endianness, bool removeDuplicates, FakeRaiderSender sender = null)
        {
            var hashFactory = HashFactory.GetHashType(HashType.Bin);
            var buildKeys = new BuildKeys(hashFactory, CaseFactory.GetCaseType(CaseOptions.None), false, false, false, 1);

            return new FileUnhash(sender ?? new FakeRaiderSender(), hashFactory, file, endianness, buildKeys, 0, 0, Array.Empty<FileLayoutField>(), removeDuplicates);
        }
    }
}
