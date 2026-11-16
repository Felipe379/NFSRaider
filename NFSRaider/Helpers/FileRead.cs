using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace NFSRaider.Helpers
{
    public static class FileRead
    {
        private const int CancellationCheckMask = 0xFFFF;

        private static ConcurrentDictionary<string, (DateTime LastWrite, long Length, string[] Lines)> LinesCache { get; } =
            new ConcurrentDictionary<string, (DateTime LastWrite, long Length, string[] Lines)>();

        public static ulong[] ReadFile(string filePath, long startOffset, long endOffset, bool isHash64)
        {
            var hashSize = isHash64 ? sizeof(ulong) : sizeof(uint);

            using (var fileStream = File.OpenRead(filePath))
            {
                endOffset = startOffset >= endOffset || endOffset > fileStream.Length ? fileStream.Length : endOffset;

                if (startOffset >= endOffset)
                    return Array.Empty<ulong>();

                var arrayOfHashes = new ulong[(endOffset - startOffset) / hashSize];

                fileStream.Seek(startOffset, SeekOrigin.Begin);
                using (var br = new BinaryReader(fileStream))
                {
                    for (int loop = 0; loop < arrayOfHashes.Length; ++loop)
                    {
                        arrayOfHashes[loop] = isHash64 ? br.ReadUInt64() : br.ReadUInt32();
                    }
                }

                return arrayOfHashes;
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
