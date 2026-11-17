using NFSRaider.Enums;
using NFSRaider.Raider.Model;
using System;
using System.Buffers.Binary;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace NFSRaider.Helpers
{
    public static class FileRead
    {
        private const int CancellationCheckMask = 0xFFFF;
        private const int ChunkSize = 1 << 20;

        private static ConcurrentDictionary<string, (DateTime LastWrite, long Length, string[] Lines)> LinesCache { get; } =
            new ConcurrentDictionary<string, (DateTime LastWrite, long Length, string[] Lines)>();

        public static ulong[] ReadFile(string filePath, long startOffset, long endOffset, bool isHash64, IReadOnlyList<FileLayoutField> layout, CancellationToken cancellationToken = default)
        {
            var hashSize = isHash64 ? sizeof(ulong) : sizeof(uint);

            if (layout == null || layout.Count == 0)
                layout = new[] { new FileLayoutField { Type = FileLayoutFieldType.Read } };

            var hashOffsets = new List<long>();
            long recordSize = 0;

            try
            {
                checked
                {
                    foreach (var field in layout)
                    {
                        if (field.Type == FileLayoutFieldType.Read)
                        {
                            hashOffsets.Add(recordSize);
                            recordSize += hashSize;
                        }
                        else
                        {
                            recordSize += field.Size;
                        }
                    }
                }
            }
            catch (OverflowException)
            {
                return Array.Empty<ulong>();
            }

            if (recordSize <= 0 || hashOffsets.Count == 0)
                return Array.Empty<ulong>();

            using (var fileStream = File.OpenRead(filePath))
            {
                endOffset = startOffset >= endOffset || endOffset > fileStream.Length ? fileStream.Length : endOffset;

                if (startOffset >= endOffset)
                    return Array.Empty<ulong>();

                var recordCount = (endOffset - startOffset) / recordSize;

                if (recordCount == 0)
                    return Array.Empty<ulong>();

                var arrayOfHashes = new ulong[recordCount * hashOffsets.Count];

                if (recordSize > ChunkSize)
                    ReadSparse(fileStream, startOffset, recordSize, recordCount, hashOffsets, isHash64, arrayOfHashes, cancellationToken);
                else
                    ReadChunked(fileStream, startOffset, (int)recordSize, recordCount, hashOffsets, isHash64, arrayOfHashes, cancellationToken);

                return arrayOfHashes;
            }
        }

        private static void ReadChunked(FileStream fileStream, long startOffset, int recordSize, long recordCount, List<long> hashOffsets, bool isHash64, ulong[] arrayOfHashes, CancellationToken cancellationToken)
        {
            var recordsPerChunk = Math.Max(1, ChunkSize / recordSize);
            var buffer = new byte[(int)Math.Min(recordCount, recordsPerChunk) * recordSize];
            var index = 0;

            fileStream.Seek(startOffset, SeekOrigin.Begin);
            for (var remaining = recordCount; remaining > 0;)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var records = (int)Math.Min(remaining, recordsPerChunk);
                var chunk = buffer.AsSpan(0, records * recordSize);

                fileStream.ReadExactly(chunk);

                for (var recordStart = 0; recordStart < chunk.Length; recordStart += recordSize)
                {
                    if (isHash64)
                    {
                        foreach (var hashOffset in hashOffsets)
                            arrayOfHashes[index++] = BinaryPrimitives.ReadUInt64LittleEndian(chunk.Slice(recordStart + (int)hashOffset));
                    }
                    else
                    {
                        foreach (var hashOffset in hashOffsets)
                            arrayOfHashes[index++] = BinaryPrimitives.ReadUInt32LittleEndian(chunk.Slice(recordStart + (int)hashOffset));
                    }
                }

                remaining -= records;
            }
        }

        private static void ReadSparse(FileStream fileStream, long startOffset, long recordSize, long recordCount, List<long> hashOffsets, bool isHash64, ulong[] arrayOfHashes, CancellationToken cancellationToken)
        {
            Span<byte> hashBytes = stackalloc byte[sizeof(ulong)];
            var hashSize = isHash64 ? sizeof(ulong) : sizeof(uint);
            var handle = fileStream.SafeFileHandle;
            var index = 0;

            for (long loop = 0; loop < recordCount; ++loop)
            {
                cancellationToken.ThrowIfCancellationRequested();

                foreach (var hashOffset in hashOffsets)
                {
                    if (RandomAccess.Read(handle, hashBytes[..hashSize], startOffset + loop * recordSize + hashOffset) != hashSize)
                        throw new EndOfStreamException();

                    arrayOfHashes[index++] = isHash64
                        ? BinaryPrimitives.ReadUInt64LittleEndian(hashBytes)
                        : BinaryPrimitives.ReadUInt32LittleEndian(hashBytes);
                }
            }
        }

        public static HashSet<string> ReadFiles(IEnumerable<string> files, CancellationToken cancellationToken = default)
        {
            var keys = new HashSet<string>();
            var lineCount = 0;

            foreach (var file in files)
            {
                foreach (var line in File.ReadLines(file))
                {
                    if ((++lineCount & CancellationCheckMask) == 0)
                        cancellationToken.ThrowIfCancellationRequested();

                    keys.Add(line);
                }
            }

            cancellationToken.ThrowIfCancellationRequested();

            return keys;
        }

        public static string[] ReadAllLinesCached(string file)
        {
            var info = new FileInfo(file);

            if (LinesCache.TryGetValue(file, out var cached) && cached.LastWrite == info.LastWriteTimeUtc && cached.Length == info.Length)
                return cached.Lines;

            var lines = File.ReadAllLines(file);
            LinesCache[file] = (info.LastWriteTimeUtc, info.Length, lines);

            return lines;
        }
    }
}
