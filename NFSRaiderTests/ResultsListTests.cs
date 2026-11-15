using NFSRaider;
using NFSRaider.Enums;
using NFSRaider.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace NFSRaiderTests
{
    public class ResultsListTests
    {
        public static IEnumerable<object[]> InstancesToGroupByHashes => new List<object[]>
        {
            new object[] { false, new[] { "0x00000001 - A", "0x00000001 - B", "0x00000002 - C", "0x00000001 - HASH_UNRESOLVED (meta)" }, "Known" },
            new object[] { true, new[] { "0x00000001 - HASH_UNRESOLVED (meta) / A / B", "0x00000002 - C" }, "Unresolved|Known" },
        };

        public static IEnumerable<object[]> InstancesToSeparateOrIgnoreUnmatchingStrings => new List<object[]>
        {
            new object[] { false, false, new[] { "0x00000001 - XW_1L (TRUNCATED - BIN) / XW_1LA / TRN_X / XW_1LB / xw_1lc" } },
            new object[] { true, false, new[] { "0x00000001 - XW_1L (TRUNCATED - BIN) / XW_1LA / XW_1LB", "0x00000001 - TRN_X / xw_1lc" } },
            new object[] { false, true, new[] { "0x00000001 - XW_1L (TRUNCATED - BIN) / XW_1LA / XW_1LB" } },
            new object[] { true, true, new[] { "0x00000001 - XW_1L (TRUNCATED - BIN) / XW_1LA / XW_1LB" } },
        };

        public static IEnumerable<object[]> InstancesToAppendLikeAFullBuild => new[] { ((ResultsColumn?)null, false), (ResultsColumn.Hash, false), (ResultsColumn.Hash, true) }
            .SelectMany(sort => new[] { false, true }
                .SelectMany(ignoreRepeatedStrings => new[] { (false, false, false), (true, false, false), (true, true, false), (true, false, true), (true, true, true) }
                    .Select(grouping => new object[] { sort.Item1, sort.Item2, ignoreRepeatedStrings, grouping.Item1, grouping.Item2, grouping.Item3 })));

        [Theory]
        [MemberData(nameof(InstancesToAppendLikeAFullBuild))]
        public void ShouldAppendLikeAFullBuild(ResultsColumn? sortColumn, bool sortDescending, bool ignoreRepeatedStrings, bool groupByHashes, bool separateUnmatching, bool ignoreUnmatching)
        {
            var results = new List<RaiderResult>
            {
                Known(3, "XW_A"),
                Known(1, "B"),
                Known(3, "TRN_B"),
                Unresolved(2, "HASH_UNRESOLVED (meta)", null),
                Unresolved(3, "XW_ (TRUNCATED - BIN)", "XW_"),
                Known(2, "C"),
                Known(4, "B"),
                Known(3, "XW_C"),
                Known(1, "D"),
                Unresolved(3, "OTHER (TRUNCATED - BIN)", "TRN"),
                Known(5, "XW_A"),
                Known(0, "E"),
            };
            var options = new ResultsListOptions { SortColumn = sortColumn, SortDescending = sortDescending, IgnoreRepeatedStrings = ignoreRepeatedStrings, GroupByHashes = groupByHashes, SeparateUnmatching = separateUnmatching, IgnoreUnmatching = ignoreUnmatching };
            var expected = new ResultsList();
            expected.Build(results, options);

            var actual = new ResultsList();
            actual.Build(results.Take(2), options);
            var appended = true;

            foreach (var chunk in results.Skip(2).Chunk(3))
            {
                appended &= actual.TryAppend(chunk, options);
            }

            if (!appended)
                actual.Build(results, options);

            Assert.Equal(expected.GetExportLines(), actual.GetExportLines());
            Assert.Equal(Texts(expected), Texts(actual));
            Assert.Equal(Enum.GetValues<HashStatus>().Select(expected.CountOf), Enum.GetValues<HashStatus>().Select(actual.CountOf));
            Assert.Equal(!(ignoreRepeatedStrings && sortColumn == ResultsColumn.Hash && sortDescending), appended);
        }

        [Fact]
        public void ShouldNotAppendWhenSortingByStringOrWhenOptionsChanged()
        {
            var resultsList = new ResultsList();
            resultsList.Build(new[] { Known(1, "A") }, new ResultsListOptions { SortColumn = ResultsColumn.String });

            Assert.False(resultsList.TryAppend(new[] { Known(2, "B") }, new ResultsListOptions { SortColumn = ResultsColumn.String }));
            Assert.False(resultsList.TryAppend(new[] { Known(2, "B") }, new ResultsListOptions()));
        }

        [Theory]
        [InlineData(ResultsColumn.Hash, true, new ulong[] { 4, 3, 2, 1 })]
        [InlineData(ResultsColumn.Type, false, new ulong[] { 2, 3, 4, 1 })]
        [InlineData(ResultsColumn.String, false, new ulong[] { 3, 1, 4, 2 })]
        [InlineData(ResultsColumn.Status, false, new ulong[] { 4, 2, 1, 3 })]
        [InlineData(ResultsColumn.Status, true, new ulong[] { 1, 3, 2, 4 })]
        public void ShouldSortByEachColumn(ResultsColumn column, bool descending, ulong[] expected)
        {
            var resultsList = new ResultsList();

            resultsList.Build(new[]
            {
                Known(1, "B", HashType.Vlt),
                Unresolved(2, "X", null),
                Known(3, "A"),
                new RaiderResult { Hash = 4, Value = "HASH_UNKNOWN", Status = HashStatus.Unknown },
            }, new ResultsListOptions { SortColumn = column, SortDescending = descending });

            Assert.Equal(expected.Select(c => $"0x{c:X8}"), resultsList.GetHashes(Enumerable.Range(0, resultsList.Rows.Count)));
        }

        [Theory]
        [MemberData(nameof(InstancesToGroupByHashes))]
        public void ShouldGroupByHashesWithTheUnresolvedEntryAsHeader(bool groupByHashes, string[] expected, string expectedFirstStatus)
        {
            var resultsList = new ResultsList();

            resultsList.Build(new[]
            {
                Known(1, "A"),
                Known(1, "B"),
                Known(2, "C"),
                Unresolved(1, "HASH_UNRESOLVED (meta)", null),
            }, new ResultsListOptions { GroupByHashes = groupByHashes });

            Assert.Equal(expected, resultsList.GetExportLines());
            Assert.Equal(expectedFirstStatus, resultsList.GetCellText(0, ResultsColumn.Status));
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void ShouldCountEachHashOnceWithItsBestStatus(bool groupByHashes)
        {
            var resultsList = new ResultsList();

            resultsList.Build(new[]
            {
                Unresolved(1, "XW_1L (TRUNCATED - BIN)", "XW_1L"),
                Known(1, "XW_1LA"),
                Known(1, "TRN_X"),
                Unresolved(2, "HASH_UNRESOLVED (meta)", null),
                new RaiderResult { Hash = 3, Value = "HASH_UNKNOWN", Status = HashStatus.Unknown },
            }, new ResultsListOptions { GroupByHashes = groupByHashes, SeparateUnmatching = true });

            Assert.Equal((1, 1, 1), (resultsList.CountOf(HashStatus.Known), resultsList.CountOf(HashStatus.Unresolved), resultsList.CountOf(HashStatus.Unknown)));
        }

        [Theory]
        [MemberData(nameof(InstancesToSeparateOrIgnoreUnmatchingStrings))]
        public void ShouldSeparateOrIgnoreStringsThatDoNotStartWithTheKnownStart(bool separateUnmatching, bool ignoreUnmatching, string[] expected)
        {
            var resultsList = new ResultsList();

            resultsList.Build(new[]
            {
                Unresolved(1, "XW_1L (TRUNCATED - BIN)", "XW_1L"),
                Known(1, "XW_1LA"),
                Known(1, "TRN_X"),
                Known(1, "XW_1LB"),
                Known(1, "xw_1lc"),
            }, new ResultsListOptions { GroupByHashes = true, SeparateUnmatching = separateUnmatching, IgnoreUnmatching = ignoreUnmatching });

            Assert.Equal(expected, resultsList.GetExportLines());

        }

        [Fact]
        public void ShouldExpandAndCollapseGroups()
        {
            var resultsList = BuildGrouped();

            Assert.Equal(new[] { "[+] 2|0x00000001|BIN|A|Known", "|0x00000002|BIN|C|Known" }, Texts(resultsList));

            Assert.True(resultsList.Toggle(0));
            Assert.Equal(new[] { "[-] 2|0x00000001|BIN|(collisions)|Known", "|0x00000001|BIN|    A|Known", "|0x00000001|BIN|    B|Known", "|0x00000002|BIN|C|Known" }, Texts(resultsList));

            Assert.True(resultsList.Collapse(2, out var headerRow));
            Assert.Equal(0, headerRow);
            Assert.Equal(2, resultsList.Rows.Count);
            Assert.False(resultsList.Toggle(1));
        }

        [Fact]
        public void ShouldExpandGroupsWhenSearchFindsAChild()
        {
            var resultsList = BuildGrouped();

            var row = resultsList.Find("b", StringComparison.InvariantCultureIgnoreCase, -1, true);

            Assert.Equal(2, row);
            Assert.Equal("B", resultsList.GetCellText(row, ResultsColumn.String).Trim());
            Assert.Equal(row, resultsList.Find("B", StringComparison.InvariantCulture, row, true));
            Assert.Equal(-1, resultsList.Find("Z", StringComparison.InvariantCulture, row, true));

            resultsList.Collapse(row, out _);

            Assert.Equal(new[] { 0, 1, 2, 3 }, resultsList.FindAll("0x0000000", StringComparison.InvariantCulture));
            Assert.Equal(4, resultsList.Rows.Count);
        }

        [Fact]
        public void ShouldExportRowsAsDisplayed()
        {
            var resultsList = BuildGrouped();

            Assert.Equal(new[] { "0x00000001 - A / B", "0x00000002 - C" }, resultsList.GetExportLines());

            resultsList.Toggle(0);

            Assert.Equal(new[] { "0x00000001 - A", "0x00000001 - B", "0x00000002 - C" }, resultsList.GetExportLines());
            Assert.Equal(new[] { "0x00000001 - A", "0x00000002 - C" }, resultsList.GetExportLines(new[] { 3, 1, 0 }));
        }

        [Fact]
        public void ShouldCopyColumnsOfTheSelectedRows()
        {
            var resultsList = BuildGrouped();

            Assert.Equal(new[] { "0x00000001", "0x00000002" }, resultsList.GetHashes(new[] { 1, 0 }));
            Assert.Equal(new[] { "A", "B", "C" }, resultsList.GetStrings(new[] { 0, 1 }));
            Assert.Equal(new[] { "A / B", "C" }, resultsList.GetJoinedStrings(new[] { 0, 1 }));

            resultsList.Toggle(0);

            Assert.Equal(new[] { "A" }, resultsList.GetStrings(new[] { 0, 1 }));
            Assert.Equal(new[] { "A" }, resultsList.GetJoinedStrings(new[] { 0, 1 }));
        }

        [Fact]
        public void ShouldGroupHashTypesTogetherAndJoinTheirDisplayNames()
        {
            var resultsList = new ResultsList();

            resultsList.Build(new[] { Known(1, "A"), Known(1, "B", HashType.Vlt), Known(1, "C", HashType.Vlt64), Known(1, "D") },
                new ResultsListOptions { GroupByHashes = true, Format = "(TYPE) 0x(HASH) - (STRING)" });

            Assert.Equal(new[] { "BIN|VLT 0x00000001 - A / B / D", "VLT64 0x0000000000000001 - C" }, resultsList.GetExportLines());
            Assert.Equal("BIN|VLT", resultsList.GetCellText(0, ResultsColumn.Type));

            resultsList.Toggle(0);

            Assert.Equal(new[] { "BIN 0x00000001 - A", "VLT 0x00000001 - B", "BIN 0x00000001 - D", "VLT64 0x0000000000000001 - C" }, resultsList.GetExportLines());
            Assert.Equal("VLT", resultsList.GetCellText(2, ResultsColumn.Type));
        }

        private static ResultsList BuildGrouped()
        {
            var resultsList = new ResultsList();
            resultsList.Build(new[] { Known(1, "A"), Known(1, "B"), Known(2, "C") }, new ResultsListOptions { GroupByHashes = true });

            return resultsList;
        }

        private static IEnumerable<string> Texts(ResultsList resultsList)
        {
            return Enumerable.Range(0, resultsList.Rows.Count).Select(row => string.Join("|", new[] { resultsList.GetGroupText(row) }
                .Concat(Enum.GetValues<ResultsColumn>().Select(column => resultsList.GetCellText(row, column)))));
        }

        private static RaiderResult Known(ulong hash, string value, HashType hashType = HashType.Bin)
        {
            return new RaiderResult { Hash = hash, Value = value, Status = HashStatus.Known, HashType = hashType };
        }

        private static RaiderResult Unresolved(ulong hash, string value, string knownStart)
        {
            return new RaiderResult { Hash = hash, Value = value, KnownStart = knownStart, Status = HashStatus.Unresolved };
        }
    }
}
