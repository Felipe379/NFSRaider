using System.Collections.Generic;
using System.Linq;

namespace NFSRaider.Tests
{
    public static class CandidateGenerator
    {
        public static IEnumerable<string> Generate(string[] prefixes, string[] words, string[] separators, string[] suffixes, int minVariations, int maxVariations, bool withRepetition, bool mixSeparators = false)
        {
            for (int count = minVariations; count <= maxVariations; count++)
            {
                foreach (var sequence in GenerateSequences(words, count, withRepetition, new List<int>()))
                {
                    foreach (var middle in JoinSequence(sequence, separators, mixSeparators))
                    {
                        foreach (var prefix in prefixes)
                        {
                            foreach (var suffix in suffixes)
                            {
                                yield return prefix + middle + suffix;
                            }
                        }
                    }
                }
            }
        }

        private static IEnumerable<string> JoinSequence(string[] sequence, string[] separators, bool mixSeparators)
        {
            if (!mixSeparators)
                return separators.Select(separator => string.Join(separator, sequence));

            IEnumerable<string> joined = new[] { sequence[0] };
            foreach (var word in sequence.Skip(1))
            {
                joined = joined.SelectMany(head => separators.Select(separator => head + separator + word)).ToList();
            }

            return joined;
        }

        private static IEnumerable<string[]> GenerateSequences(string[] words, int count, bool withRepetition, List<int> usedIndexes)
        {
            if (usedIndexes.Count == count)
            {
                yield return usedIndexes.Select(i => words[i]).ToArray();
                yield break;
            }

            for (int i = 0; i < words.Length; i++)
            {
                if (!withRepetition && usedIndexes.Contains(i))
                    continue;

                usedIndexes.Add(i);

                foreach (var sequence in GenerateSequences(words, count, withRepetition, usedIndexes))
                {
                    yield return sequence;
                }

                usedIndexes.RemoveAt(usedIndexes.Count - 1);
            }
        }
    }
}
