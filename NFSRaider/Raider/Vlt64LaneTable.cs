using NFSRaider.Hash;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

namespace NFSRaider.Raider
{
    public class Vlt64LaneTable : LaneTable
    {
        public const int LaneCount = 4;
        public const int BlockLength = 24;
        public const int WordSize = sizeof(ulong);

        private Vector256<ulong>[] Words { get; }

        public Vlt64LaneTable(byte[][] items) : base(items, BlockLength, LaneCount)
        {
            Words = new Vector256<ulong>[RowsCount];
            var lanes = new ulong[LaneCount];

            for (int rest = 0; rest < BlockLength; rest++)
            {
                for (int batch = 0; batch < Batches[rest].Length; batch++)
                {
                    var batchItems = Batches[rest][batch];
                    var wordsCount = (Blocks[rest][batch] + 1) * BlockWords;
                    var row = Rows[rest][batch];
                    var placed = new byte[batchItems.Length][];

                    for (int lane = 0; lane < batchItems.Length; lane++)
                    {
                        placed[lane] = new byte[wordsCount * WordSize];
                        items[batchItems[lane]].CopyTo(placed[lane], rest);
                    }

                    for (int word = 0; word < wordsCount; word++)
                    {
                        for (int lane = 0; lane < LaneCount; lane++)
                        {
                            lanes[lane] = lane < placed.Length ? BinaryPrimitives.ReadUInt64LittleEndian(placed[lane].AsSpan(word * WordSize)) : 0;
                        }

                        Words[row + word] = Create(lanes);
                    }

                    for (int lane = 0; lane < LaneCount; lane++)
                    {
                        lanes[lane] = lane < batchItems.Length ? (ulong)ItemLengths[batchItems[lane]] : 0;
                    }

                    Words[row + wordsCount] = Create(lanes);
                }
            }
        }

        public override void Search(HashState head, ReadOnlySpan<byte> headBytes, TargetFilter filter, HashSet<ulong> hashes, List<LaneHit> hits)
        {
            var rest = headBytes[head.Length..];
            Span<byte> restBlock = stackalloc byte[BlockLength];
            rest.CopyTo(restBlock);
            Span<Vector256<ulong>> result = stackalloc Vector256<ulong>[1];
            var results = MemoryMarshal.Cast<Vector256<ulong>, ulong>(result);

            var restA = Vector256.Create(BinaryPrimitives.ReadUInt64LittleEndian(restBlock));
            var restB = Vector256.Create(BinaryPrimitives.ReadUInt64LittleEndian(restBlock[8..]));
            var restC = Vector256.Create(BinaryPrimitives.ReadUInt64LittleEndian(restBlock[16..]));
            var headA = Vector256.Create(head.A);
            var headB = Vector256.Create(head.B);
            var headC = Vector256.Create(head.C);
            var headLength = Vector256.Create((ulong)headBytes.Length);
            var batches = Batches[rest.Length];
            var blocksByBatch = Blocks[rest.Length];
            var rows = Rows[rest.Length];
            var words = Words;

            for (int batch = 0; batch < batches.Length; batch++)
            {
                var blocks = blocksByBatch[batch];
                var row = rows[batch];
                var a = headA;
                var b = headB;
                var c = headC;
                var wordA = Avx2.Add(words[row], restA);
                var wordB = Avx2.Add(words[row + 1], restB);
                var wordC = Avx2.Add(words[row + 2], restC);

                for (int block = 0; block < blocks; block++)
                {
                    a = Avx2.Add(a, wordA);
                    b = Avx2.Add(b, wordB);
                    c = Avx2.Add(c, wordC);
                    Mix(ref a, ref b, ref c);

                    row += BlockWords;
                    wordA = words[row];
                    wordB = words[row + 1];
                    wordC = words[row + 2];
                }

                a = Avx2.Add(a, wordA);
                b = Avx2.Add(b, wordB);
                c = Avx2.Add(c, Avx2.Add(Avx2.Add(headLength, words[row + BlockWords]), Avx2.ShiftLeftLogical(wordC, 8)));
                Mix(ref a, ref b, ref c);

                result[0] = c;

                var batchItems = batches[batch];
                for (int lane = 0; lane < batchItems.Length; lane++)
                {
                    var hash = headBytes.IsEmpty && ItemLengths[batchItems[lane]] == 0 ? 0 : results[lane];
                    if (filter.MayContain(hash) && hashes.Contains(hash))
                        hits.Add(new LaneHit { Item = batchItems[lane], Hash = hash });
                }
            }
        }

        private static Vector256<ulong> Create(ulong[] lanes)
        {
            return Vector256.Create(lanes[0], lanes[1], lanes[2], lanes[3]);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void Mix(ref Vector256<ulong> a, ref Vector256<ulong> b, ref Vector256<ulong> c)
        {
            a = Right(a, b, c, 43);
            b = Left(b, c, a, 9);
            c = Right(c, a, b, 8);
            a = Right(a, b, c, 38);
            b = Left(b, c, a, 23);
            c = Right(c, a, b, 5);
            a = Right(a, b, c, 35);
            b = Left(b, c, a, 49);
            c = Right(c, a, b, 11);
            a = Right(a, b, c, 12);
            b = Left(b, c, a, 18);
            c = Right(c, a, b, 22);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static Vector256<ulong> Right(Vector256<ulong> x, Vector256<ulong> y, Vector256<ulong> z, byte count)
        {
            return Avx2.Xor(Avx2.ShiftRightLogical(z, count), Avx2.Subtract(Avx2.Subtract(x, y), z));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static Vector256<ulong> Left(Vector256<ulong> x, Vector256<ulong> y, Vector256<ulong> z, byte count)
        {
            return Avx2.Xor(Avx2.ShiftLeftLogical(z, count), Avx2.Subtract(Avx2.Subtract(x, y), z));
        }
    }
}
