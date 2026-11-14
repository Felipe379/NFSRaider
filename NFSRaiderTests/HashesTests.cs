using NFSRaider.Helpers;
using System.Collections.Generic;
using Xunit;

namespace NFSRaiderTests
{
    public class HashesTests
    {
        public static IEnumerable<object[]> InstancesToValidateHashCorrectly => new List<object[]>
        {
            new object[] { "0x1BC0", true, 16, true },
            new object[] { "1BC0", false, 16, true },
            new object[] { "0x123456789", false, 16, false },
            new object[] { "0x123456789", true, 16, true },
            new object[] { "0x12345678901234567", true, 16, false },
            new object[] { "0xZZ", false, 16, false },
            new object[] { "", false, 16, false },
            new object[] { "4294967295", false, 10, true },
            new object[] { "4294967296", false, 10, false },
            new object[] { "18446744073709551615", true, 10, true },
            new object[] { "18446744073709551616", true, 10, false },
            new object[] { "0d123", false, 10, true },
            new object[] { "37777777777", false, 8, true },
            new object[] { "40000000000", false, 8, false },
            new object[] { "0o17", false, 8, true },
            new object[] { "0b101", false, 2, true },
        };

        public static IEnumerable<object[]> InstancesToParseHashCorrectly => new List<object[]>
        {
            new object[] { "1BC0", 16, 0x1BC0UL },
            new object[] { "0x1BC0", 16, 0x1BC0UL },
            new object[] { "0X1BC0", 16, 0x1BC0UL },
            new object[] { "0B12", 16, 0xB12UL },
            new object[] { "0d123", 10, 123UL },
            new object[] { "0D123", 10, 123UL },
            new object[] { "0o17", 8, 15UL },
            new object[] { "0b101", 2, 5UL },
        };

        public static IEnumerable<object[]> InstancesToClassifyHashByLength => new List<object[]>
        {
            new object[] { "ABCDEF12", true, false },
            new object[] { "0000000000001BC0", false, true },
        };

        public static IEnumerable<object[]> InstancesToReverseHashCorrectly => new List<object[]>
        {
            new object[] { "0x11223344", false, 0x44332211UL },
            new object[] { "0x1122334455667788", true, 0x8877665544332211UL },
        };

        [Theory]
        [MemberData(nameof(InstancesToValidateHashCorrectly))]
        public void ShouldValidateHashCorrectly(string hash, bool isHash64, int numericBase, bool expected)
        {
            Assert.Equal(expected, Hashes.IsValidHash(hash, isHash64, numericBase));
        }

        [Theory]
        [MemberData(nameof(InstancesToParseHashCorrectly))]
        public void ShouldParseHashCorrectly(string hash, int numericBase, ulong expected)
        {
            Assert.Equal(expected, Hashes.Parse(hash, numericBase));
        }

        [Theory]
        [MemberData(nameof(InstancesToClassifyHashByLength))]
        public void ShouldClassifyHashByLength(string hash, bool expectedHash32, bool expectedHash64)
        {
            Assert.Equal(expectedHash32, Hashes.IsHash32(hash, 16));
            Assert.Equal(expectedHash64, Hashes.IsHash64(hash, 16));
        }

        [Theory]
        [MemberData(nameof(InstancesToReverseHashCorrectly))]
        public void ShouldReverseHashCorrectly(string hash, bool isHash64, ulong expected)
        {
            Assert.Equal(expected, Hashes.Reverse(hash, isHash64, 16));
        }
    }
}
