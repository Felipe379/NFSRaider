using NFSRaider.Enums;
using NFSRaider.Hash;
using NFSRaider.Raider;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace NFSRaiderTests
{
    public class LaneTableTests
    {
        [Theory]
        [InlineData(HashType.Vlt)]
        [InlineData(HashType.Vlt64)]
        public void ShouldHashEveryItemAfterEveryHeadLength(HashType hashType)
        {
            var hashFactory = HashFactory.GetHashType(hashType);

            if (!LaneTable.IsSupported(hashFactory))
                return;

            var items = Enumerable.Range(0, 41)
                .SelectMany(length => new[] { new string('x', length), new string((char)('a' + length % 26), length) })
                .Concat(new[] { "é", "€uro" })
                .ToArray();
            var itemsBytes = items.Select(hashFactory.GetBytes).ToArray();
            var table = LaneTable.Create(hashFactory, itemsBytes);

            for (int headLength = 0; headLength <= 50; headLength++)
            {
                var headValue = new string((char)('A' + headLength % 26), headLength);
                var headBytes = hashFactory.GetBytes(headValue);
                var head = hashFactory.Begin();
                hashFactory.Absorb(ref head, headBytes);
                var expected = items.Select((item, index) => (Item: index, Hash: ReferenceHashes.Hash(hashType, headValue + item))).ToList();
                var hits = new List<LaneHit>();

                table.Search(head, headBytes, new TargetFilter(expected.Select(c => c.Hash)), expected.Select(c => c.Hash).ToHashSet(), hits);

                Assert.Equal(expected, hits.Select(hit => (hit.Item, hit.Hash)).OrderBy(c => c.Item));
            }
        }
    }
}
