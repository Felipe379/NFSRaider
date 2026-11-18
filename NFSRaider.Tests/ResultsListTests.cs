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
            new object[] { false, new[] { "0x00000001 - A", "0x00000001 - B", "0x00000002 - C", "0x00000001 - HASH_UNRESOLVED" }, "Known" },
            new object[] { true, new[] { "0x00000001 - HASH_UNRESOLVED / A / B", "0x00000002 - C" }, "Unresolved|Known" },
        };

        public static IEnumerable<object[]> InstancesToSeparateOrIgnoreUnmatchingStrings => new List<object[]>
        {
            new object[] { false, false, new[] { "0x00000001 - XW_1L / XW_1LA / TRN_X / XW_1LB / xw_1lc" } },
            new object[] { true, false, new[] { "0x00000001 - XW_1L / XW_1LA / XW_1LB", "0x00000001 - TRN_X / xw_1lc" } },
            new object[] { false, true, new[] { "0x00000001 - XW_1L / XW_1LA / XW_1LB" } },
            new object[] { true, true, new[] { "0x00000001 - XW_1L / XW_1LA / XW_1LB" } },
        };

        public static IEnumerable<object[]> InstancesToAppendLikeAFullBuild => new[] { ((ResultsColumn?)null, false), (ResultsColumn.Hash, false), (ResultsColumn.Hash, true), (ResultsColumn.String, false), (ResultsColumn.String, true), (ResultsColumn.Status, false) }
            .SelectMany(sort => new[] { (false, false), (true, false), (false, true), (true, true) }
                .SelectMany(strings => new[] { (false, false, false), (true, false, false), (true, true, false), (true, false, true), (true, true, true) }
                    .Select(grouping => new object[] { sort.Item1, sort.Item2, strings.Item1, strings.Item2, grouping.Item1, grouping.Item2, grouping.Item3 })));

        public static IEnumerable<object[]> InstancesToShowUniqueCollidingStrings => new List<object[]>
        {
            new object[] { false, new[] { "0x00000001 - A", "0x00000004 - F", "0x00000001 - B", "0x00000004 - H" } },
            new object[] { true, new[] { "0x00000001 - A / B", "0x00000004 - F / G / H" } },
        };

        public static IEnumerable<object[]> InstancesToFilterByHashTypesAndStatuses => new List<object[]>
        {
            new object[] { false, HashType.Vlt, Array.Empty<HashStatus>(), new[] { "0x00000001 - A", "0x00000002 - HASH_UNRESOLVED", "0x00000003 - HASH_UNKNOWN", "0x00000002 - C" }, new[] { 1, 0, 2 } },
            new object[] { true, HashType.Vlt, Array.Empty<HashStatus>(), new[] { "0x00000001 - A", "0x00000002 - HASH_UNRESOLVED / C", "0x00000003 - HASH_UNKNOWN" }, new[] { 1, 0, 2 } },
            new object[] { false, (HashType)0, new[] { HashStatus.Unknown, HashStatus.Unresolved }, new[] { "0x00000001 - A", "0x00000001 - B", "0x00000002 - C" }, new[] { 0, 0, 2 } },
            new object[] { true, (HashType)0, new[] { HashStatus.Known }, new[] { "0x00000002 - HASH_UNRESOLVED", "0x00000003 - HASH_UNKNOWN" }, new[] { 1, 1, 0 } },
        };

        [Theory]
        [MemberData(nameof(InstancesToAppendLikeAFullBuild))]
        public void ShouldAppendLikeAFullBuild(ResultsColumn? sortColumn, bool sortDescending, bool ignoreRepeatedStrings, bool showUniqueCollidingStrings, bool groupByHashes, bool separateUnmatching, bool ignoreUnmatching)
        {
            var results = new List<RaiderResult>
            {
                Known(3, "XW_A"),
                Known(1, "B"),
                Known(3, "TRN_B"),
                Unresolved(2, "HASH_UNRESOLVED", null, "meta"),
                Unresolved(3, "XW_", "XW_"),
                Known(2, "C"),
                Known(4, "B"),
                Known(3, "XW_C"),
                Known(1, "D"),
                Unresolved(3, "TRN", "TRN"),
                Known(5, "XW_A"),
                Known(0, "E"),
                Known(1, "B"),
            };
            var options = new ResultsListOptions { SortColumn = sortColumn, SortDescending = sortDescending, IgnoreRepeatedStrings = ignoreRepeatedStrings, ShowUniqueCollidingStrings = showUniqueCollidingStrings, GroupByHashes = groupByHashes, SeparateUnmatching = separateUnmatching, IgnoreUnmatching = ignoreUnmatching };
            var expected = new ResultsList();
            expected.Build(results, options);

            var actual = new ResultsList();
            actual.Build(results.Take(2), options);

            foreach (var chunk in results.Skip(2).Chunk(3))
            {
                Assert.True(actual.TryAppend(chunk, options));
            }

            Assert.Equal(Enum.GetValues<HashStatus>().Select(expected.CountOf), Enum.GetValues<HashStatus>().Select(actual.CountOf));

            if (actual.IsSortPending)
                actual.ApplySort();

            Assert.Equal(Joined(expected), Joined(actual));
            Assert.Equal(Texts(expected), Texts(actual));
        }

        [Fact]
        public void ShouldKeepRowsUntilTheSortIsAppliedAndNotAppendWhenOptionsChanged()
        {
            var resultsList = new ResultsList();
            var options = new ResultsListOptions { SortColumn = ResultsColumn.String };
            resultsList.Build(new[] { Known(2, "B") }, options);

            Assert.True(resultsList.TryAppend(new[] { Known(1, "A") }, options));
            Assert.Equal((1, 2), (resultsList.Rows.Count, resultsList.CountOf(HashStatus.Known)));

            resultsList.ApplySort();

            Assert.Equal(new[] { "0x00000001", "0x00000002" }, resultsList.GetHashes(new[] { 0, 1 }));
            Assert.False(resultsList.IsSortPending);
            Assert.False(resultsList.TryAppend(new[] { Known(3, "C") }, new ResultsListOptions()));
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
                Unknown(4),
            }, new ResultsListOptions { SortColumn = column, SortDescending = descending });

            Assert.Equal(expected.Select(c => $"0x{c:X8}"), resultsList.GetHashes(Enumerable.Range(0, resultsList.Rows.Count)));
        }

        [Fact]
        public void ShouldKeepUnmatchingGroupsNextToTheirHashAndIgnoreOnlyRepeatedKnownStrings()
        {
            var resultsList = new ResultsList();

            resultsList.Build(new[] { Unresolved(1, "XW_", "XW_"), Known(1, "TRN_A"), Unresolved(2, "HASH_UNRESOLVED", null), Known(2, "B"), Unresolved(3, "HASH_UNRESOLVED", null), Known(3, "B") },
                new ResultsListOptions { GroupByHashes = true, SeparateUnmatching = true, IgnoreRepeatedStrings = true, SortColumn = ResultsColumn.Status });

            Assert.Equal(new[] { "0x00000001 - XW_", "0x00000001 - TRN_A", "0x00000002 - HASH_UNRESOLVED / B", "0x00000003 - HASH_UNRESOLVED" }, Joined(resultsList));
        }

        [Fact]
        public void ShouldChangeTheSortWithoutRebuildingOnlyWhenTheResultIsTheSameAsAFullBuild()
        {
            var results = new[] { Known(1, "B"), Known(2, "A"), Unresolved(1, "X", null), Known(3, "A"), Known(1, "A") };
            var resultsList = new ResultsList();
            resultsList.Build(results, new ResultsListOptions { GroupByHashes = true });

            foreach (var descending in new[] { false, true })
            {
                var options = new ResultsListOptions { GroupByHashes = true, SortColumn = ResultsColumn.String, SortDescending = descending };
                var expected = new ResultsList();
                expected.Build(results, options);

                Assert.True(resultsList.TryChangeSort(options));
                resultsList.ApplySort();
                Assert.Equal(Texts(expected), Texts(resultsList));
            }

            Assert.False(resultsList.TryChangeSort(new ResultsListOptions { GroupByHashes = true, SortColumn = ResultsColumn.Status }));
            Assert.False(resultsList.TryChangeSort(new ResultsListOptions { GroupByHashes = true }));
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
                Unresolved(1, "HASH_UNRESOLVED", null, "meta"),
            }, new ResultsListOptions { GroupByHashes = groupByHashes });

            Assert.Equal(expected, Joined(resultsList));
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
                Unresolved(1, "XW_1L", "XW_1L"),
                Known(1, "XW_1LA"),
                Known(1, "TRN_X"),
                Unresolved(2, "HASH_UNRESOLVED", null, "meta"),
                Unknown(3),
            }, new ResultsListOptions { GroupByHashes = groupByHashes, SeparateUnmatching = true });

            Assert.Equal((1, 1, 1), (resultsList.CountOf(HashStatus.Known), resultsList.CountOf(HashStatus.Unresolved), resultsList.CountOf(HashStatus.Unknown)));
        }

        [Theory]
        [InlineData(false, false, 5)]
        [InlineData(true, false, 5)]
        [InlineData(true, true, 3)]
        public void ShouldCountTheDifferentKnownStringsOfEachHashAndTypeThatCollide(bool groupByHashes, bool ignoreUnmatching, int expected)
        {
            var resultsList = new ResultsList();

            resultsList.Build(new[] { Known(1, "A"), Known(1, "A"), Known(2, "XW_A"), Known(2, "TRN_B"), Unresolved(2, "XW_", "XW_"), Known(3, "C"), Known(4, "D"), Known(4, "E"), Known(4, "F"), Known(5, "G"), Known(5, "H", HashType.Vlt) },
                new ResultsListOptions { GroupByHashes = groupByHashes, IgnoreUnmatching = ignoreUnmatching });

            Assert.Equal(expected, resultsList.CollidingStrings);
        }

        [Theory]
        [MemberData(nameof(InstancesToShowUniqueCollidingStrings))]
        public void ShouldShowOnlyTheUniqueStringsOfHashesAndTypesThatCollide(bool groupByHashes, string[] expected)
        {
            var resultsList = new ResultsList();

            resultsList.Build(new[] { Known(1, "A"), Known(1, "A"), Known(2, "C"), Known(3, "D"), Known(3, "E", HashType.Vlt), Known(4, "F"), Known(4, "G", HashType.Vlt), Unresolved(5, "HASH_UNRESOLVED", null), Known(1, "B"), Known(4, "H") },
                new ResultsListOptions { GroupByHashes = groupByHashes, ShowUniqueCollidingStrings = true });

            Assert.Equal(expected, Joined(resultsList));
            Assert.Equal(4, resultsList.CollidingStrings);
        }

        [Theory]
        [MemberData(nameof(InstancesToSeparateOrIgnoreUnmatchingStrings))]
        public void ShouldSeparateOrIgnoreStringsThatDoNotStartWithTheKnownStart(bool separateUnmatching, bool ignoreUnmatching, string[] expected)
        {
            var resultsList = new ResultsList();

            resultsList.Build(new[]
            {
                Unresolved(1, "XW_1L", "XW_1L"),
                Known(1, "XW_1LA"),
                Known(1, "TRN_X"),
                Known(1, "XW_1LB"),
                Known(1, "xw_1lc"),
            }, new ResultsListOptions { GroupByHashes = true, SeparateUnmatching = separateUnmatching, IgnoreUnmatching = ignoreUnmatching });

            Assert.Equal(expected, Joined(resultsList));
        }

        [Theory]
        [MemberData(nameof(InstancesToFilterByHashTypesAndStatuses))]
        public void ShouldShowOnlyTheResultsOfTheShownHashTypesAndStatuses(bool groupByHashes, HashType hiddenHashTypes, HashStatus[] hiddenStatuses, string[] expected, int[] expectedCounts)
        {
            var resultsList = new ResultsList();

            resultsList.Build(new[] { Known(1, "A"), Known(1, "B", HashType.Vlt), Unresolved(2, "HASH_UNRESOLVED", null), Unknown(3), Known(2, "C") },
                new ResultsListOptions { GroupByHashes = groupByHashes, HiddenHashTypes = hiddenHashTypes, HiddenStatuses = new HashSet<HashStatus>(hiddenStatuses) });

            Assert.Equal(expected, Joined(resultsList));
            Assert.Equal(expectedCounts, Enum.GetValues<HashStatus>().Select(resultsList.CountOf));
        }

        [Fact]
        public void ShouldKeepUsingTheKnownStartsOfHiddenUnresolvedHashes()
        {
            var resultsList = new ResultsList();

            resultsList.Build(new[] { Known(1, "XW_A"), Known(1, "TRN_B"), Unresolved(1, "XW_", "XW_"), Known(2, "TRN_C"), Unresolved(2, "XW_", "XW_"), Unresolved(3, "HASH_UNRESOLVED", null) },
                new ResultsListOptions { GroupByHashes = true, IgnoreUnmatching = true, HiddenStatuses = new HashSet<HashStatus> { HashStatus.Unresolved }, SortColumn = ResultsColumn.String });

            Assert.Equal(new[] { "0x00000001 - XW_A" }, Joined(resultsList));
            Assert.Equal(new[] { 0, 0, 1 }, Enum.GetValues<HashStatus>().Select(resultsList.CountOf));

            resultsList.Build(new[] { Known(1, "TRN_A"), Unresolved(1, "XW_", "XW_"), Known(2, "B"), Known(1, "XW_C") },
                new ResultsListOptions { GroupByHashes = true, SeparateUnmatching = true, HiddenStatuses = new HashSet<HashStatus> { HashStatus.Unresolved } });

            Assert.Equal(new[] { "0x00000001 - XW_C", "0x00000001 - TRN_A", "0x00000002 - B" }, Joined(resultsList));
        }

        [Fact]
        public void ShouldExpandAndCollapseGroups()
        {
            var resultsList = BuildGrouped();

            Assert.Equal(new[] { "1 [+] (2)|0x00000001|BIN|Known||A", "2|0x00000002|BIN|Known||C" }, Texts(resultsList));

            Assert.True(resultsList.Toggle(0));
            Assert.Equal(new[] { "1 [-] (2)|0x00000001|BIN|Known||A", "    1|0x00000001|BIN|Known||    A", "    2|0x00000001|BIN|Known||    B", "2|0x00000002|BIN|Known||C" }, Texts(resultsList));

            Assert.True(resultsList.Collapse(2, out var headerRow));
            Assert.Equal(0, headerRow);
            Assert.Equal(2, resultsList.Rows.Count);
            Assert.False(resultsList.Toggle(1));
        }

        [Fact]
        public void ShouldNumberRowsKeepExtraUnresolvedAsChildrenAndMarkTheOnesWithInfo()
        {
            var results = new[] { Unresolved(1, "X", null, "meta"), Known(1, "A"), Unresolved(1, "Y", null, "other"), Known(2, "B") };
            var resultsList = new ResultsList();

            resultsList.Build(results, new ResultsListOptions { GroupByHashes = true });
            resultsList.Toggle(0);

            Assert.Equal(new[] { "1* [-] (2)|X|meta", "    1|    A|", "    2*|    Y|other", "2|B|" }, Enumerable.Range(0, resultsList.Rows.Count)
                .Select(row => $"{resultsList.GetRowText(row)}|{resultsList.GetCellText(row, ResultsColumn.String)}|{resultsList.GetCellText(row, ResultsColumn.Info)}"));

            resultsList.Build(results, new ResultsListOptions());

            Assert.Equal(new[] { "1*", "2", "3*", "4" }, Enumerable.Range(0, resultsList.Rows.Count).Select(resultsList.GetRowText));
            Assert.Equal(new[] { 2 }, resultsList.FindAll("oth", StringComparison.Ordinal));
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
        public void ShouldWriteOneLinePerResultOfTheRowsWithTheGivenColumns()
        {
            var resultsList = BuildGrouped();
            var columns = new[] { ResultsColumn.Hash, ResultsColumn.Type, ResultsColumn.String };

            Assert.Equal(new[] { "0x00000001 :: BIN :: A", "0x00000001 :: BIN :: B", "0x00000002 :: BIN :: C" }, resultsList.GetLines(columns));

            resultsList.Toggle(0);

            Assert.Equal(new[] { "0x00000001 :: BIN :: A", "0x00000002 :: BIN :: C" }, resultsList.GetLines(new[] { 3, 1, 0 }, columns));
        }

        [Fact]
        public void ShouldCopyColumnsOfTheSelectedRows()
        {
            var resultsList = BuildGrouped();

            Assert.Equal(new[] { "0x00000001", "0x00000002" }, resultsList.GetHashes(new[] { 1, 0 }));
            Assert.Equal(new[] { "A", "B", "C" }, resultsList.GetStrings(new[] { 0, 1 }));
            Assert.Equal(new[] { "BIN", "BIN" }, resultsList.GetTypes(new[] { 1, 0 }));
            Assert.Equal(new[] { "Known", "Known" }, resultsList.GetStatuses(new[] { 1, 0 }));

            resultsList.Toggle(0);

            Assert.Equal(new[] { "A" }, resultsList.GetStrings(new[] { 0, 1 }));
        }

        [Fact]
        public void ShouldCopyGroupValuesOfTheSelectedHeaders()
        {
            var resultsList = new ResultsList();

            resultsList.Build(new[] { Known(1, "A"), Known(1, "B"), Unresolved(1, "X", null, "meta"), Known(2, "C"), Known(3, "D"), Known(3, "E") }, new ResultsListOptions { GroupByHashes = true });

            Assert.True(resultsList.HasGroupHeader(new[] { 0, 2 }));
            Assert.False(resultsList.HasGroupHeader(new[] { 1 }));
            Assert.Equal(new[] { "X", "C", "D" }, resultsList.GetHeaderStrings(new[] { 0, 1, 2 }));
            Assert.Equal(new[] { "X", "A", "B", "C", "D", "E" }, resultsList.GetGroupStrings(new[] { 0, 1, 2 }));
            Assert.Equal(new[] { "X / A / B", "C", "D / E" }, resultsList.GetJoinedGroupStrings(new[] { 0, 1, 2 }));

            resultsList.Toggle(0);

            Assert.Equal(new[] { "X", "A" }, resultsList.GetHeaderStrings(new[] { 0, 1 }));
            Assert.Equal(new[] { "X", "A", "B" }, resultsList.GetGroupStrings(new[] { 0, 1 }));
            Assert.Equal(new[] { "X / A / B" }, resultsList.GetJoinedGroupStrings(new[] { 0, 1 }));
            Assert.Equal(new[] { "A", "B" }, resultsList.GetGroupStrings(new[] { 1, 2 }));

            Assert.True(resultsList.Expand(4));
            Assert.Equal("E", resultsList.GetCellText(6, ResultsColumn.String).Trim());
            Assert.True(resultsList.Collapse(6, out var headerRow));
            Assert.Equal((4, 5), (headerRow, resultsList.Rows.Count));
        }

        [Fact]
        public void ShouldGroupHashTypesTogetherAndJoinTheirDisplayNames()
        {
            var resultsList = new ResultsList();

            resultsList.Build(new[] { Known(1, "A"), Known(1, "B", HashType.Vlt), Known(1, "C", HashType.Vlt64), Known(1, "D") }, new ResultsListOptions { GroupByHashes = true });

            Assert.Equal(new[] { "0x00000001 - A / B / D", "0x0000000000000001 - C" }, Joined(resultsList));
            Assert.Equal("BIN|VLT", resultsList.GetCellText(0, ResultsColumn.Type));

            resultsList.Toggle(0);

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
            return Enumerable.Range(0, resultsList.Rows.Count).Select(row => string.Join("|", new[] { resultsList.GetRowText(row) }
                .Concat(Enum.GetValues<ResultsColumn>().Select(column => resultsList.GetCellText(row, column)))));
        }

        private static IEnumerable<string> Joined(ResultsList resultsList)
        {
            return Enumerable.Range(0, resultsList.Rows.Count)
                .Where(row => resultsList.Rows[row].IsHeader)
                .Select(row => resultsList.GetHashes(new[] { row })[0] + " - " + resultsList.GetJoinedGroupStrings(new[] { row })[0]);
        }

        private static RaiderResult Known(ulong hash, string value, HashType hashType = HashType.Bin)
        {
            return new RaiderResult { Hash = hash, Value = value, Status = HashStatus.Known, HashType = hashType };
        }

        private static RaiderResult Unknown(ulong hash)
        {
            return new RaiderResult { Hash = hash, Value = "HASH_UNKNOWN", Status = HashStatus.Unknown, HashType = HashType.Bin };
        }

        private static RaiderResult Unresolved(ulong hash, string value, string knownStart, string info = null)
        {
            return new RaiderResult { Hash = hash, Value = value, KnownStart = knownStart, Info = info, Status = HashStatus.Unresolved, HashType = HashType.Bin };
        }
    }
}
