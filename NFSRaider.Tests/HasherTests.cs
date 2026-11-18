using NFSRaider.Enums;
using NFSRaider.Hash;
using System;
using System.Linq;
using System.Threading;
using Xunit;

namespace NFSRaider.Tests
{
    public class HasherTests
    {
        [Fact]
        public void ShouldHashUniqueNonEmptyLines()
        {
            var sender = new FakeRaiderSender();
            var hasher = new NFSRaider.Raider.Hash(sender, HashFactory.GetHashType(HashType.Bin), "a\r\nb\n\na\r\n ");

            hasher.HashStrings(CancellationToken.None);

            var expected = new[] { " ", "a", "b" }.Select(value => (ReferenceHashes.Hash(HashType.Bin, value), value));
            var actual = sender.Results.Select(r => (r.Hash, r.Value)).OrderBy(c => c.Value, StringComparer.Ordinal);

            Assert.Equal(expected, actual);
            Assert.Contains(sender.Messages, m => m.Text == "3 unique strings identified");
        }

        [Fact]
        public void ShouldNotUpdateResultsWhenThereAreNoLines()
        {
            var sender = new FakeRaiderSender();
            var hasher = new NFSRaider.Raider.Hash(sender, HashFactory.GetHashType(HashType.Bin), "\r\n\r\n");

            hasher.HashStrings(CancellationToken.None);

            Assert.Empty(sender.Results);
        }

        [Fact]
        public void ShouldStopHashingWhenCancelled()
        {
            using var cancellationTokenSource = new CancellationTokenSource();
            cancellationTokenSource.Cancel();

            var hasher = new NFSRaider.Raider.Hash(new FakeRaiderSender(), HashFactory.GetHashType(HashType.Bin), "a");

            Assert.ThrowsAny<OperationCanceledException>(() => hasher.HashStrings(cancellationTokenSource.Token));
        }
    }
}
