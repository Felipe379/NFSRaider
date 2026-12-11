using NFSRaider.Hash;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.X86;

namespace NFSRaider.Raider.Search
{
    public abstract class LaneTable
    {
        public const long MaxBytes = 64L << 20;
        protected const int BlockWords = 3;

        protected int[] ItemLengths { get; }
        protected int[][][] Batches { get; }
        protected int[][] Blocks { get; }
        protected int[][] Rows { get; }
        protected int RowsCount { get; }

        public int Count { get; }

        protected LaneTable(byte[][] items, int blockLength, int laneCount)
        {
            Count = items.Length;
            ItemLengths = items.Select(item => item.Length).ToArray();
            Batches = new int[blockLength][][];
            Blocks = new int[blockLength][];
            Rows = new int[blockLength][];

            for (int rest = 0; rest < blockLength; rest++)
            {
                var restLength = rest;
                Batches[rest] = Enumerable.Range(0, items.Length)
                    .GroupBy(item => (restLength + ItemLengths[item]) / blockLength)
                    .OrderBy(group => group.Key)
                    .SelectMany(group => group.Chunk(laneCount))
                    .ToArray();
                Blocks[rest] = Batches[rest].Select(batch => (restLength + ItemLengths[batch[0]]) / blockLength).ToArray();
                Rows[rest] = new int[Batches[rest].Length];

                for (int batch = 0; batch < Batches[rest].Length; batch++)
                {
                    Rows[rest][batch] = RowsCount;
                    RowsCount += RowsPerBatch(Blocks[rest][batch]);
                }
            }
        }

        public static bool IsCpuSupported => Avx2.IsSupported;

        public static bool IsSupported(HashFactory hashFactory)
        {
            return IsCpuSupported && (hashFactory is Vlt || hashFactory is Vlt64);
        }

        public static int GetLaneCount(HashFactory hashFactory)
        {
            return hashFactory is Vlt ? VltLaneTable.LaneCount : Vlt64LaneTable.LaneCount;
        }

        public static bool CanCreate(HashFactory hashFactory, IEnumerable<int> itemLengths)
        {
            if (!IsSupported(hashFactory))
                return false;

            return hashFactory is Vlt
                ? EstimateBytes(itemLengths, VltLaneTable.BlockLength, VltLaneTable.LaneCount, VltLaneTable.WordSize) <= MaxBytes
                : EstimateBytes(itemLengths, Vlt64LaneTable.BlockLength, Vlt64LaneTable.LaneCount, Vlt64LaneTable.WordSize) <= MaxBytes;
        }

        public static LaneTable Create(HashFactory hashFactory, byte[][] items)
        {
            return hashFactory is Vlt ? new VltLaneTable(items) : new Vlt64LaneTable(items);
        }

        public abstract void Search(HashState head, ReadOnlySpan<byte> headBytes, TargetFilter filter, List<LaneHit> hits);

        protected abstract void SetWord(int row, ulong[] lanes);

        protected void FillWords(byte[][] items, int blockLength, int laneCount, int wordSize)
        {
            var lanes = new ulong[laneCount];

            for (int rest = 0; rest < blockLength; rest++)
            {
                for (int batch = 0; batch < Batches[rest].Length; batch++)
                {
                    var batchItems = Batches[rest][batch];
                    var wordsCount = (Blocks[rest][batch] + 1) * BlockWords;
                    var row = Rows[rest][batch];
                    var placed = new byte[batchItems.Length][];

                    for (int lane = 0; lane < batchItems.Length; lane++)
                    {
                        placed[lane] = new byte[wordsCount * wordSize];
                        items[batchItems[lane]].CopyTo(placed[lane], rest);
                    }

                    for (int word = 0; word < wordsCount; word++)
                    {
                        for (int lane = 0; lane < laneCount; lane++)
                        {
                            lanes[lane] = lane < placed.Length ? ReadWord(placed[lane].AsSpan(word * wordSize), wordSize) : 0;
                        }

                        SetWord(row + word, lanes);
                    }

                    for (int lane = 0; lane < laneCount; lane++)
                    {
                        lanes[lane] = lane < batchItems.Length ? (ulong)ItemLengths[batchItems[lane]] : 0;
                    }

                    SetWord(row + wordsCount, lanes);
                }
            }
        }

        protected static int RowsPerBatch(int blocks)
        {
            return (blocks + 1) * BlockWords + 1;
        }

        private static ulong ReadWord(ReadOnlySpan<byte> bytes, int wordSize)
        {
            return wordSize == sizeof(uint) ? BinaryPrimitives.ReadUInt32LittleEndian(bytes) : BinaryPrimitives.ReadUInt64LittleEndian(bytes);
        }

        private static long EstimateBytes(IEnumerable<int> itemLengths, int blockLength, int laneCount, int wordSize)
        {
            var lengths = itemLengths.GroupBy(length => length).Select(group => (Length: group.Key, Count: (long)group.Count())).ToArray();
            var itemsCount = lengths.Sum(c => c.Count);
            var bytes = itemsCount * (blockLength + 1) * sizeof(int);

            for (int rest = 0; rest < blockLength; rest++)
            {
                var restLength = rest;

                foreach (var group in lengths.GroupBy(c => (restLength + c.Length) / blockLength))
                {
                    var batches = (group.Sum(c => c.Count) + laneCount - 1) / laneCount;
                    bytes += batches * RowsPerBatch(group.Key) * laneCount * wordSize;
                }
            }

            return bytes;
        }
    }
}
