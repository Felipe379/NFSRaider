using NFSRaider.Enums;
using NFSRaider.Hash;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace NFSRaider.Tests
{
    public class BinRelationsTests
    {
        private static BinRelation Character(int position, int delta)
        {
            return new BinRelation { Kind = BinRelationKind.Character, Position = position, Delta = delta };
        }

        private static (int Position, int Delta)[] Readings(IEnumerable<BinRelation> relations)
        {
            return relations.Select(c => (c.Position, c.Delta)).ToArray();
        }

        public static IEnumerable<object[]> InstancesToApplyARelation => new List<object[]>
        {
            new object[] { "SOUND\\TRACK01.MIB", Character(4, 1), "SOUND\\TRACK02.MIB" },
            new object[] { "TRACK09.MIB", new BinRelation { Kind = BinRelationKind.DigitPair, Position = 4, Delta = 1, SecondDelta = -9 }, "TRACK10.MIB" },
            new object[] { "SOUND\\TRACK01", new BinRelation { Kind = BinRelationKind.Tail, Tail = ".MIH" }, "SOUND\\TRACK01.MIH" },
            new object[] { "SOUND\\TRACK01.MIH", new BinRelation { Kind = BinRelationKind.Tail, Tail = ".MIH", Remove = true }, "SOUND\\TRACK01" },
        };

        public static IEnumerable<object[]> InstancesToRefuseARelation => new List<object[]>
        {
            new object[] { "TRACK09", Character(0, 1) },
            new object[] { "TRACKA", Character(0, 1) },
            new object[] { "TRACK01.MI", Character(20, 1) },
            new object[] { "SOUND\\TRACK01.MIB", new BinRelation { Kind = BinRelationKind.Tail, Tail = ".MIH", Remove = true } },
        };

        [Fact]
        public void ShouldDecodeTheTrackSiblings()
        {
            Assert.Equal(new[] { (4, 1) }, Readings(BinRelations.Decode(0xDB7E0681 - 0xDB6BEE00, 64, 25)));
            Assert.Equal(new[] { (0, 6) }, Readings(BinRelations.Decode(0xDB6BEE06 - 0xDB6BEE00, 64, 25)));
            Assert.Equal(new[] { (4, -1) }, Readings(BinRelations.Decode(unchecked(0xDB6BEE00 - 0xDB7E0681), 64, 25)));
        }

        [Fact]
        public void ShouldReturnEveryReadingOfAMultipleOf33()
        {
            Assert.Equal(new[] { (2, 1), (1, 33) }, Readings(BinRelations.Decode(0x441, 64, 255)));
            Assert.Equal(new[] { (2, 1) }, Readings(BinRelations.Decode(0x441, 64, 25)));
        }

        [Theory]
        [MemberData(nameof(InstancesToApplyARelation))]
        public void ShouldApplyARelationToAKnownString(string known, BinRelation relation, string expected)
        {
            Assert.True(BinRelations.TryApply(known, relation, out var sibling));
            Assert.Equal(expected, sibling);
        }

        [Theory]
        [MemberData(nameof(InstancesToRefuseARelation))]
        public void ShouldRefuseRelationsThatDontFit(string known, BinRelation relation)
        {
            Assert.False(BinRelations.TryApply(known, relation, out _));
        }
    }
}
