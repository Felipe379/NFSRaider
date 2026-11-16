using NFSRaider.Helpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Xunit;

namespace NFSRaiderTests
{
    public class FileReadTests
    {
        private static readonly byte[] Bytes = { 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08, 0x09, 0x0A };

        public static IEnumerable<object[]> InstancesToReadFileCorrectly => new List<object[]>
        {
            new object[] { 0L, 0L, false, new[] { 0x04030201UL, 0x08070605UL } },
            new object[] { 2L, 10L, false, new[] { 0x06050403UL, 0x0A090807UL } },
            new object[] { 4L, 100L, false, new[] { 0x08070605UL } },
            new object[] { 12L, 0L, false, Array.Empty<ulong>() },
            new object[] { 0L, 0L, true, new[] { 0x0807060504030201UL } },
        };

        [Theory]
        [MemberData(nameof(InstancesToReadFileCorrectly))]
        public void ShouldReadFileCorrectly(long startOffset, long endOffset, bool isHash64, ulong[] expected)
        {
            var file = Path.GetTempFileName();

            try
            {
                File.WriteAllBytes(file, Bytes);

                var actual = FileRead.ReadFile(file, startOffset, endOffset, isHash64);

                Assert.Equal(expected, actual);
            }
            finally
            {
                File.Delete(file);
            }
        }

        [Fact]
        public void ShouldRereadCachedLinesWhenFileChanges()
        {
            var file = Path.GetTempFileName();

            try
            {
                File.WriteAllLines(file, new[] { "a" });
                var first = FileRead.ReadAllLinesCached(file);
                var second = FileRead.ReadAllLinesCached(file);

                File.WriteAllLines(file, new[] { "b", "c" });
                var third = FileRead.ReadAllLinesCached(file);

                Assert.Equal(new[] { "a" }, first);
                Assert.Same(first, second);
                Assert.Equal(new[] { "b", "c" }, third);
            }
            finally
            {
                File.Delete(file);
            }
        }

        [Fact]
        public void ShouldMergeLinesFromMultipleFiles()
        {
            var firstFile = Path.GetTempFileName();
            var secondFile = Path.GetTempFileName();

            try
            {
                File.WriteAllLines(firstFile, new[] { "a", "b" });
                File.WriteAllLines(secondFile, new[] { "b", "c", "" });

                var actual = FileRead.ReadFiles(new[] { firstFile, secondFile });

                Assert.Equal(new[] { "", "a", "b", "c" }, actual.OrderBy(v => v, StringComparer.Ordinal));
            }
            finally
            {
                File.Delete(firstFile);
                File.Delete(secondFile);
            }
        }

        [Fact]
        public void ShouldStopReadingFilesWhenCancelled()
        {
            var file = Path.GetTempFileName();
            using var cancellationTokenSource = new CancellationTokenSource();
            cancellationTokenSource.Cancel();

            try
            {
                File.WriteAllLines(file, new[] { "a", "b" });

                Assert.ThrowsAny<OperationCanceledException>(() => FileRead.ReadFiles(new[] { file }, cancellationTokenSource.Token));
            }
            finally
            {
                File.Delete(file);
            }
        }
    }
}
