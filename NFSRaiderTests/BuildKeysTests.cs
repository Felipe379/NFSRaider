using NFSRaider;
using NFSRaider.Case;
using NFSRaider.Consts;
using NFSRaider.Enums;
using NFSRaider.Hash;
using NFSRaider.Keys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Xunit;

namespace NFSRaiderTests
{
    public class BuildKeysTests
    {
        [Theory]
        [InlineData(CaseOptions.None)]
        [InlineData(CaseOptions.All)]
        public void ShouldResolveOnlyTargetHashesWithSameValuesAsUnfiltered(CaseOptions caseOption)
        {
            var hashFactory = HashFactory.GetHashType(HashType.Bin);
            var caseFactory = CaseFactory.GetCaseType(caseOption);
            var keys = new[] { "Bb", "CA", "ab", "zz", "Hood", "" };
            var allTargets = keys
                .SelectMany(caseFactory.ChangeCase)
                .Select(hashFactory.Hash)
                .ToHashSet();
            var targets = new HashSet<ulong> { hashFactory.Hash("Bb"), hashFactory.Hash("zz"), hashFactory.Hash("HOOD"), 0xDEADBEEFUL };

            var unfiltered = new Dictionary<ulong, List<string>>();
            BuildKeys.ResolveKeys(keys, hashFactory, caseFactory, allTargets, unfiltered);
            var filtered = new Dictionary<ulong, List<string>>();
            BuildKeys.ResolveKeys(keys, hashFactory, caseFactory, targets, filtered);

            var expected = unfiltered.Where(c => targets.Contains(c.Key)).Select(c => (c.Key, string.Join(" / ", c.Value))).OrderBy(c => c.Key);

            Assert.Equal(expected, filtered.Select(c => (c.Key, string.Join(" / ", c.Value))).OrderBy(c => c.Key));
            Assert.Equal(new[] { "Bb", "CA" }, filtered[hashFactory.Hash("Bb")]);
            Assert.Equal(new[] { "zz" }, filtered[hashFactory.Hash("zz")]);
            Assert.False(filtered.ContainsKey(0xDEADBEEFUL));
        }

        [Fact]
        public void ShouldKeepMatchesFoundBeforeCancellation()
        {
            using var cancellationTokenSource = new CancellationTokenSource();
            var hashFactory = HashFactory.GetHashType(HashType.Bin);
            var keys = new[] { "Bb", "CA", "ab", "zz" };
            var targets = keys.Select(hashFactory.Hash).ToHashSet();
            var keyValuePairs = new Dictionary<ulong, List<string>>();

            Assert.ThrowsAny<OperationCanceledException>(() =>
                BuildKeys.ResolveKeys(keys, new CancellingHashFactory(cancellationTokenSource, "ab"), CaseFactory.GetCaseType(CaseOptions.None), targets, keyValuePairs, cancellationTokenSource.Token));

            Assert.Equal(new[] { "Bb", "CA" }, keyValuePairs[hashFactory.Hash("Bb")]);
            Assert.Equal(new[] { "ab" }, keyValuePairs[hashFactory.Hash("ab")]);
            Assert.False(keyValuePairs.ContainsKey(hashFactory.Hash("zz")));
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void ShouldSeparateKnownUnresolvedAndUnknownHashes(bool completed)
        {
            var keyValuePairs = new Dictionary<ulong, List<string>> { { 1UL, new List<string> { "known", "collision" } } };
            var unresolvedKeyValuePairs = new Dictionary<ulong, List<(string Value, string KnownStart)>>
            {
                { 1UL, new List<(string Value, string KnownStart)> { ("HASH_UNRESOLVED (meta)", null) } },
                { 2UL, new List<(string Value, string KnownStart)> { ("XW_START (TRUNCATED - BIN)", "XW_START"), ("HASH_UNRESOLVED (other)", null) } },
            };
            var results = new List<RaiderResult>();

            BuildKeys.AddResults(results, new[] { 1UL, 2UL, 3UL }, keyValuePairs, unresolvedKeyValuePairs, HashType.Bin, completed);

            var expected = new List<(ulong, string, string, HashStatus)>
            {
                (1UL, "HASH_UNRESOLVED (meta)", null, HashStatus.Unresolved),
                (1UL, "known", null, HashStatus.Known),
                (1UL, "collision", null, HashStatus.Known),
                (2UL, "XW_START (TRUNCATED - BIN)", "XW_START", HashStatus.Unresolved),
                (2UL, "HASH_UNRESOLVED (other)", null, HashStatus.Unresolved),
            };

            if (completed)
                expected.Add((3UL, RaiderConsts.HashUnknown, null, HashStatus.Unknown));

            Assert.Equal(expected, results.Select(r => (r.Hash, r.Value, r.KnownStart, r.Status)));
        }

        [Theory]
        [InlineData(false, true)]
        [InlineData(true, false)]
        public void ShouldUseKeysCacheOnlyWhenKeyFilesOptionsMatch(bool cachedUseMainKeys, bool expectedFromCache)
        {
            var hashFactory = HashFactory.GetHashType(HashType.Bin);
            var cachedHash = hashFactory.Hash("NOT_IN_ANY_KEY_FILE_cached");
            var unresolvedHash = 0xFEDCBA98UL;
            var keysCache = new KeysCache();
            keysCache.Store(new[] { "NOT_IN_ANY_KEY_FILE_cached" }, new HashSet<string> { $"0x{unresolvedHash:x8}\tcached metadata", $"0x{unresolvedHash:x8}\tTRUNCATED - BIN\tXW_START" },
                cachedUseMainKeys, false, false, null);

            var keyValuePairs = new Dictionary<ulong, List<string>>();
            var unresolvedKeyValuePairs = new Dictionary<ulong, List<(string Value, string KnownStart)>>();
            new BuildKeys(hashFactory, CaseFactory.GetCaseType(CaseOptions.None), false, false, false, 1, keysCache)
                .GetKeyValue(new HashSet<ulong> { cachedHash, unresolvedHash }, keyValuePairs, unresolvedKeyValuePairs);

            Assert.Equal(expectedFromCache, keyValuePairs.ContainsKey(cachedHash));
            Assert.Equal(expectedFromCache, unresolvedKeyValuePairs.TryGetValue(unresolvedHash, out var unresolved) &&
                unresolved.OrderBy(c => c.Value).SequenceEqual(new[] { ("HASH_UNRESOLVED (cached metadata)", (string)null), ("XW_START (TRUNCATED - BIN)", "XW_START") }));
            Assert.True(keysCache.Matches(false, false, false, null));
        }
    }
}
