using NFSRaider;
using NFSRaider.Case;
using NFSRaider.Enums;
using NFSRaider.Hash;
using NFSRaider.Keys;
using NFSRaider.Keys.MainKeys.PartsLists;
using NFSRaider.Keys.UnresolvedKeys;
using NFSRaider.Results;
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
            var unresolvedKeyValuePairs = new Dictionary<ulong, List<RaiderResult>>
            {
                { 1UL, new List<RaiderResult> { Unresolved(1UL, "HASH_UNRESOLVED", null) } },
                { 2UL, new List<RaiderResult> { Unresolved(2UL, "XW_START", "XW_START"), Unresolved(2UL, "HASH_UNRESOLVED", null) } },
            };
            var results = new List<RaiderResult>();

            BuildKeys.AddResults(results, new[] { 1UL, 2UL, 3UL }, keyValuePairs, unresolvedKeyValuePairs, HashType.Bin, completed);

            var expected = new List<(ulong, string, string, HashStatus)>
            {
                (1UL, "HASH_UNRESOLVED", null, HashStatus.Unresolved),
                (1UL, "known", null, HashStatus.Known),
                (1UL, "collision", null, HashStatus.Known),
                (2UL, "XW_START", "XW_START", HashStatus.Unresolved),
                (2UL, "HASH_UNRESOLVED", null, HashStatus.Unresolved),
            };

            if (completed)
                expected.Add((3UL, "HASH_UNKNOWN", null, HashStatus.Unknown));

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
            var cachedUnresolved = new[] { Unresolved(unresolvedHash, "HASH_UNRESOLVED", null, "cached metadata"), Unresolved(unresolvedHash, "XW_START", "XW_START"), Unresolved(unresolvedHash, "OTHER_TYPE", null, hashType: HashType.Vlt) };
            keysCache.Store(new[] { "NOT_IN_ANY_KEY_FILE_cached" }, cachedUnresolved.ToList(), cachedUseMainKeys, false, false, null);

            var keyValuePairs = new Dictionary<ulong, List<string>>();
            var unresolvedKeyValuePairs = new Dictionary<ulong, List<RaiderResult>>();
            new BuildKeys(hashFactory, CaseFactory.GetCaseType(CaseOptions.None), false, false, false, 1, keysCache)
                .GetKeyValue(new HashSet<ulong> { cachedHash, unresolvedHash }, keyValuePairs, unresolvedKeyValuePairs);

            Assert.Equal(expectedFromCache, keyValuePairs.ContainsKey(cachedHash));
            Assert.Equal(expectedFromCache, unresolvedKeyValuePairs.TryGetValue(unresolvedHash, out var unresolved) && unresolved.SequenceEqual(cachedUnresolved.Take(2)));
            Assert.True(keysCache.Matches(false, false, false, null));
        }

        [Fact]
        public void ShouldKeepKeysCacheWhenCancelledBeforeLoadingTheKeys()
        {
            using var cancellationTokenSource = new CancellationTokenSource();
            cancellationTokenSource.Cancel();
            var keysCache = new KeysCache();
            keysCache.Store(new[] { "cached" }, new List<RaiderResult>(), false, false, false, null);

            Assert.ThrowsAny<OperationCanceledException>(() =>
                new BuildKeys(HashFactory.GetHashType(HashType.Bin), CaseFactory.GetCaseType(CaseOptions.None), true, false, false, 1, keysCache)
                    .GetKeyValue(new HashSet<ulong>(), new Dictionary<ulong, List<string>>(), new Dictionary<ulong, List<RaiderResult>>(), cancellationToken: cancellationTokenSource.Token));

            Assert.True(keysCache.Matches(false, false, false, null));
        }

        [Fact]
        public void ShouldStopBuildingThePartsListWhenCancelled()
        {
            using var cancellationTokenSource = new CancellationTokenSource();
            cancellationTokenSource.Cancel();

            Assert.ThrowsAny<OperationCanceledException>(() => new BuildPartsList().GetAllParts(cancellationTokenSource.Token));
        }

        [Fact]
        public void ShouldKeepKnownUnresolvedKeysAsWrittenWhenForcingTheCase()
        {
            var hashFactory = HashFactory.GetHashType(HashType.Bin);
            var hash = hashFactory.Hash("mixedCase");
            var keysCache = new KeysCache();
            keysCache.Store(Array.Empty<string>(), new List<RaiderResult> { new RaiderResult { Hash = hash, Value = "mixedCase", Status = HashStatus.Known, HashType = HashType.Bin } }, false, false, false, null);

            var keyValuePairs = new Dictionary<ulong, List<string>>();
            new BuildKeys(hashFactory, CaseFactory.GetCaseType(CaseOptions.Uppercase), false, false, false, 1, keysCache)
                .GetKeyValue(new HashSet<ulong> { hash }, keyValuePairs, new Dictionary<ulong, List<RaiderResult>>());

            Assert.Equal(new[] { "mixedCase" }, keyValuePairs[hash]);
        }

        [Fact]
        public void ShouldReadTheUnresolvedKeysFilesWithoutSkippingLines()
        {
            var summary = new ResultsFileSummary();

            var actual = new BuildUnresolvedKeys().GetUnresolvedKeys(summary: summary);

            Assert.NotEmpty(actual);
            Assert.Empty(summary.Skipped);
        }

        [Fact]
        public void ShouldReturnOnlyUnresolvedTargets()
        {
            var targets = new BuildKeys(HashFactory.GetHashType(HashType.Vlt), CaseFactory.GetCaseType(CaseOptions.None), false, false, false, 1).GetUnresolvedTargets().ToList();

            Assert.NotEmpty(targets);
            Assert.All(targets, c =>
            {
                Assert.Equal(HashStatus.Unresolved, c.Status);
                Assert.Equal(HashType.Vlt, c.HashType);
            });
        }

        private static RaiderResult Unresolved(ulong hash, string value, string knownStart, string info = null, HashType hashType = HashType.Bin)
        {
            return new RaiderResult { Hash = hash, Value = value, KnownStart = knownStart, Info = info, Status = HashStatus.Unresolved, HashType = hashType };
        }
    }
}
