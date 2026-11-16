using NFSRaider.Hash;
using System;
using System.Linq;

namespace NFSRaider.Raider.Search
{
    public class InversionTails
    {
        public int Count { get; }
        public uint[] Hashes { get; }
        public uint[] Inverses { get; }

        public InversionTails(byte[][] wordsBytes, int tailDepth, bool hasHead, byte[] separatorBytes)
        {
            Count = 1;
            for (int i = 0; i < tailDepth; i++)
            {
                Count *= wordsBytes.Length;
            }

            Hashes = new uint[Count];
            Inverses = new uint[Count];

            var maxWordLength = wordsBytes.Length == 0 ? 0 : wordsBytes.Max(c => c.Length);
            var buffer = new byte[tailDepth * (maxWordLength + separatorBytes.Length)];
            var variationIndexes = new VariationIndexes(wordsBytes.Length, tailDepth, true);
            var tail = 0;

            variationIndexes.Start(0, 0);
            do
            {
                var length = 0;
                for (int position = 0; position < tailDepth; position++)
                {
                    if (position > 0 || hasHead)
                    {
                        separatorBytes.CopyTo(buffer, length);
                        length += separatorBytes.Length;
                    }

                    var word = wordsBytes[variationIndexes.Indexes[position]];
                    word.CopyTo(buffer, length);
                    length += word.Length;
                }

                Hashes[tail] = Bin.Continue(0, new ReadOnlySpan<byte>(buffer, 0, length));
                Inverses[tail] = Bin.InversePower(length);
                tail++;
            }
            while (variationIndexes.Advance(0));
        }
    }
}
