using System.Collections.Generic;
using System.Linq;

namespace NFSRaider.Tests
{
    public static class CandidateGenerator
    {
        public static IEnumerable<string> Generate(string[] prefixes, string[] words, string[] separators, string[] suffixes, int minVariations, int maxVariations, bool withRepetition)
        {
            for (int count = minVariations; count <= maxVariations; count++)
            {
                foreach (var sequence in GenerateSequences(words, count, withRepetition, new List<int>()))
                {
                    foreach (var separator in separators)
                    {
                        var middle = string.Join(separator, sequence);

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
