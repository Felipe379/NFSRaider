using NFSRaider.Case;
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
            var unresolvedKeys = new Dictionary<ulong, string>
            {
                { hashFactory.Hash("zz"), "HASH_UNRESOLVED (meta)" },
                { 0x12345678UL, "HASH_UNRESOLVED (other)" },
            };
            var allTargets = keys
                .SelectMany(caseFactory.ChangeCase)
                .Select(hashFactory.Hash)
                .Concat(unresolvedKeys.Keys)
                .ToHashSet();
            var targets = new HashSet<ulong> { hashFactory.Hash("Bb"), hashFactory.Hash("zz"), hashFactory.Hash("HOOD"), 0xDEADBEEFUL };

            var unfiltered = new Dictionary<ulong, string>();
            BuildKeys.ResolveKeys(keys, unresolvedKeys, hashFactory, caseFactory, allTargets, unfiltered);
            var filtered = new Dictionary<ulong, string>();
            BuildKeys.ResolveKeys(keys, unresolvedKeys, hashFactory, caseFactory, targets, filtered);

            var expected = unfiltered.Where(c => targets.Contains(c.Key)).OrderBy(c => c.Key);

            Assert.Equal(expected, filtered.OrderBy(c => c.Key));
            Assert.Equal("Bb / CA", filtered[hashFactory.Hash("Bb")]);
            Assert.Equal("HASH_UNRESOLVED (meta) / zz", filtered[hashFactory.Hash("zz")]);
            Assert.False(filtered.ContainsKey(0xDEADBEEFUL));
        }

        [Fact]
        public void ShouldKeepMatchesFoundBeforeCancellation()
        {
            using var cancellationTokenSource = new CancellationTokenSource();
            var hashFactory = HashFactory.GetHashType(HashType.Bin);
            var keys = new[] { "Bb", "CA", "ab", "zz" };
            var targets = keys.Select(hashFactory.Hash).ToHashSet();
            var keyValuePairs = new Dictionary<ulong, string>();

            Assert.ThrowsAny<OperationCanceledException>(() =>
                BuildKeys.ResolveKeys(keys, new Dictionary<ulong, string>(), new CancellingHashFactory(cancellationTokenSource, "ab"), CaseFactory.GetCaseType(CaseOptions.None), targets, keyValuePairs, cancellationTokenSource.Token));

            Assert.Equal("Bb / CA", keyValuePairs[hashFactory.Hash("Bb")]);
            Assert.Equal("ab", keyValuePairs[hashFactory.Hash("ab")]);
            Assert.False(keyValuePairs.ContainsKey(hashFactory.Hash("zz")));
        }
    }
}
