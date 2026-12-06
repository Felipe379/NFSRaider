using NFSRaider.Case;
using NFSRaider.Enums;
using NFSRaider.Hash;
using NFSRaider.Raider.Model;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace NFSRaider.Raider.Search
{
    public static class SiblingSearch
    {
        public const int MaxDelta = 25;
        public const int DefaultMaxPosition = 64;
        public const int DefaultMinGroup = 3;

        public static SiblingSearchResult Find(IEnumerable<uint> hashes, IEnumerable<string> knownKeys, CaseFactory caseFactory, SiblingSearchOptions options, CancellationToken cancellationToken)
        {
            var targets = hashes.Distinct().ToArray();
            var chains = new List<(int Position, (uint Hash, int Offset)[] Members)>();

            for (int position = options.MaxPosition; position >= 0; position--)
            {
                cancellationToken.ThrowIfCancellationRequested();
                chains.AddRange(FindChains(targets, position).Select(members => (position, members)));
            }

            var result = new SiblingSearchResult();
            var grouped = new List<HashSet<uint>>();

            foreach (var (position, chain) in chains)
            {
                foreach (var members in SplitBySpan(chain).Where(c => c.Length >= options.MinGroup))
                {
                    var memberHashes = members.Select(c => c.Hash).ToHashSet();
                    if (grouped.Any(c => c.SetEquals(memberHashes)))
                        continue;

                    result.Groups.Add(new SiblingGroup
                    {
                        Position = position,
                        Members = members.ToList(),
                        MissingOffsets = Enumerable.Range(0, members[^1].Offset + 1).Except(members.Select(c => c.Offset)).ToList()
                    });
                    grouped.Add(memberHashes);
                }
            }

            if (options.IncludePairs)
                result.Pairs.AddRange(FindPairs(targets, chains, grouped, options));

            result.Groups = result.Groups.OrderByDescending(c => c.Position).ThenBy(c => c.Members[0].Hash).ToList();
            result.Pairs = result.Pairs.OrderBy(c => c.First).ThenBy(c => c.Second).ToList();
            result.Suggestions = FindSuggestions(targets, knownKeys, caseFactory, options, cancellationToken);

            return result;
        }

        private static IEnumerable<SiblingPair> FindPairs(uint[] targets, List<(int Position, (uint Hash, int Offset)[] Members)> chains, List<HashSet<uint>> grouped, SiblingSearchOptions options)
        {
            var paired = new HashSet<(uint, uint)>();

            foreach (var (_, members) in chains)
            {
                for (int i = 1; i < members.Length; i++)
                {
                    var first = members[i - 1].Hash;
                    var second = members[i].Hash;

                    if (grouped.Any(c => c.Contains(first) && c.Contains(second)) || !paired.Add(Key(first, second)))
                        continue;

                    yield return new SiblingPair { First = first, Second = second, Readings = BinRelations.Decode(unchecked(second - first), options.MaxPosition, MaxDelta) };
                }
            }

            var targetsSet = targets.ToHashSet();

            foreach (var tail in options.Tails)
            {
                var tailBytes = Encoding.Latin1.GetBytes(tail);

                foreach (var target in targets)
                {
                    var withTail = Bin.Continue(target, tailBytes);

                    if (withTail != target && targetsSet.Contains(withTail) && paired.Add(Key(target, withTail)))
                        yield return new SiblingPair { First = target, Second = withTail, Readings = new[] { new BinRelation { Kind = BinRelationKind.Tail, Tail = tail } } };
                }
            }
        }

        private static IEnumerable<(uint Hash, int Offset)[]> FindChains(uint[] targets, int position)
        {
            if (targets.Length < 2)
                yield break;

            var inverse = Bin.InversePower(position);
            var normalized = targets.Select(c => (Value: unchecked(c * inverse), Hash: c)).OrderBy(c => c.Value).ToArray();
            var count = normalized.Length;
            var start = 0;
            var largestGap = 0u;

            for (int i = 0; i < count; i++)
            {
                var gap = unchecked(normalized[(i + 1) % count].Value - normalized[i].Value);
                if (gap >= largestGap)
                {
                    largestGap = gap;
                    start = (i + 1) % count;
                }
            }

            var run = new List<(uint Value, uint Hash)> { normalized[start] };

            for (int step = 1; step <= count; step++)
            {
                var current = step < count ? normalized[(start + step) % count] : default;

                if (step < count && unchecked(current.Value - run[^1].Value) <= MaxDelta)
                {
                    run.Add(current);
                    continue;
                }

                if (run.Count > 1)
                    yield return run.Select(c => (c.Hash, unchecked((int)(c.Value - run[0].Value)))).ToArray();

                run = new List<(uint Value, uint Hash)> { current };
            }
        }

        private static IEnumerable<(uint Hash, int Offset)[]> SplitBySpan((uint Hash, int Offset)[] chain)
        {
            var start = 0;

            for (int i = 1; i <= chain.Length; i++)
            {
                if (i < chain.Length && chain[i].Offset - chain[start].Offset <= MaxDelta)
                    continue;

                var first = chain[start].Offset;
                yield return chain[start..i].Select(c => (c.Hash, c.Offset - first)).ToArray();
                start = i;
            }
        }

        private static List<SiblingSuggestion> FindSuggestions(uint[] targets, IEnumerable<string> knownKeys, CaseFactory caseFactory, SiblingSearchOptions options, CancellationToken cancellationToken)
        {
            if (targets.Length == 0)
                return new List<SiblingSuggestion>();

            var targetsSet = targets.ToHashSet();
            var powers = Enumerable.Range(0, options.MaxPosition + 1).Select(Bin.Power).ToArray();
            var tails = options.Tails.Select(c => (Tail: c, Bytes: Encoding.Latin1.GetBytes(c))).ToArray();
            var keepCase = caseFactory is KeepCase;
            var knownTargets = new ConcurrentDictionary<uint, bool>();
            var candidates = new ConcurrentBag<SiblingSuggestion>();
            var parallelOptions = new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, options.Threads), CancellationToken = cancellationToken };

            Parallel.ForEach(knownKeys, parallelOptions, key =>
            {
                foreach (var variant in keepCase ? new[] { key } : caseFactory.ChangeCase(key))
                {
                    var hash = Bin.Hash32(variant);

                    if (targetsSet.Contains(hash))
                        knownTargets.TryAdd(hash, true);

                    AddDigitCandidates(variant, hash, powers, targetsSet, options, candidates);

                    foreach (var (tail, bytes) in tails)
                    {
                        AddCandidate(variant, Bin.Continue(hash, bytes), new BinRelation { Kind = BinRelationKind.Tail, Tail = tail }, targetsSet, options, candidates);

                        if (variant.Length > tail.Length && variant.EndsWith(tail, StringComparison.Ordinal))
                            AddCandidate(variant, Bin.Hash32(variant[..^tail.Length]), new BinRelation { Kind = BinRelationKind.Tail, Tail = tail, Remove = true }, targetsSet, options, candidates);
                    }
                }
            });

            return candidates
                .Where(c => !knownTargets.ContainsKey(c.Hash))
                .OrderBy(c => c.Hash)
                .ThenBy(c => c.Value, StringComparer.Ordinal)
                .ThenBy(c => c.Sibling, StringComparer.Ordinal)
                .ThenBy(c => c.Relation.Kind)
                .DistinctBy(c => (c.Hash, c.Value))
                .ToList();
        }

        private static void AddDigitCandidates(string variant, uint hash, uint[] powers, HashSet<uint> targetsSet, SiblingSearchOptions options, ConcurrentBag<SiblingSuggestion> candidates)
        {
            var maxPosition = Math.Min(powers.Length, variant.Length) - 1;

            for (int position = 0; position <= maxPosition; position++)
            {
                var index = variant.Length - 1 - position;
                var ones = variant[index] - '0';

                if (!BinRelations.IsDigit(variant[index]))
                    continue;

                for (int digit = 0; digit <= 9; digit++)
                {
                    var candidate = unchecked(hash + (uint)(digit - ones) * powers[position]);

                    if (digit != ones && targetsSet.Contains(candidate))
                        AddCandidate(variant, candidate, new BinRelation { Kind = BinRelationKind.Character, Position = position, Delta = digit - ones }, targetsSet, options, candidates);
                }

                if (position == powers.Length - 1 || index == 0 || !BinRelations.IsDigit(variant[index - 1]))
                    continue;

                var tens = variant[index - 1] - '0';

                for (int tensDigit = 0; tensDigit <= 9; tensDigit++)
                {
                    for (int onesDigit = 0; onesDigit <= 9; onesDigit++)
                    {
                        if (tensDigit == tens || onesDigit == ones)
                            continue;

                        var candidate = unchecked(hash + (uint)((int)Bin.Multiplier * (tensDigit - tens) + onesDigit - ones) * powers[position]);

                        if (targetsSet.Contains(candidate))
                            AddCandidate(variant, candidate, new BinRelation { Kind = BinRelationKind.DigitPair, Position = position, Delta = tensDigit - tens, SecondDelta = onesDigit - ones }, targetsSet, options, candidates);
                    }
                }
            }
        }

        private static void AddCandidate(string variant, uint candidate, BinRelation relation, HashSet<uint> targetsSet, SiblingSearchOptions options, ConcurrentBag<SiblingSuggestion> candidates)
        {
            if (!targetsSet.Contains(candidate) || !BinRelations.TryApply(variant, relation, out var value) || Bin.Hash32(value) != candidate)
                return;

            var matchesKnownStart = options.KnownStarts.TryGetValue(candidate, out var knownStart) && !string.IsNullOrEmpty(knownStart);
            if (matchesKnownStart && !value.StartsWith(knownStart, StringComparison.OrdinalIgnoreCase))
                return;

            candidates.Add(new SiblingSuggestion { Hash = candidate, Value = value, Sibling = variant, Relation = relation, MatchesKnownStart = matchesKnownStart });
        }

        private static (uint, uint) Key(uint first, uint second)
        {
            return first < second ? (first, second) : (second, first);
        }
    }
}
