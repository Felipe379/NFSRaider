using NFSRaider.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace NFSRaider.Tests
{
    public class ExtensionsTests
    {
        public static IEnumerable<object[]> InstancesToSplitTextCorrectly => new List<object[]>
        {
            new object[] { "a,b", new[] { "a", "b" } },
            new object[] { @"a\,b", new[] { "a,b" } },
            new object[] { @"a\\,b", new[] { @"a\", "b" } },
            new object[] { @"\a", new[] { "a" } },
            new object[] { "a,", new[] { "a", "" } },
            new object[] { ",a", new[] { "", "a" } },
            new object[] { "a,,b", new[] { "a", "", "b" } },
            new object[] { "", new[] { "" } },
            new object[] { @"a\", new[] { @"a\" } },
            new object[] { @"a\\\,b", new[] { @"a\,b" } },
        };

        public static IEnumerable<object[]> InstancesToSplitByNewLinesLikeCommas => new List<object[]>
        {
            new object[] { "a\r\nb\nc\rd", new[] { "a", "b", "c", "d" } },
            new object[] { "a\r\n\r\nb", new[] { "a", "", "b" } },
            new object[] { "a\r\n", new[] { "a", "" } },
            new object[] { "a,\r\nb", new[] { "a", "", "b" } },
            new object[] { @"a\,b" + "\r\nc", new[] { "a,b", "c" } },
        };

        [Theory]
        [MemberData(nameof(InstancesToSplitTextCorrectly))]
        public void ShouldSplitTextCorrectly(string text, string[] expected)
        {
            var actual = text.SplitBy(new[] { ',' }, '\\').ToArray();

            Assert.Equal(expected, actual);
        }

        [Theory]
        [MemberData(nameof(InstancesToSplitByNewLinesLikeCommas))]
        public void ShouldSplitByNewLinesLikeCommas(string text, string[] expected)
        {
            var actual = text.SplitBy(new[] { ',', '\r', '\n' }, '\\').ToArray();

            Assert.Equal(expected, actual);
        }

        [Fact]
        public void ShouldRemoveEmptyEntriesWhenSplitting()
        {
            var actual = "a,,b,".SplitBy(new[] { ',' }, '\\', StringSplitOptions.RemoveEmptyEntries).ToArray();

            Assert.Equal(new[] { "a", "b" }, actual);
        }
    }
}
