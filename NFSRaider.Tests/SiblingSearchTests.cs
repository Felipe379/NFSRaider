using NFSRaider.Case;
using NFSRaider.Enums;
using NFSRaider.Hash;
using NFSRaider.Raider.Model;
using NFSRaider.Raider.Search;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Xunit;

namespace NFSRaider.Tests
{
    public class SiblingSearchTests
    {
        private static readonly uint[] TrackHashes = new[] { 0, 1, 2, 4, 5, 6, 7 }.Select(n => unchecked(0xDB6BEE00 + (uint)n * 0x121881)).ToArray();

        private static SiblingSearchResult Find(uint[] hashes, SiblingSearchOptions options = null, string[] knownKeys = null, CaseOptions caseOption = CaseOptions.None)
        {
            return SiblingSearch.Find(hashes, knownKeys ?? Array.Empty<string>(), CaseFactory.GetCaseType(caseOption), options ?? new SiblingSearchOptions(), CancellationToken.None);
        }

        [Fact]
        public void ShouldGroupTheTrackHashesWithAGap()
        {
            var result = Find(TrackHashes);

            var group = Assert.Single(result.Groups);
            Assert.Equal(4, group.Position);
            Assert.Equal(TrackHashes, group.Members.Select(c => c.Hash));
            Assert.Equal(new[] { 0, 1, 2, 4, 5, 6, 7 }, group.Members.Select(c => c.Offset));
            Assert.Equal(new[] { 3 }, group.MissingOffsets);
            Assert.Empty(result.Pairs);
        }

        [Fact]
        public void ShouldReportAPairOrderedByTheNormalisedValue()
        {
            var result = Find(new uint[] { 0x7F3A1053, 0x7F3A0C12 });

            var pair = Assert.Single(result.Pairs);
            Assert.Equal(0x7F3A0C12u, pair.First);
            Assert.Equal(0x7F3A1053u, pair.Second);
            Assert.Equal((2, 1), (Assert.Single(pair.Readings).Position, pair.Readings[0].Delta));
            Assert.Empty(result.Groups);
        }

        [Fact]
        public void ShouldNotChainAGroupWiderThanTheMaxDelta()
        {
            var result = Find(new uint[] { 0x10, 0x24, 0x38 });

            Assert.Empty(result.Groups);
            Assert.Equal(new[] { (0x10u, 0x24u), (0x24u, 0x38u) }, result.Pairs.Select(c => (c.First, c.Second)));
        }

        [Fact]
        public void ShouldFindTailPairs()
        {
            var result = Find(new uint[] { Bin.Hash32("SOUND\\TRACK01.MIH"), 0xFD81C65A }, new SiblingSearchOptions { Tails = new[] { ".MIH" } });

            var pair = Assert.Single(result.Pairs);
            Assert.Equal(0xFD81C65Au, pair.First);
            Assert.Equal(".MIH", Assert.Single(pair.Readings).Tail);
        }

        [Fact]
        public void ShouldGroupAcrossTheWrap()
        {
            var result = Find(new uint[] { 0x00000001, 0xFFFFFFFF, 0xFFFFFFFE });

            var group = Assert.Single(result.Groups);
            Assert.Equal(0, group.Position);
            Assert.Equal(new[] { (0xFFFFFFFEu, 0), (0xFFFFFFFFu, 1), (0x00000001u, 3) }, group.Members);
        }

        [Fact]
        public void ShouldIgnoreDuplicateHashes()
        {
            var result = Find(new uint[] { 0xDB6BEE00, 0xDB6BEE00, 0xDB6BEE06 });

            var pair = Assert.Single(result.Pairs);
            Assert.NotEqual(pair.First, pair.Second);
        }

        [Fact]
        public void ShouldNotPairUnrelatedHashes()
        {
            var result = Find(new uint[] { 0x12345678, 0x9ABCDEF0 });

            Assert.Empty(result.Groups);
            Assert.Empty(result.Pairs);
        }

        [Fact]
        public void ShouldSuggestFromAKnownNeighbour()
        {
            var result = Find(new uint[] { 0xDB7E0681, 0xDBB45004, 0xDB6BEE06 }, knownKeys: new[] { "SOUND\\TRACK01.MIB" });

            Assert.Equal(new[] { "SOUND\\TRACK02.MIB", "SOUND\\TRACK05.MIB" }, result.Suggestions.Select(c => c.Value).OrderBy(c => c, StringComparer.Ordinal));
            Assert.All(result.Suggestions, c => Assert.Equal("SOUND\\TRACK01.MIB", c.Sibling));
            Assert.All(result.Suggestions, c => Assert.Equal(c.Hash, Bin.Hash32(c.Value)));
        }

        [Fact]
        public void ShouldSuggestTwoDigitIndices()
        {
            var result = Find(new uint[] { 0x48C9B6DB }, knownKeys: new[] { "TRACK09.MIB" });

            var suggestion = Assert.Single(result.Suggestions);
            Assert.Equal("TRACK10.MIB", suggestion.Value);
            Assert.Equal(BinRelationKind.DigitPair, suggestion.Relation.Kind);
        }

        [Fact]
        public void ShouldSuggestByStrippingATail()
        {
            var result = Find(new uint[] { 0xFD81C65A }, new SiblingSearchOptions { Tails = new[] { ".MIH" } }, new[] { "SOUND\\TRACK01.MIH" });

            var suggestion = Assert.Single(result.Suggestions);
            Assert.Equal("SOUND\\TRACK01", suggestion.Value);
            Assert.Equal(BinRelationKind.Tail, suggestion.Relation.Kind);
            Assert.True(suggestion.Relation.Remove);
        }

        [Fact]
        public void ShouldSuggestFromCaseChangedKeys()
        {
            var result = Find(new uint[] { 0xDB7E0681 }, knownKeys: new[] { "sound\\track01.mib" }, caseOption: CaseOptions.Uppercase);

            Assert.Equal("SOUND\\TRACK02.MIB", Assert.Single(result.Suggestions).Value);
        }

        [Theory]
        [InlineData("SOUND\\", true)]
        [InlineData("MUSIC\\", false)]
        public void ShouldUseTheKnownStart(string knownStart, bool expected)
        {
            var options = new SiblingSearchOptions { KnownStarts = new Dictionary<uint, string> { [0xDB7E0681] = knownStart } };

            var result = Find(new uint[] { 0xDB7E0681 }, options, new[] { "SOUND\\TRACK01.MIB" });

            Assert.Equal(expected ? 1 : 0, result.Suggestions.Count);
            Assert.All(result.Suggestions, c => Assert.True(c.MatchesKnownStart));
        }

        [Fact]
        public void ShouldReturnTheSameSuggestionsWithAnyThreadCount()
        {
            var keys = new[] { "SOUND\\TRACK01.MIB" }.Concat(Enumerable.Range(0, 200).Select(i => $"FILLER{i:000}.BIN")).ToArray();
            var targets = new uint[] { 0xDB7E0681, 0xDBB45004, 0xDB6BEE06, Bin.Hash32("FILLER201.BIN"), Bin.Hash32("FILLER300.BIN") };

            var single = Find(targets, new SiblingSearchOptions { Threads = 1 }, keys);
            var parallel = Find(targets, new SiblingSearchOptions { Threads = 4 }, keys);

            Assert.NotEmpty(single.Suggestions);
            Assert.Equal(single.Suggestions.Select(c => (c.Hash, c.Value, c.Sibling)), parallel.Suggestions.Select(c => (c.Hash, c.Value, c.Sibling)));
        }
    }
}
