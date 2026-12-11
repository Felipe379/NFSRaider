namespace NFSRaider.Raider.Search
{
    public class VariationIndexes
    {
        private int WordsCount { get; }
        private int SeparatorsCount { get; }
        private bool[] Used { get; }

        public int[] Indexes { get; }
        public int[] Separators { get; }
        public int ChangedFrom { get; set; }

        public VariationIndexes(int wordsCount, int count, bool withRepetition, int separatorsCount = 1)
        {
            WordsCount = wordsCount;
            SeparatorsCount = separatorsCount;
            Used = withRepetition ? null : new bool[wordsCount];
            Indexes = new int[count];
            Separators = new int[count];
        }

        public static long Radix(int wordsCount, int position, int separatorsCount)
        {
            return position > 0 ? (long)wordsCount * separatorsCount : wordsCount;
        }

        public bool Start(long prefix, int depth)
        {
            for (int position = depth - 1; position >= 0; position--)
            {
                if (position > 0 && SeparatorsCount > 1)
                {
                    Separators[position] = (int)(prefix % SeparatorsCount);
                    prefix /= SeparatorsCount;
                }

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

            if (SeparatorsCount > 1)
                FillMixed(depth);
            else
                Fill(depth);

            ChangedFrom = 0;
            return true;
        }

        public bool Advance(int depth)
        {
            if (SeparatorsCount > 1)
                return AdvanceMixed(depth);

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

        private bool AdvanceMixed(int depth)
        {
            for (int position = Indexes.Length - 1; position >= depth; position--)
            {
                if (position > 0 && Separators[position] + 1 < SeparatorsCount)
                {
                    Separators[position]++;
                    FillMixed(position + 1);
                    ChangedFrom = position;
                    return true;
                }

                Release(position, position + 1);
                var next = NextAvailable(Indexes[position] + 1);
                if (next < WordsCount)
                {
                    Take(position, next);
                    Separators[position] = 0;
                    FillMixed(position + 1);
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

        private void FillMixed(int start)
        {
            for (int position = start; position < Indexes.Length; position++)
            {
                Take(position, NextAvailable(0));
                Separators[position] = 0;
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
