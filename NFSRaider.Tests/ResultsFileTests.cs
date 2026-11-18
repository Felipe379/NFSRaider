using NFSRaider;
using NFSRaider.Enums;
using NFSRaider.Hash;
using NFSRaider.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace NFSRaiderTests
{
    public class ResultsFileTests
    {
        public static IEnumerable<object[]> InstancesToSkipInvalidLines => new List<object[]>
        {
            new object[] { "0x00000001 ::  :: info", ResultsFileSkip.WithoutType },
            new object[] { "0x00000001 :: BIN|XYZ :: info", ResultsFileSkip.InvalidType },
            new object[] { "0x00000001 :: BIN|VLT64 :: info", ResultsFileSkip.MixedWidths },
            new object[] { "0x1FFFFFFFF :: BIN :: info", ResultsFileSkip.InvalidHash },
            new object[] { " :: BIN :: info :: HASH_UNRESOLVED", ResultsFileSkip.WithoutHashAndString },
        };

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void ShouldReadBackTheSavedResults(bool reverseHashes)
        {
            var bin = HashFactory.GetHashType(HashType.Bin);
            var vlt64 = HashFactory.GetHashType(HashType.Vlt64);
            var results = new[]
            {
                Result(bin.Hash("CAR_HOOD"), "CAR_HOOD", HashStatus.Known, HashType.Bin),
                Result(0x12345678, "XW_", HashStatus.Unresolved, HashType.Bin, "XW_", "TRUNCATED"),
                Result(0x12345678, "HASH_UNRESOLVED", HashStatus.Unresolved, HashType.Bin, info: "MACRO FROM \"COST__ \""),
                Result(0xABCDEF01, "HASH_UNKNOWN", HashStatus.Unknown, HashType.Vlt),
                Result(vlt64.Hash("x :: y "), "x :: y ", HashStatus.Known, HashType.Vlt64),
                Result(bin.Hash(string.Empty), string.Empty, HashStatus.Known, HashType.Bin),
            };
            var resultsList = new ResultsList();
            resultsList.Build(results, new ResultsListOptions { GroupByHashes = true, ReverseHashes = reverseHashes });

            var columns = Enum.GetValues<ResultsColumn>();
            var lines = resultsList.GetLines(columns);
            lines.Insert(0, ResultsFile.Header(columns));

            var summary = new ResultsFileSummary();
            var actual = ResultsFile.Read(lines, NumericBase.Decimal, reverseHashes, summary);

            Assert.Equal(results.Select(Fields), actual.Select(Fields));
            Assert.Equal((6, 6, 1), (summary.Lines, summary.Results, summary.KnownStarts));
            Assert.Empty(summary.Skipped);
        }

        [Fact]
        public void ShouldResolveEachLineByItsHeaderTypesHashAndString()
        {
            var binHash = HashFactory.GetHashType(HashType.Bin).Hash("ABC");
            var vltHash = HashFactory.GetHashType(HashType.Vlt).Hash("ABC");
            var lines = new[]
            {
                "# comment",
                "",
                ":Type :: String:",
                "BIN|VLT :: ABC",
                ":Hash :: Type:",
                $"0d{binHash:D10} :: BIN",
                "0d234ABC :: VLT",
                " 0d11 :: BIN ",
                ":Hash :: Type :: String:",
                "0x1234ABCD :: BIN :: ",
            };

            var summary = new ResultsFileSummary();
            var actual = ResultsFile.Read(lines, NumericBase.Hexadecimal, false, summary);

            var expected = new[]
            {
                Result(binHash, "ABC", HashStatus.Known, HashType.Bin),
                Result(vltHash, "ABC", HashStatus.Known, HashType.Vlt),
                Result(binHash, "HASH_UNRESOLVED", HashStatus.Unresolved, HashType.Bin),
                Result(0x0D234ABC, "HASH_UNRESOLVED", HashStatus.Unresolved, HashType.Vlt),
                Result(11, "HASH_UNRESOLVED", HashStatus.Unresolved, HashType.Bin),
                Result(0x1234ABCD, "HASH_UNRESOLVED", HashStatus.Unresolved, HashType.Bin),
            };

            Assert.Equal(expected.Select(Fields), actual.Select(Fields));
            Assert.Equal((5, 6, 0), (summary.Lines, summary.Results, summary.KnownStarts));
        }

        [Theory]
        [MemberData(nameof(InstancesToSkipInvalidLines))]
        public void ShouldSkipInvalidLines(string line, ResultsFileSkip expected)
        {
            var summary = new ResultsFileSummary();

            var actual = ResultsFile.Read(new[] { line, ":Hash :: Type :: Info :: String:", line }, NumericBase.Hexadecimal, false, summary);

            Assert.Empty(actual);
            Assert.Equal(new Dictionary<ResultsFileSkip, int> { { ResultsFileSkip.WithoutHeader, 1 }, { expected, 1 } }, summary.Skipped);
        }

        [Theory]
        [InlineData(0xABUL, false, NumericBase.Hexadecimal, "0x000000AB")]
        [InlineData(0xABUL, true, NumericBase.Hexadecimal, "0x00000000000000AB")]
        [InlineData(10UL, false, NumericBase.Decimal, "0d0000000010")]
        public void ShouldFormatHashText(ulong hash, bool isHash64, NumericBase numericBase, string expected)
        {
            Assert.Equal(expected, ResultsFile.HashText(hash, isHash64, numericBase));
        }

        [Fact]
        public void ShouldFormatLineInTheGivenColumnOrder()
        {
            var result = new RaiderResult { Hash = 1, HashType = HashType.VltBin, Status = HashStatus.Known, Info = "i", Value = "a b" };

            Assert.Equal("a b :: VLT(BIN) :: i :: 0x00000001", ResultsFile.Line(result, new[] { ResultsColumn.String, ResultsColumn.Type, ResultsColumn.Info, ResultsColumn.Hash }, "0x00000001"));
        }

        private static RaiderResult Result(ulong hash, string value, HashStatus status, HashType hashType, string knownStart = null, string info = null)
        {
            return new RaiderResult { Hash = hash, Value = value, Status = status, HashType = hashType, KnownStart = knownStart, Info = info };
        }

        private static (ulong, string, HashStatus, HashType, string, string) Fields(RaiderResult result)
        {
            return (result.Hash, result.Value, result.Status, result.HashType, result.KnownStart, result.Info);
        }
    }
}
