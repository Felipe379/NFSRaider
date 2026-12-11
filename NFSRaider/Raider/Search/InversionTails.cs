using NFSRaider.Hash;
using System;
using System.Linq;

namespace NFSRaider.Raider.Search
{
    public class InversionTails
    {
        private int WordsCount { get; }
        private int SeparatorsCount { get; }
        private int Depth { get; }
        private bool HasHead { get; }

        public int Count { get; }
        public uint[] Hashes { get; }
        public uint[] Inverses { get; }

        public InversionTails(byte[][] wordsBytes, int tailDepth, bool hasHead, byte[][] separatorsBytes)
        {
            WordsCount = wordsBytes.Length;
            SeparatorsCount = separatorsBytes.Length;
            Depth = tailDepth;
            HasHead = hasHead;
            Count = (int)GetCount(WordsCount, tailDepth, hasHead, SeparatorsCount);

            Hashes = new uint[Count];
            Inverses = new uint[Count];

            var maxWordLength = wordsBytes.Length == 0 ? 0 : wordsBytes.Max(c => c.Length);
            var maxSeparatorLength = separatorsBytes.Max(c => c.Length);
            var buffer = new byte[tailDepth * (maxWordLength + maxSeparatorLength)];
            var words = new int[tailDepth];
            var separators = new int[tailDepth];

            for (int tail = 0; tail < Count; tail++)
            {
                Decode(tail, words, separators);

                var length = 0;
                for (int position = 0; position < tailDepth; position++)
                {
                    if (HasSeparator(position))
                    {
                        var separator = separatorsBytes[separators[position]];
                        separator.CopyTo(buffer, length);
                        length += separator.Length;
                    }

                    var word = wordsBytes[words[position]];
                    word.CopyTo(buffer, length);
                    length += word.Length;
                }

                Hashes[tail] = Bin.Continue(0, new ReadOnlySpan<byte>(buffer, 0, length));
                Inverses[tail] = Bin.InversePower(length);
            }
        }

        public static double GetCount(int wordsCount, int tailDepth, bool hasHead, int separatorsCount)
        {
            var junctions = hasHead ? tailDepth : Math.Max(0, tailDepth - 1);
            return Math.Pow(wordsCount, tailDepth) * Math.Pow(separatorsCount, junctions);
        }

        public void Decode(int tail, int[] words, int[] separators)
        {
            for (int position = Depth - 1; position >= 0; position--)
            {
                if (HasSeparator(position))
                {
                    separators[position] = tail % SeparatorsCount;
                    tail /= SeparatorsCount;
                }

                words[position] = tail % WordsCount;
                tail /= WordsCount;
            }
        }

        private bool HasSeparator(int position)
        {
            return position > 0 || HasHead;
        }
    }
}
