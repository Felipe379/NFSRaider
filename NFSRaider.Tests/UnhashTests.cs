using NFSRaider.Case;
using NFSRaider.Enums;
using NFSRaider.Hash;
using NFSRaider.Raider;
using NFSRaider.Raider.Model;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace NFSRaider.Tests
{
    public class UnhashTests
    {
        private static readonly object[][] Scenarios =
        {
            new object[] { GenerateOption.WithoutRepetition, "", "car,part,lod,a", "_", "", 1, 3 },
            new object[] { GenerateOption.WithoutRepetition, "", "car,part,lod", "_,", "", 2, 3 },
            new object[] { GenerateOption.WithoutRepetition, "", "a,b", "_,", "", 1, 3 },
            new object[] { GenerateOption.WithRepetition, "CAR_,", "Bb,CA,x", ",_", ",_A,_B", 1, 2 },
            new object[] { GenerateOption.WithRepetition, "MW_", "SPOILER,HOOD,WHEEL_FRONT,X", "_,", "_LOD0,_TEXTURE_NAME", 1, 3 },
            new object[] { GenerateOption.WithoutRepetition, "PREFIX_LONG_", "ENGINE_SOUND,TURBO,a,BB", "_", ",_SUFFIX", 1, 3 },
            new object[] { GenerateOption.WithRepetition, "ABCDEFGHIJK,ABCDEFGHIJKLMNOPQRSTUVW", "a,bb,ccc", "", ",XY", 1, 3 },
            new object[] { GenerateOption.WithRepetition, "", "é,ç,€,a", ",-", "", 1, 3 },
            new object[] { GenerateOption.WithoutRepetition, "P_,", "a,bb,ccc", "_,", ",_A,_BB,_CCC,_DDDD,_E,_F,_G,_SUFFIX_LONGER_THAN_24_BYTES", 1, 3 },
        };

        public static IEnumerable<object[]> InstancesToFindAllBruteforceCandidates => Enum.GetValues(typeof(HashType))
            .Cast<HashType>()
            .SelectMany(hashType => (hashType is HashType.Vlt or HashType.Vlt64 ? new[] { false, true } : new[] { false })
                .SelectMany(useSimd => new[] { false, true }
                    .SelectMany(mixSeparators => Scenarios
                        .Where(scenario => !mixSeparators || ((string)scenario[3]).Contains(','))
                        .Select(scenario => new object[] { hashType, useSimd, mixSeparators }.Concat(scenario).ToArray()))));

        public static IEnumerable<object[]> InstancesToGenerateSpecialVariations => new List<object[]>
        {
            new object[] { "<Ab>", new[] { "Ab", "AB", "ab" }, new[] { "aB" } },
            new object[] { "[abc]", new[] { "a", "b", "c", "ab", "bc", "abc" }, new[] { "ac", "cb" } },
            new object[] { "<[ab]>", new[] { "a", "b", "ab", "A", "B", "AB" }, new[] { "aB", "Ab" } },
            new object[] { "[<ab>]", new[] { "a", "b", "ab", "A", "B", "AB" }, new[] { "aB", "Ab" } },
            new object[] { "{a;b;[1-2-1]}", new[] { "a", "b", "aa", "ab", "ba", "bb" }, new[] { "aaa" } },
            new object[] { "{a;b;[2-2-0]}", new[] { "ab", "ba" }, new[] { "a", "aa", "bb" } },
            new object[] { "{a;b;[1-3-0]}", new[] { "a", "b", "ab", "ba" }, new[] { "aa", "bb", "aba", "baa" } },
        };

        public static IEnumerable<object[]> InstancesToIgnoreInvalidVariations => new List<object[]>
        {
            new object[] { "{a;b;[0-1-0]}" },
            new object[] { "{a;b;[2-1-0]}" },
            new object[] { "{a;b;[1-2-2]}" },
            new object[] { "{a;b}" },
            new object[] { "<>" },
            new object[] { "[]" },
        };

        public static IEnumerable<object[]> InstancesToFindKnownGameHashes => new List<object[]>
        {
            new object[] { HashType.Bin, GenerateOption.WithoutRepetition, "ARC_", "GENLIGHT,01,DEINSTANCE,CONCRETE", "_", "_A1,_A2", 3, 3,
                new[] { "ARC_GENLIGHT_01_DEINSTANCE_A1", "ARC_GENLIGHT_01_DEINSTANCE_A2" }, new[] { 0x7394C1D4UL, 0x7394C1D5UL } },
            new object[] { HashType.Bin, GenerateOption.WithoutRepetition, @"REPLAY\\JUL16\\", "T42,ORANGE,F1LM,BLUE", "", ".BIN", 3, 3,
                new[] { @"REPLAY\JUL16\T42ORANGEF1LM.BIN" }, new[] { 0xB58FEC03UL } },
            new object[] { HashType.Bin, GenerateOption.WithoutRepetition, "", "ZOOM,IN,OUT", "", "", 2, 2,
                new[] { "ZOOMIN" }, new[] { 0x8AB83EDBUL } },
            new object[] { HashType.Vlt, GenerateOption.WithoutRepetition, "kenji_", "player,pass,boss,left,right,canyon", "_", "_asm07,_asm09", 4, 4,
                new[] { "kenji_player_pass_boss_left_asm07", "kenji_player_pass_boss_right_asm09" }, new[] { 0x8C08DEC8UL, 0x6CADD214UL } },
            new object[] { HashType.Vlt, GenerateOption.WithRepetition, "", "bodykit,stock,corvettec6,custom", "_", "", 1, 3,
                new[] { "bodykit_stock_corvettec6" }, new[] { 0xFF5C680AUL } },
            new object[] { HashType.Vlt64, GenerateOption.WithoutRepetition, "", "Rank,Players,By,Cash,Havoc,For,911", "", "", 3, 4,
                new[] { "HavocFor911", "RankPlayersByCash" }, new[] { 0x917A09E4CC6395D2UL, 0xBF7AEE52DA5ECABDUL } },
        };

        public static IEnumerable<object[]> InstancesToHandleEndianness => new[] { HashType.Bin, HashType.Vlt64 }
            .SelectMany(hashType => new List<object[]>
            {
                new object[] { hashType, Endianness.BigEndian, false, true },
                new object[] { hashType, Endianness.BigEndian, true, false },
                new object[] { hashType, Endianness.LittleEndian, true, true },
                new object[] { hashType, Endianness.LittleEndian, false, false },
                new object[] { hashType, Endianness.Both, false, true },
                new object[] { hashType, Endianness.Both, true, true },
            });

        [Theory]
        [MemberData(nameof(InstancesToFindAllBruteforceCandidates))]
        public void ShouldFindAllBruteforceCandidates(HashType hashType, bool useSimd, bool mixSeparators, GenerateOption generateOption, string prefixes, string words, string separators, string suffixes, int minVariations, int maxVariations)
        {
            var withRepetition = generateOption == GenerateOption.WithRepetition;
            var candidates = CandidateGenerator.Generate(prefixes.Split(','), words.Split(','), separators.Split(','), suffixes.Split(','), minVariations, maxVariations, withRepetition, mixSeparators).ToList();
            var candidatesSet = candidates.ToHashSet();
            var nearMisses = CandidateGenerator.Generate(prefixes.Split(','), words.Split(','), separators.Split(','), suffixes.Split(','), Math.Max(1, minVariations - 1), maxVariations + 1, true, true)
                .Concat(CandidateGenerator.Generate(new[] { "" }, words.Split(','), separators.Split(','), new[] { "" }, minVariations, maxVariations, true, true))
                .Where(c => !candidatesSet.Contains(c))
                .Distinct()
                .ToList();
            var invalidHashes = hashType == HashType.Vlt64 ? new[] { 0UL, ulong.MaxValue } : new[] { 0UL, uint.MaxValue };

            Assert.NotEmpty(nearMisses);

            var targets = candidates
                .Concat(nearMisses)
                .Select(value => ReferenceHashes.Hash(hashType, value))
                .Concat(invalidHashes)
                .ToHashSet();

            var expected = candidates
                .Select(value => (Hash: ReferenceHashes.Hash(hashType, value), Value: value))
                .Where(c => targets.Contains(c.Hash))
                .Distinct()
                .OrderBy(c => c.Hash)
                .ThenBy(c => c.Value, StringComparer.Ordinal)
                .ToList();

            var sender = Run(hashType, generateOption, Endianness.BigEndian, prefixes, suffixes, words, separators, minVariations, maxVariations, FormatTargets(hashType, targets), useSimd, mixSeparators);

            var actual = sender.Results
                .Select(r => (r.Hash, r.Value))
                .Distinct()
                .OrderBy(c => c.Hash)
                .ThenBy(c => c.Value, StringComparer.Ordinal)
                .ToList();

            Assert.Equal(expected, actual);
            Assert.Contains(sender.Messages, m => m.Text == $"{targets.Count} unique hashes identified");
            Assert.True(sender.Progress.Total > 0);
            Assert.Equal(sender.Progress.Total, (double)sender.Progress.Tested);
            Assert.All(sender.Results, r =>
            {
                Assert.Equal(HashStatus.Known, r.Status);
                Assert.Equal(hashType == HashType.Vlt64, r.IsHash64);
            });
        }

        [Theory]
        [MemberData(nameof(InstancesToFindKnownGameHashes))]
        public void ShouldFindKnownGameHashes(HashType hashType, GenerateOption generateOption, string prefixes, string words, string separators, string suffixes, int minVariations, int maxVariations, string[] expectedValues, ulong[] expectedHashes)
        {
            var sender = Run(hashType, generateOption, Endianness.BigEndian, prefixes, suffixes, words, separators, minVariations, maxVariations, FormatTargets(hashType, expectedHashes));

            var expected = expectedHashes.Zip(expectedValues).OrderBy(c => c.First).ToList();
            var actual = sender.Results.Select(r => (r.Hash, r.Value)).Distinct().OrderBy(c => c.Hash).ToList();

            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData(GenerateOption.WithRepetition, "", "a,b", "_", "", 1, 10, 1, false)]
        [InlineData(GenerateOption.WithoutRepetition, "", "a,b,c,d,e,f", ",_", "", 1, 6, 1, false)]
        [InlineData(GenerateOption.WithRepetition, "P_,", "a,b,c,d,e,f,g,h,i,j,k,l", ",_", ",_S", 1, 4, 2, false)]
        [InlineData(GenerateOption.WithoutRepetition, "", "a,b,c,d,e", ",_,-", "", 1, 5, 1, true)]
        [InlineData(GenerateOption.WithRepetition, "P_,", "a,b,c,d,e,f", ",_", ",_S", 1, 4, 2, true)]
        public void ShouldHashEveryCandidateExactlyOnce(GenerateOption generateOption, string prefixes, string words, string separators, string suffixes, int minVariations, int maxVariations, int processorCount, bool mixSeparators)
        {
            var withRepetition = generateOption == GenerateOption.WithRepetition;
            var expected = Enumerable.Range(minVariations, maxVariations - minVariations + 1)
                .SelectMany(count => CandidateGenerator.Generate(prefixes.Split(','), words.Split(','), separators.Split(',').Take(count == 1 ? 1 : int.MaxValue).ToArray(), suffixes.Split(','), count, count, withRepetition, mixSeparators))
                .OrderBy(c => c, StringComparer.Ordinal)
                .ToList();

            var hashFactory = new RecordingHashFactory();
            var unhash = CreateUnhash(new FakeRaiderSender(), hashFactory, generateOption, Endianness.BigEndian, FormatTargets(HashType.Bin, new[] { 0x12345678UL }), prefixes, suffixes, words, separators, minVariations, maxVariations, processorCount, mixSeparators: mixSeparators);
            unhash.Raid(CancellationToken.None);

            var actual = hashFactory.HashedValues.OrderBy(c => c, StringComparer.Ordinal).ToList();

            Assert.Equal(expected.Count, actual.Count);
            Assert.Equal(expected, actual);
            Assert.InRange(hashFactory.MaxRunning, 1, processorCount);
        }

        [Theory]
        [MemberData(nameof(InstancesToGenerateSpecialVariations))]
        public void ShouldGenerateSpecialVariations(string variations, string[] expectedValues, string[] unexpectedValues)
        {
            var targets = expectedValues
                .Concat(unexpectedValues)
                .Append(variations)
                .Select(value => ReferenceHashes.Hash(HashType.Vlt, value));

            var sender = Run(HashType.Vlt, GenerateOption.WithoutRepetition, Endianness.BigEndian, "", "", variations, "", 1, 1, FormatTargets(HashType.Vlt, targets));

            var expected = expectedValues.OrderBy(v => v, StringComparer.Ordinal);
            var actual = sender.Results.Select(r => r.Value).Distinct().OrderBy(v => v, StringComparer.Ordinal);

            Assert.Equal(expected, actual);
        }

        [Theory]
        [MemberData(nameof(InstancesToIgnoreInvalidVariations))]
        public void ShouldIgnoreInvalidVariations(string variations)
        {
            var targets = new[] { "a", "b", "ab", "ba", variations }.Select(value => ReferenceHashes.Hash(HashType.Vlt, value));

            var sender = Run(HashType.Vlt, GenerateOption.WithoutRepetition, Endianness.BigEndian, "", "", variations, "", 1, 2, FormatTargets(HashType.Vlt, targets));

            Assert.Empty(sender.Results);
            Assert.Contains(sender.Messages, m => m.Text.StartsWith("No groups found to generate variations!"));
        }

        [Fact]
        public void ShouldIgnoreGroupWithoutWords()
        {
            var targets = new[] { "", "[1-2-0]", "{[1-2-0]}" }.Select(value => ReferenceHashes.Hash(HashType.Vlt, value));

            var sender = Run(HashType.Vlt, GenerateOption.WithoutRepetition, Endianness.BigEndian, "", "", "{[1-2-0]}", "", 1, 2, FormatTargets(HashType.Vlt, targets));

            Assert.Empty(sender.Results);
        }

        [Theory]
        [MemberData(nameof(InstancesToHandleEndianness))]
        public void ShouldHandleEndianness(HashType hashType, Endianness endianness, bool isTargetReversed, bool shouldFind)
        {
            var target = ReferenceHashes.Hash(hashType, "ab");
            var reversedTarget = hashType == HashType.Vlt64
                ? BinaryPrimitives.ReverseEndianness(target)
                : BinaryPrimitives.ReverseEndianness((uint)target);

            var sender = Run(hashType, GenerateOption.WithRepetition, endianness, "", "", "a,b", "", 2, 2, FormatTargets(hashType, new[] { isTargetReversed ? reversedTarget : target }));

            Assert.Equal(shouldFind, sender.Results.Any(r => r.Hash == target && r.Value == "ab"));
        }

        [Theory]
        [InlineData(HashType.Bin)]
        [InlineData(HashType.Vlt)]
        [InlineData(HashType.Vlt64)]
        [InlineData(HashType.VltBin)]
        [InlineData(HashType.VltVlt)]
        public void ShouldFindEmptyStringHash(HashType hashType)
        {
            var target = ReferenceHashes.Hash(hashType, "");

            var sender = Run(hashType, GenerateOption.WithRepetition, Endianness.BigEndian, "", "", "", "", 1, 1, FormatTargets(hashType, new[] { target }));

            Assert.Equal(new[] { (target, "") }, sender.Results.Select(r => (r.Hash, r.Value)).Distinct());
        }

        [Fact]
        public void ShouldNotDuplicateSingleWordCandidatesForEachSeparator()
        {
            var target = ReferenceHashes.Hash(HashType.Bin, "CAR_HOOD_LOD0");

            var sender = Run(HashType.Bin, GenerateOption.WithRepetition, Endianness.BigEndian, "CAR_,TRUCK_", ",_LOD0", "SPOILER,HOOD,X", ",_,-", 1, 1, FormatTargets(HashType.Bin, new[] { target }));

            Assert.Single(sender.Results);
            Assert.Equal("CAR_HOOD_LOD0", sender.Results[0].Value);
        }

        [Fact]
        public void ShouldGenerateTheSeparatorOfEachJunctionWhenMixingSeparators()
        {
            var expected = new[] { "MIRRORSIDEGLASS", "MIRROR_SIDEGLASS", "MIRRORSIDE_GLASS", "MIRROR_SIDE_GLASS" };

            var actual = CandidateGenerator.Generate(new[] { "" }, new[] { "MIRROR", "SIDE", "GLASS" }, new[] { "", "_" }, new[] { "" }, 3, 3, false, true)
                .Where(c => c.Replace("_", "") == "MIRRORSIDEGLASS");

            Assert.Equal(expected.OrderBy(c => c, StringComparer.Ordinal), actual.OrderBy(c => c, StringComparer.Ordinal));
        }

        [Fact]
        public async Task ShouldDeliverSameResultsWhenTimerUpdatesDuringBruteforce()
        {
            var words = "a,b,c,d,e,f,g,h,i,j,k,l";
            var candidates = CandidateGenerator.Generate(new[] { "" }, words.Split(','), new[] { "", "_" }, new[] { "" }, 1, 4, true).ToList();
            var targets = FormatTargets(HashType.Bin, candidates.Where((_, index) => index % 3 == 0).Select(value => ReferenceHashes.Hash(HashType.Bin, value)).ToHashSet());

            var expected = Run(HashType.Bin, GenerateOption.WithRepetition, Endianness.BigEndian, "", "", words, ",_", 1, 4, targets).Results
                .Select(r => (r.Hash, r.Value))
                .OrderBy(c => c.Hash)
                .ThenBy(c => c.Value, StringComparer.Ordinal)
                .ToList();

            var sender = new FakeRaiderSender();
            var unhash = CreateUnhash(sender, HashFactory.GetHashType(HashType.Bin), GenerateOption.WithRepetition, Endianness.BigEndian, targets, "", "", words, ",_", 1, 4);

            using var cancellationTokenSource = new CancellationTokenSource();
            var timer = Task.Run(() =>
            {
                while (!cancellationTokenSource.IsCancellationRequested)
                {
                    unhash.UpdateTimeElapsed(null, null);
                }
            });

            unhash.Raid(CancellationToken.None);
            cancellationTokenSource.Cancel();
            await timer;

            var actual = sender.Results
                .Select(r => (r.Hash, r.Value))
                .OrderBy(c => c.Hash)
                .ThenBy(c => c.Value, StringComparer.Ordinal)
                .ToList();

            Assert.Equal(expected, actual);
        }

        [Fact]
        public void ShouldDeliverResultsFoundBeforeCancellation()
        {
            using var cancellationTokenSource = new CancellationTokenSource();
            var sender = new FakeRaiderSender();
            var unhash = CreateUnhash(sender, new CancellingHashFactory(cancellationTokenSource, "ab"), GenerateOption.WithRepetition, Endianness.BigEndian,
                FormatTargets(HashType.Bin, new[] { ReferenceHashes.Hash(HashType.Bin, "a") }), "", "", "a,b", "", 1, 3, 1);

            Assert.ThrowsAny<OperationCanceledException>(() => unhash.Raid(cancellationTokenSource.Token));
            Assert.Contains(sender.Results, r => r.Value == "a");
        }

        private static FakeRaiderSender Run(HashType hashType, GenerateOption generateOption, Endianness endianness, string prefixes, string suffixes, string variations, string separators, int minVariations, int maxVariations, string targets, bool useSimd = false, bool mixSeparators = false)
        {
            var sender = new FakeRaiderSender();
            var unhash = CreateUnhash(sender, HashFactory.GetHashType(hashType), generateOption, endianness, targets, prefixes, suffixes, variations, separators, minVariations, maxVariations, useSimd: useSimd, mixSeparators: mixSeparators);

            unhash.Raid(CancellationToken.None);

            return sender;
        }

        private static Unhash CreateUnhash(FakeRaiderSender sender, HashFactory hashFactory, GenerateOption generateOption, Endianness endianness, string targets, string prefixes, string suffixes, string variations, string separators, int minVariations, int maxVariations, int processorCount = 0, bool useSimd = false, bool mixSeparators = false)
        {
            return new Unhash(sender, hashFactory, CaseFactory.GetCaseType(CaseOptions.None), new UnhashOptions
            {
                GenerateOption = generateOption,
                Endianness = endianness,
                Hashes = targets,
                NumericBase = 16,
                TryBruteForce = true,
                Prefixes = prefixes,
                Suffixes = suffixes,
                Variations = variations,
                WordsBetweenVariations = separators,
                MixSeparators = mixSeparators,
                MinVariations = minVariations,
                MaxVariations = maxVariations,
                ProcessorCount = processorCount > 0 ? processorCount : Environment.ProcessorCount,
                UseSimd = useSimd,
            });
        }

        private static string FormatTargets(HashType hashType, IEnumerable<ulong> targets)
        {
            var format = hashType == HashType.Vlt64 ? "x16" : "x8";

            return string.Join(Environment.NewLine, targets.Select(target => "0x" + target.ToString(format)));
        }
    }
}
