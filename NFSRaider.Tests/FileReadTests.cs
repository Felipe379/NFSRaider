using NFSRaider.Enums;
using NFSRaider.Helpers;
using NFSRaider.Raider.Model;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Xunit;

namespace NFSRaider.Tests
{
    public class FileReadTests
    {
        private static readonly byte[] Bytes = { 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08, 0x09, 0x0A };

        private static FileLayoutField Read() => new FileLayoutField { Type = FileLayoutFieldType.Read };

        private static FileLayoutField Skip(long size) => new FileLayoutField { Type = FileLayoutFieldType.Skip, Size = size };

        public static IEnumerable<object[]> InstancesToReadFileCorrectly => new List<object[]>
        {
            new object[] { 0L, 0L, false, Array.Empty<FileLayoutField>(), new[] { 0x04030201UL, 0x08070605UL } },
            new object[] { 2L, 10L, false, Array.Empty<FileLayoutField>(), new[] { 0x06050403UL, 0x0A090807UL } },
            new object[] { 4L, 100L, false, Array.Empty<FileLayoutField>(), new[] { 0x08070605UL } },
            new object[] { 12L, 0L, false, Array.Empty<FileLayoutField>(), Array.Empty<ulong>() },
            new object[] { 0L, 0L, true, Array.Empty<FileLayoutField>(), new[] { 0x0807060504030201UL } },
            new object[] { 0L, 0L, false, new[] { Skip(1), Read() }, new[] { 0x05040302UL, 0x0A090807UL } },
            new object[] { 0L, 0L, false, new[] { Read(), Skip(1) }, new[] { 0x04030201UL, 0x09080706UL } },
            new object[] { 2L, 0L, false, new[] { Read(), Skip(1) }, new[] { 0x06050403UL } },
            new object[] { 0L, 0L, false, new[] { Read(), Skip(2) }, new[] { 0x04030201UL } },
            new object[] { 0L, 0L, true, new[] { Read(), Skip(2) }, new[] { 0x0807060504030201UL } },
            new object[] { 0L, 0L, false, new[] { Read(), Skip(3), Read(), Skip(2) }, Array.Empty<ulong>() },
            new object[] { 0L, 0L, false, new[] { Read(), Skip(0x7FFFFFFF) }, Array.Empty<ulong>() },
            new object[] { 0L, 0L, false, new[] { Skip(0x7FFFFFFFFFFFFFF0), Skip(0x7FFFFFFFFFFFFFF0), Read() }, Array.Empty<ulong>() },
        };

        [Theory]
        [MemberData(nameof(InstancesToReadFileCorrectly))]
        public void ShouldReadFileCorrectly(long startOffset, long endOffset, bool isHash64, FileLayoutField[] layout, ulong[] expected)
        {
            var file = Path.GetTempFileName();

            try
            {
                File.WriteAllBytes(file, Bytes);

                var actual = FileRead.ReadFile(file, startOffset, endOffset, isHash64, layout);

                Assert.Equal(expected, actual);
            }
            finally
            {
                File.Delete(file);
            }
        }

        [Fact]
        public void ShouldReadHashesFromRecordsBiggerThanTheChunk()
        {
            var file = Path.GetTempFileName();
            const int skipSize = 0x100000;
            var bytes = new byte[2 * (skipSize + sizeof(uint))];
            BinaryPrimitives.WriteUInt32LittleEndian(bytes.AsSpan(0), 0x11111111);
            BinaryPrimitives.WriteUInt32LittleEndian(bytes.AsSpan(skipSize + sizeof(uint)), 0x22222222);

            try
            {
                File.WriteAllBytes(file, bytes);

                var actual = FileRead.ReadFile(file, 0, 0, false, new[] { Read(), Skip(skipSize) });

                Assert.Equal(new[] { 0x11111111UL, 0x22222222UL }, actual);
            }
            finally
            {
                File.Delete(file);
            }
        }

        [Fact]
        public void ShouldStopReadingHashesWhenCancelled()
        {
            var file = Path.GetTempFileName();
            using var cancellationTokenSource = new CancellationTokenSource();
            cancellationTokenSource.Cancel();

            try
            {
                File.WriteAllBytes(file, Bytes);

                Assert.ThrowsAny<OperationCanceledException>(() => FileRead.ReadFile(file, 0, 0, false, Array.Empty<FileLayoutField>(), cancellationTokenSource.Token));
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
