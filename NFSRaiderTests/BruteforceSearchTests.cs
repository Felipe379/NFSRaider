using NFSRaider.Enums;
using NFSRaider.Hash;
using NFSRaider.Raider;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Xunit;

namespace NFSRaiderTests
{
    public class BruteforceSearchTests
    {
        private static readonly object[][] Scenarios =
        {
            new object[] { true, "CAR_,", "a,bb,c", "_,", "_LOD,,_X", 1, 3 },
            new object[] { false, "P_", "a,b,c,d", "_", ",_S,_T", 1, 3 },
            new object[] { true, "", "x,y", "", "", 1, 4 },
            new object[] { true, "PREFIX_LONGER_THAN_24_BYTES_,X", "ab,c", "-", "_TAIL", 2, 3 },
        };

        public static IEnumerable<object[]> InstancesToFindSameCandidatesForEveryInversionDepth => new[] { -1, 0, 1, 2 }
            .SelectMany(tailDepth => Scenarios.Select(scenario => scenario.Append(tailDepth).ToArray()));

        [Theory]
        [MemberData(nameof(InstancesToFindSameCandidatesForEveryInversionDepth))]
        public void ShouldFindSameCandidatesForEveryInversionDepth(bool withRepetition, string prefixes, string words, string separators, string suffixes, int minVariations, int maxVariations, int tailDepth)
        {
            var separatorsList = separators.Split(',');
            var candidates = Enumerable.Range(minVariations, maxVariations - minVariations + 1)
                .SelectMany(count => CandidateGenerator.Generate(prefixes.Split(','), words.Split(','), separatorsList.Take(count == 1 ? 1 : int.MaxValue).ToArray(), suffixes.Split(','), count, count, withRepetition))
                .ToList();
            var targets = candidates
                .Where((_, index) => index % 5 == 0)
                .Select(value => ReferenceHashes.Hash(HashType.Bin, value))
                .Concat(new[] { 0x12345678UL, 0xDEADBEEFUL })
                .ToHashSet();
            var expected = candidates
                .Select(value => (Hash: ReferenceHashes.Hash(HashType.Bin, value), Value: value))
                .Where(c => targets.Contains(c.Hash))
                .Distinct()
                .OrderBy(c => c.Value, StringComparer.Ordinal)
                .ToList();

            var wordsCount = words.Split(',').Length;
            var budget = tailDepth switch
            {
                -1 => 1,
                0 => targets.Count * 2,
                _ => targets.Count * (int)Math.Pow(wordsCount, tailDepth),
            };

            var results = new ConcurrentBag<(ulong Hash, string Value)>();
            var search = new BruteforceSearch(HashFactory.GetHashType(HashType.Bin), targets, withRepetition, (hash, value) => results.Add((hash, value)),
                words.Split(','), prefixes.Split(','), suffixes.Split(','), minVariations, maxVariations, separatorsList.Length, budget);

            for (int count = minVariations; count <= maxVariations; count++)
            {
                search.Run(count, separatorsList.Take(count == 1 ? 1 : int.MaxValue).ToArray(), 2, CancellationToken.None);
            }

            var actual = results.Distinct().OrderBy(c => c.Value, StringComparer.Ordinal).ToList();

            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData(HashType.VltBin)]
        [InlineData(HashType.VltVlt)]
        public void ShouldFindOnlyOuterTargetsWhenSearchingInnerTargets(HashType hashType)
        {
            var innerHashType = hashType == HashType.VltBin ? HashType.Bin : HashType.Vlt;
            var candidates = CandidateGenerator.Generate(new[] { "CAR_", "" }, new[] { "a", "bb", "c" }, new[] { "_" }, new[] { "", "_LOD" }, 1, 3, true).Distinct().ToList();
            var found = candidates.Where((_, index) => index % 5 == 0).ToList();
            var innerOnly = candidates.Where((_, index) => index % 5 == 1).ToList();
            var targets = found.Select(value => ReferenceHashes.Hash(hashType, value)).ToHashSet();
            var innerTargets = found.Concat(innerOnly).Select(value => ReferenceHashes.Hash(innerHashType, value)).ToHashSet();
            var expected = found.OrderBy(c => c, StringComparer.Ordinal).ToList();

            var results = new ConcurrentBag<(ulong Hash, string Value)>();
            var search = new BruteforceSearch(HashFactory.GetHashType(hashType), targets, true, (hash, value) => results.Add((hash, value)),
                new[] { "a", "bb", "c" }, new[] { "CAR_", "" }, new[] { "", "_LOD" }, 1, 3, 1);
            search.UseInnerTargets(innerTargets);

            for (int count = 1; count <= 3; count++)
            {
                search.Run(count, new[] { "_" }, 2, CancellationToken.None);
            }

            Assert.Equal(expected, results.Select(r => r.Value).Distinct().OrderBy(c => c, StringComparer.Ordinal));
            Assert.All(results, r => Assert.Equal(ReferenceHashes.Hash(hashType, r.Value), r.Hash));
        }

        [Fact]
        public void ShouldFindInnerTargetsOfVltHexHashes()
        {
            var innerValues = new ulong[] { 5, 1_000, 70_000 };
            var targets = innerValues.Select(value => (ulong)Vlt.HashHex32((uint)value)).ToHashSet();

            var actual = BruteforceSearch.FindInnerTargets(targets, 0, 100_000, 2, CancellationToken.None);

            Assert.Subset(actual, innerValues.ToHashSet());
            Assert.All(actual, value => Assert.Contains((ulong)Vlt.HashHex32((uint)value), targets));
        }
    }
}
