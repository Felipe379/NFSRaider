namespace NFSRaider.Raider.Search
{
    public class VariationIndexes
    {
        private int WordsCount { get; }
        private bool[] Used { get; }

        public int[] Indexes { get; }
        public int ChangedFrom { get; set; }

        public VariationIndexes(int wordsCount, int count, bool withRepetition)
        {
            WordsCount = wordsCount;
            Used = withRepetition ? null : new bool[wordsCount];
            Indexes = new int[count];
        }

        public bool Start(long prefix, int depth)
        {
            for (int position = depth - 1; position >= 0; position--)
            {
                Indexes[position] = (int)(prefix % WordsCount);
                prefix /= WordsCount;
            }

            for (int position = 0; position < depth; position++)
            {
                if (!IsAvailable(Indexes[position]))
                {
                    Release(0, position);
                    return false;
                }

                Take(position, Indexes[position]);
            }

            Fill(depth);
            ChangedFrom = 0;
            return true;
        }

        public bool Advance(int depth)
        {
            for (int position = Indexes.Length - 1; position >= depth; position--)
            {
                Release(position, position + 1);
                var next = NextAvailable(Indexes[position] + 1);
                if (next < WordsCount)
                {
                    Take(position, next);
                    Fill(position + 1);
                    ChangedFrom = position;
                    return true;
                }
            }

            return false;
        }

        public void Stop()
        {
            Release(0, Indexes.Length);
        }

        private void Fill(int start)
        {
            for (int position = start; position < Indexes.Length; position++)
            {
                Take(position, NextAvailable(0));
            }
        }

        private int NextAvailable(int start)
        {
            while (start < WordsCount && !IsAvailable(start))
            {
                start++;
            }

            return start;
        }

        public bool IsAvailable(int index)
        {
            return Used == null || !Used[index];
        }

        private void Take(int position, int index)
        {
            Indexes[position] = index;
            if (Used != null)
                Used[index] = true;
        }

        private void Release(int start, int end)
        {
            if (Used == null)
                return;

            for (int position = start; position < end; position++)
            {
                Used[Indexes[position]] = false;
            }
        }
    }
}
