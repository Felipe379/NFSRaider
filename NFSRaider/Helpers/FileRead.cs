using System;
using System.Collections.Generic;
using System.IO;

namespace NFSRaider.Helpers
{
    public static class FileRead
    {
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

        public static HashSet<string> ReadFiles(IEnumerable<string> files)
        {
            var keys = new HashSet<string>();

            foreach (var file in files)
            {
                var lines = File.ReadAllLines(file);
                keys.UnionWith(lines);
            }

            return keys;
        }
    }
}
