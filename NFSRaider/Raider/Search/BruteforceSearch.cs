using NFSRaider.Enums;
using NFSRaider.Hash;
using NFSRaider.Helpers;
using NFSRaider.Raider.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace NFSRaider.Raider.Search
{
    public class BruteforceSearch
    {
        public const int DefaultInversionBudget = 1 << 22;
        private const int CancellationCheckMask = 0xFFFF;
        private const int TasksPerProcessor = 64;
        private const double InnerTargetsThreshold = 4.0 * (1L << 32);
        private const long InnerTargetsChunk = 1 << 24;
        private const double HeadStepCost = 4;
        private const double PlacementCost = 2;
        private const double SuffixFinishCost = 1;
        private const double InversionInsertCost = 2;
        private const double InversionQueryCost = 1.1;

        private HashFactory HashFactory { get; }
        private HashSet<ulong> Hashes { get; }
        private bool WithRepetition { get; }
        private Action<ulong, string> OnMatch { get; }
        private int MinCount { get; }
        private int MaxCount { get; }
        private int SeparatorsCount { get; }
        private bool MixSeparators { get; }
        private bool UseSimd { get; }
        private int InversionBudget { get; }
        private int? InversionTailDepth { get; }

        private string[] Words { get; }
        private byte[][] WordsBytes { get; }
        private string[] Prefixes { get; }
        private byte[][] PrefixesBytes { get; }
        private string[] Suffixes { get; }
        private byte[][] SuffixesBytes { get; }

        private HashFactory SearchFactory { get; set; }
        private HashSet<ulong> SearchHashes { get; set; }
        private TargetFilter SearchFilter { get; set; }
        private uint[] SearchTargets { get; set; }
        private uint[] WordsBinHashes { get; set; }
        private uint[] WordsBinPowers { get; set; }
        private InversionTable Table { get; set; }
        private bool Prepared { get; set; }
        private long _testedCandidates;

        public double TotalCandidates { get; }
        public long TestedCandidates => Interlocked.Read(ref _testedCandidates);

        public BruteforceSearch(HashFactory hashFactory, HashSet<ulong> hashes, Action<ulong, string> onMatch, BruteforceSearchOptions options)
        {
            HashFactory = hashFactory;
            Hashes = hashes;
            WithRepetition = options.WithRepetition;
            OnMatch = onMatch;
            MinCount = options.MinCount;
            MaxCount = options.MaxCount;
            SeparatorsCount = options.SeparatorsCount;
            MixSeparators = options.MixSeparators;
            UseSimd = options.UseSimd;
            InversionBudget = options.InversionBudget;
            InversionTailDepth = options.InversionTailDepth;
            Words = options.Words;
            WordsBytes = Encode(options.Words);
            Prefixes = options.Prefixes;
            PrefixesBytes = Encode(options.Prefixes);
            Suffixes = options.Suffixes;
            SuffixesBytes = Encode(options.Suffixes);
            TotalCandidates = EstimateCandidates();
            UseTargets(hashFactory, hashes);
        }

        public void UseInnerTargets(HashSet<ulong> innerTargets)
        {
            if (!(HashFactory is VltHex vltHex))
                throw new InvalidOperationException($"Inner targets are only supported for {HashType.VltBin.GetDisplayName()} and {HashType.VltVlt.GetDisplayName()}.");

            UseTargets(vltHex.Inner, innerTargets);
            Prepared = true;
        }

        public static HashSet<ulong> FindInnerTargets(HashSet<ulong> hashes, long start, long end, int processorCount, CancellationToken cancellationToken)
        {
            var innerTargets = new HashSet<ulong>();
            var filter = new TargetFilter(hashes);
            var lockObject = new object();
            var chunks = (end - start + InnerTargetsChunk - 1) / InnerTargetsChunk;

            Parallel.For(0L, chunks, Options(processorCount, cancellationToken), chunk =>
            {
                var from = start + chunk * InnerTargetsChunk;
                var to = Math.Min(end, from + InnerTargetsChunk);
                List<ulong> found = null;

                for (var value = from; value < to; value++)
                {
                    ulong hash = Vlt.HashHex32((uint)value);
                    if (filter.Contains(hash))
                        (found ??= new List<ulong>()).Add((ulong)value);
                }

                if (found != null)
                {
                    lock (lockObject)
                    {
                        innerTargets.UnionWith(found);
                    }
                }
            });

            return innerTargets;
        }

        public void Run(int count, string[] separators, int processorCount, CancellationToken cancellationToken)
        {
            if (separators.Length == 0)
                return;

            if (!Prepared)
            {
                if (HashFactory is VltHex vltHex && TotalCandidates >= InnerTargetsThreshold)
                    UseTargets(vltHex.Inner, FindInnerTargets(Hashes, 0, 1L << 32, processorCount, cancellationToken));

                Prepared = true;
            }

            if (SearchHashes.Count == 0)
            {
                Interlocked.Add(ref _testedCandidates, (long)(Variations(count) * SeparatorCombinations(count, separators.Length) * Prefixes.Length * Suffixes.Length));
                return;
            }

            var sets = SeparatorSets(separators);

            if (CanInvert(count, sets[0].Count, processorCount, out var tailDepth))
            {
                foreach (var set in sets)
                {
                    RunInverted(count, tailDepth, set, processorCount, cancellationToken);
                }
            }
            else if (!RunLanes(count, sets, processorCount, cancellationToken))
            {
                RunSuffixes(count, sets, processorCount, cancellationToken);
            }
        }

        private SeparatorSet[] SeparatorSets(string[] separators)
        {
            var sets = MixSeparators ? new[] { separators } : separators.Select(separator => new[] { separator }).ToArray();
            return sets.Select(values => new SeparatorSet(values, Encode(values))).ToArray();
        }

        private double SeparatorCombinations(int count, int separatorsCount)
        {
            return MixSeparators ? JunctionsCombinations(count, separatorsCount) : separatorsCount;
        }

        private void UseTargets(HashFactory searchFactory, HashSet<ulong> searchHashes)
        {
            SearchFactory = searchFactory;
            SearchHashes = searchHashes;
            SearchFilter = new TargetFilter(searchHashes);
            SearchTargets = searchHashes.Select(h => (uint)h).ToArray();

            if (searchFactory is Bin)
            {
                WordsBinHashes = WordsBytes.Select(word => Bin.Continue(0, word)).ToArray();
                WordsBinPowers = WordsBytes.Select(word => Bin.Power(word.Length)).ToArray();
            }
            else
            {
                WordsBinHashes = null;
                WordsBinPowers = null;
            }
        }

        private void RunSuffixes(int count, SeparatorSet[] sets, int processorCount, CancellationToken cancellationToken)
        {
            var separatorsCount = sets[0].Count;
            var bufferLength = BufferLength(count, sets.Max(set => MaxLength(set.Bytes)), MaxLength(SuffixesBytes));
            var depth = Depth(count, separatorsCount, processorCount, out var tasksCount);

            Parallel.For(0L, tasksCount, Options(processorCount, cancellationToken),
                () => new SearchState(new VariationIndexes(Words.Length, count, WithRepetition, separatorsCount), bufferLength),
                (task, _, state) =>
                {
                    SearchSuffixes(task, depth, sets, state, cancellationToken);
                    ReportTested(state, SuffixesBytes.Length);
                    return state;
                },
                _ => { });
        }

        private void SearchSuffixes(long task, int depth, SeparatorSet[] sets, SearchState state, CancellationToken cancellationToken)
        {
            var variationIndexes = state.VariationIndexes;
            var count = variationIndexes.Indexes.Length;
            var searchFactory = SearchFactory;
            var searchFilter = SearchFilter;
            var suffixesBytes = SuffixesBytes;
            var buffer = state.Buffer;
            var offsets = state.Offsets;
            var states = state.States;

            foreach (var set in sets)
            {
                var separator = set.Segments[0];
                var mixedSeparators = set.MixedSegments;

                for (int p = 0; p < PrefixesBytes.Length; p++)
                {
                    if (!variationIndexes.Start(task, depth))
                        return;

                    StartLevels(state, p);

                    do
                    {
                        if ((++state.Iterations & CancellationCheckMask) == 0)
                        {
                            ReportTested(state, suffixesBytes.Length);

                            if (cancellationToken.IsCancellationRequested)
                            {
                                variationIndexes.Stop();
                                return;
                            }
                        }

                        BuildLevels(state, separator, mixedSeparators);

                        var head = offsets[count];
                        for (int x = 0; x < suffixesBytes.Length; x++)
                        {
                            var length = Write(buffer, head, suffixesBytes[x]);
                            var hash = searchFactory.Finish(states[count], new ReadOnlySpan<byte>(buffer, 0, length));
                            if (searchFilter.Contains(hash))
                                Deliver(hash, Prefixes[p] + JoinWords(set, variationIndexes.Indexes, variationIndexes.Separators, false) + Suffixes[x]);
                        }
                    }
                    while (variationIndexes.Advance(depth));

                    variationIndexes.Stop();
                }
            }
        }

        private bool RunLanes(int count, SeparatorSet[] sets, int processorCount, CancellationToken cancellationToken)
        {
            if (!UseSimd || !LaneTable.IsSupported(SearchFactory))
                return false;

            var preferSuffixes = PreferSuffixesTable(count);

            if (preferSuffixes && TryRunSuffixesTable(count, sets, processorCount, cancellationToken))
                return true;

            if (TryRunWordsTables(count, sets, processorCount, cancellationToken))
                return true;

            return !preferSuffixes && TryRunSuffixesTable(count, sets, processorCount, cancellationToken);
        }

        private bool PreferSuffixesTable(int count)
        {
            var lanes = LaneTable.GetLaneCount(SearchFactory);
            var heads = Prefixes.Length * Math.Pow(Words.Length, count - 1);
            var suffixesCost = heads * Words.Length * (HeadStepCost + Math.Ceiling((double)Suffixes.Length / lanes)) + PlacementCost * Suffixes.Length;
            var wordsCost = heads * Suffixes.Length * (HeadStepCost + Math.Ceiling((double)Words.Length / lanes)) + PlacementCost * Suffixes.Length * Words.Length;

            return suffixesCost <= wordsCost;
        }

        private bool TryRunSuffixesTable(int count, SeparatorSet[] sets, int processorCount, CancellationToken cancellationToken)
        {
            if (!LaneTable.CanCreate(SearchFactory, SuffixesBytes.Select(suffix => suffix.Length)))
                return false;

            cancellationToken.ThrowIfCancellationRequested();
            var table = LaneTable.Create(SearchFactory, SuffixesBytes);

            foreach (var set in sets)
            {
                RunLaneTable(count, set, table, 1, -1, processorCount, cancellationToken);
            }

            return true;
        }

        private bool TryRunWordsTables(int count, SeparatorSet[] sets, int processorCount, CancellationToken cancellationToken)
        {
            var longestSuffix = MaxLength(SuffixesBytes);
            var joinedSets = count > 1
                ? sets.Where(set => set.Count > 1 && LaneTable.CanCreate(SearchFactory, set.Bytes.SelectMany(separator => WordsBytes.Select(word => separator.Length + word.Length + longestSuffix)))).ToHashSet()
                : new HashSet<SeparatorSet>();

            if (joinedSets.Count < sets.Length && !LaneTable.CanCreate(SearchFactory, WordsBytes.Select(word => word.Length + longestSuffix)))
                return false;

            for (int x = 0; x < Suffixes.Length; x++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var suffixBytes = SuffixesBytes[x];
                LaneTable wordsTable = null;

                foreach (var set in sets)
                {
                    var joined = joinedSets.Contains(set);
                    var table = joined
                        ? LaneTable.Create(SearchFactory, set.Bytes.SelectMany(separator => WordsBytes.Select(word => separator.Concat(word).Concat(suffixBytes).ToArray())).ToArray())
                        : wordsTable ??= LaneTable.Create(SearchFactory, WordsBytes.Select(word => word.Concat(suffixBytes).ToArray()).ToArray());

                    RunLaneTable(count - 1, set, table, joined ? set.Count : 1, x, processorCount, cancellationToken);
                }
            }

            return true;
        }

        private void RunLaneTable(int headCount, SeparatorSet set, LaneTable table, int tableJunctions, int suffix, int processorCount, CancellationToken cancellationToken)
        {
            var separatorLength = MaxLength(set.Bytes);
            var bufferLength = BufferLength(headCount, separatorLength, separatorLength);
            var depth = HeadDepth(headCount, set.Count, processorCount, out var headTasks);
            var junctions = suffix >= 0 && headCount > 0 ? set.Count : 1;
            var items = table.Count / tableJunctions;
            var candidatesPerStep = (long)(suffix < 0 || WithRepetition ? items : Math.Max(0, items - headCount)) * junctions;

            Parallel.For(0L, Prefixes.Length * headTasks, Options(processorCount, cancellationToken),
                () => new SearchState(new VariationIndexes(Words.Length, headCount, WithRepetition, set.Count), bufferLength),
                (task, _, state) =>
                {
                    SearchLanes((int)(task / headTasks), task % headTasks, depth, set, table, tableJunctions > 1, suffix, candidatesPerStep, state, cancellationToken);
                    ReportTested(state, candidatesPerStep);
                    return state;
                },
                _ => { });
        }

        private void SearchLanes(int prefix, long task, int depth, SeparatorSet set, LaneTable table, bool joined, int suffix, long candidatesPerStep, SearchState state, CancellationToken cancellationToken)
        {
            var variationIndexes = state.VariationIndexes;
            var headCount = variationIndexes.Indexes.Length;
            var separatorBeforeItem = suffix >= 0 && headCount > 0 && !joined;
            var buffer = state.Buffer;
            var separator = set.Segments[0];
            var mixedSeparators = set.MixedSegments;
            var junctions = separatorBeforeItem ? set.Count : 1;
            var stepsPerCheck = Math.Max(1, (CancellationCheckMask + 1) / Math.Max(1, table.Count * junctions));
            var stepsUntilCheck = stepsPerCheck;

            if (!variationIndexes.Start(task, depth))
                return;

            StartLevels(state, prefix);

            do
            {
                if (--stepsUntilCheck == 0)
                {
                    stepsUntilCheck = stepsPerCheck;
                    state.Iterations += stepsPerCheck;
                    ReportTested(state, candidatesPerStep);

                    if (cancellationToken.IsCancellationRequested)
                    {
                        variationIndexes.Stop();
                        return;
                    }
                }

                BuildLevels(state, separator, mixedSeparators);

                var head = state.States[headCount];
                var length = state.Offsets[headCount];

                if (separatorBeforeItem)
                {
                    for (int junction = 0; junction < set.Count; junction++)
                    {
                        var itemHead = head;
                        var itemLength = Write(buffer, length, set.Bytes[junction]);
                        SearchFactory.Absorb(ref itemHead, new ReadOnlySpan<byte>(buffer, 0, itemLength));
                        SearchTable(prefix, set, junction, table, suffix, itemHead, itemLength, state);
                    }
                }
                else
                {
                    SearchTable(prefix, set, joined ? -1 : 0, table, suffix, head, length, state);
                }
            }
            while (variationIndexes.Advance(depth));

            state.Iterations += stepsPerCheck - stepsUntilCheck;
            variationIndexes.Stop();
        }

        private void SearchTable(int prefix, SeparatorSet set, int junction, LaneTable table, int suffix, HashState head, int length, SearchState state)
        {
            var hits = state.Hits;
            table.Search(head, new ReadOnlySpan<byte>(state.Buffer, 0, length), SearchFilter, hits);

            if (hits.Count > 0)
            {
                DeliverHits(prefix, set, junction, suffix, state.VariationIndexes, hits);
                hits.Clear();
            }
        }

        private void DeliverHits(int prefix, SeparatorSet set, int junction, int suffix, VariationIndexes variationIndexes, List<LaneHit> hits)
        {
            var indexes = variationIndexes.Indexes;
            var head = Prefixes[prefix] + JoinWords(set, indexes, variationIndexes.Separators, false);

            foreach (var hit in hits)
            {
                if (suffix < 0)
                {
                    Deliver(hit.Hash, head + Suffixes[hit.Item]);
                    continue;
                }

                var word = hit.Item % Words.Length;
                if (!WithRepetition && Array.IndexOf(indexes, word) >= 0)
                    continue;

                var separator = indexes.Length == 0 ? string.Empty : set.Values[junction >= 0 ? junction : hit.Item / Words.Length];
                Deliver(hit.Hash, head + separator + Words[word] + Suffixes[suffix]);
            }
        }

        private void RunInverted(int count, int tailDepth, SeparatorSet set, int processorCount, CancellationToken cancellationToken)
        {
            var headCount = count - tailDepth;
            var tails = new InversionTails(WordsBytes, tailDepth, headCount > 0, set.Bytes);
            var entriesPerSuffix = (long)SearchTargets.Length * tails.Count;
            var batchSize = (int)Math.Min(Suffixes.Length, Math.Max(1, InversionBudget / entriesPerSuffix));
            var capacity = (int)(entriesPerSuffix * batchSize);
            var outerCount = Math.Max(0, headCount - 1);
            var lastWords = headCount == 0 ? 1 : WithRepetition ? Words.Length : Math.Max(0, Words.Length - outerCount);
            var junctions = outerCount > 0 ? set.Count : 1;
            var bufferLength = BufferLength(outerCount, MaxLength(set.Bytes), 0);
            var depth = HeadDepth(outerCount, set.Count, processorCount, out var headTasks);

            if (Table == null || Table.Capacity < capacity)
                Table = new InversionTable(capacity);

            var table = Table;

            for (int first = 0; first < Suffixes.Length; first += batchSize)
            {
                var batchStart = first;
                var batchEnd = Math.Min(Suffixes.Length, batchStart + batchSize);
                var candidatesPerStep = (long)tails.Count * (batchEnd - batchStart) * lastWords * junctions;
                FillInversionTable(table, tails, batchStart, batchEnd, cancellationToken);

                Parallel.For(0L, Prefixes.Length * headTasks, Options(processorCount, cancellationToken),
                    () => new SearchState(new VariationIndexes(Words.Length, outerCount, WithRepetition, set.Count), bufferLength),
                    (task, _, state) =>
                    {
                        SearchInverted((int)(task / headTasks), task % headTasks, depth, headCount > 0, set, table, tails, tailDepth, batchStart, candidatesPerStep, state, cancellationToken);
                        ReportTested(state, candidatesPerStep);
                        return state;
                    },
                    _ => { });
            }
        }

        private void FillInversionTable(InversionTable table, InversionTails tails, int firstSuffix, int endSuffix, CancellationToken cancellationToken)
        {
            table.Clear();

            for (int x = firstSuffix; x < endSuffix; x++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var suffixHash = Bin.Continue(0, SuffixesBytes[x]);
                var suffixInverse = Bin.InversePower(SuffixesBytes[x].Length);
                var payloadStart = (x - firstSuffix) * tails.Count;

                foreach (var target in SearchTargets)
                {
                    var beforeSuffix = (target - suffixHash) * suffixInverse;

                    for (int tail = 0; tail < tails.Count; tail++)
                    {
                        table.Add((beforeSuffix - tails.Hashes[tail]) * tails.Inverses[tail], payloadStart + tail);
                    }
                }
            }
        }

        private void SearchInverted(int prefix, long task, int depth, bool hasHead, SeparatorSet set, InversionTable table, InversionTails tails, int tailDepth, int firstSuffix,
            long candidatesPerStep, SearchState state, CancellationToken cancellationToken)
        {
            var variationIndexes = state.VariationIndexes;
            var outerCount = variationIndexes.Indexes.Length;
            var states = state.States;
            var wordsBinHashes = WordsBinHashes;
            var wordsBinPowers = WordsBinPowers;
            var lastWords = hasHead ? Words.Length : 1;
            var junctions = outerCount > 0 ? set.Count : 1;
            var separator = set.Segments[0];
            var mixedSeparators = set.MixedSegments;

            if (!variationIndexes.Start(task, depth))
                return;

            StartLevels(state, prefix);

            do
            {
                if ((++state.Iterations & CancellationCheckMask) == 0)
                {
                    ReportTested(state, candidatesPerStep);

                    if (cancellationToken.IsCancellationRequested)
                    {
                        variationIndexes.Stop();
                        return;
                    }
                }

                BuildLevels(state, separator, mixedSeparators);

                var headHash = (uint)states[outerCount].A;

                for (int junction = 0; junction < junctions; junction++)
                {
                    var hash = headHash;
                    if (outerCount > 0)
                        hash = hash * set.Segments[junction].BinPower + set.Segments[junction].BinHash;

                    for (int word = 0; word < lastWords; word++)
                    {
                        if (!variationIndexes.IsAvailable(word))
                            continue;

                        var key = hasHead ? hash * wordsBinPowers[word] + wordsBinHashes[word] : hash;
                        for (var slot = table.First(key); slot >= 0; slot = table.Next(slot, key))
                        {
                            DeliverInverted(prefix, hasHead ? word : -1, set, junction, variationIndexes, table.Payload(slot), tails, tailDepth, firstSuffix);
                        }
                    }
                }
            }
            while (variationIndexes.Advance(depth));

            variationIndexes.Stop();
        }

        private void DeliverInverted(int prefix, int lastWord, SeparatorSet set, int junction, VariationIndexes variationIndexes, int payload, InversionTails tails, int tailDepth, int firstSuffix)
        {
            var indexes = variationIndexes.Indexes;
            var head = Prefixes[prefix] + JoinWords(set, indexes, variationIndexes.Separators, false);
            if (lastWord >= 0)
                head += (indexes.Length > 0 ? set.Values[junction] : string.Empty) + Words[lastWord];

            var candidate = head + TailWords(set, tails, payload % tails.Count, tailDepth, lastWord >= 0) + Suffixes[firstSuffix + payload / tails.Count];
            var hash = HashFactory.Hash(candidate);
            if (Hashes.Contains(hash))
                OnMatch(hash, candidate);
        }

        private bool CanInvert(int count, int separatorsCount, int processorCount, out int tailDepth)
        {
            tailDepth = 0;

            if (!(SearchFactory is Bin) || SearchTargets.Length > InversionBudget)
                return false;

            var targetsCount = Math.Max(1, SearchTargets.Length);

            if (InversionTailDepth.HasValue)
            {
                tailDepth = Math.Min(InversionTailDepth.Value, WithRepetition ? count : 0);
                while (tailDepth > 0 && targetsCount * TailsCount(count, tailDepth, separatorsCount) > InversionBudget)
                    tailDepth--;

                return InversionTailDepth.Value >= 0;
            }

            var bestCost = Variations(count) * JunctionsCombinations(count, separatorsCount) * Prefixes.Length * Suffixes.Length * SuffixFinishCost / processorCount;
            var canInvert = false;

            for (int depth = 0; depth <= count; depth++)
            {
                var entriesPerSuffix = targetsCount * TailsCount(count, depth, separatorsCount);
                if (entriesPerSuffix > InversionBudget)
                    break;

                var batchSize = Math.Min(Suffixes.Length, Math.Max(1, Math.Floor(InversionBudget / entriesPerSuffix)));
                var batches = Math.Ceiling(Suffixes.Length / batchSize);
                var cost = entriesPerSuffix * Suffixes.Length * InversionInsertCost
                    + Prefixes.Length * Variations(count - depth) * JunctionsCombinations(count - depth, separatorsCount) * batches * InversionQueryCost / processorCount;

                if (cost < bestCost)
                {
                    bestCost = cost;
                    tailDepth = depth;
                    canInvert = true;
                }

                if (!WithRepetition)
                    break;
            }

            return canInvert;
        }

        private double TailsCount(int count, int tailDepth, int separatorsCount)
        {
            return InversionTails.GetCount(Words.Length, tailDepth, tailDepth < count, separatorsCount);
        }

        private static double JunctionsCombinations(int count, int separatorsCount)
        {
            return Math.Pow(separatorsCount, Math.Max(0, count - 1));
        }

        private void StartLevels(SearchState state, int prefix)
        {
            var length = Write(state.Buffer, 0, PrefixesBytes[prefix]);
            state.Offsets[0] = length;
            state.States[0] = SearchFactory.Begin();
            SearchFactory.Absorb(ref state.States[0], new ReadOnlySpan<byte>(state.Buffer, 0, length));
        }

        private void BuildLevels(SearchState state, Segment separator, Segment[] mixedSeparators)
        {
            if (mixedSeparators == null)
                BuildLevels(state, separator);
            else
                BuildMixedLevels(state, mixedSeparators);
        }

        private void BuildLevels(SearchState state, Segment separator)
        {
            var indexes = state.VariationIndexes.Indexes;
            var offsets = state.Offsets;
            var states = state.States;
            var wordsBytes = WordsBytes;
            var wordsBinHashes = WordsBinHashes;

            if (wordsBinHashes != null)
            {
                var wordsBinPowers = WordsBinPowers;

                for (int level = state.VariationIndexes.ChangedFrom; level < indexes.Length; level++)
                {
                    var hash = (uint)states[level].A;
                    var length = offsets[level];

                    if (level > 0)
                    {
                        hash = hash * separator.BinPower + separator.BinHash;
                        length += separator.Bytes.Length;
                    }

                    var word = indexes[level];
                    hash = hash * wordsBinPowers[word] + wordsBinHashes[word];
                    length += wordsBytes[word].Length;

                    offsets[level + 1] = length;
                    states[level + 1] = new HashState { A = hash, Length = length };
                }

                return;
            }

            var buffer = state.Buffer;
            var searchFactory = SearchFactory;

            for (int level = state.VariationIndexes.ChangedFrom; level < indexes.Length; level++)
            {
                var length = offsets[level];
                if (level > 0)
                    length = Write(buffer, length, separator.Bytes);
                length = Write(buffer, length, wordsBytes[indexes[level]]);

                offsets[level + 1] = length;
                states[level + 1] = states[level];
                searchFactory.Absorb(ref states[level + 1], new ReadOnlySpan<byte>(buffer, 0, length));
            }
        }

        private void BuildMixedLevels(SearchState state, Segment[] separators)
        {
            var indexes = state.VariationIndexes.Indexes;
            var separatorIndexes = state.VariationIndexes.Separators;
            var offsets = state.Offsets;
            var states = state.States;
            var wordsBytes = WordsBytes;
            var wordsBinHashes = WordsBinHashes;

            if (wordsBinHashes != null)
            {
                var wordsBinPowers = WordsBinPowers;

                for (int level = state.VariationIndexes.ChangedFrom; level < indexes.Length; level++)
                {
                    var hash = (uint)states[level].A;
                    var length = offsets[level];

                    if (level > 0)
                    {
                        var separator = separators[separatorIndexes[level]];
                        hash = hash * separator.BinPower + separator.BinHash;
                        length += separator.Bytes.Length;
                    }

                    var word = indexes[level];
                    hash = hash * wordsBinPowers[word] + wordsBinHashes[word];
                    length += wordsBytes[word].Length;

                    offsets[level + 1] = length;
                    states[level + 1] = new HashState { A = hash, Length = length };
                }

                return;
            }

            var buffer = state.Buffer;
            var searchFactory = SearchFactory;

            for (int level = state.VariationIndexes.ChangedFrom; level < indexes.Length; level++)
            {
                var length = offsets[level];
                if (level > 0)
                    length = Write(buffer, length, separators[separatorIndexes[level]].Bytes);
                length = Write(buffer, length, wordsBytes[indexes[level]]);

                offsets[level + 1] = length;
                states[level + 1] = states[level];
                searchFactory.Absorb(ref states[level + 1], new ReadOnlySpan<byte>(buffer, 0, length));
            }
        }

        private void ReportTested(SearchState state, long candidatesPerStep)
        {
            var iterations = state.Iterations;
            Interlocked.Add(ref _testedCandidates, unchecked((uint)(iterations - state.ReportedIterations)) * candidatesPerStep);
            state.ReportedIterations = iterations;
        }

        private void Deliver(ulong searchHash, string candidate)
        {
            if (ReferenceEquals(SearchFactory, HashFactory))
            {
                OnMatch(searchHash, candidate);
                return;
            }

            var hash = HashFactory.Hash(candidate);
            if (Hashes.Contains(hash))
                OnMatch(hash, candidate);
        }

        private string JoinWords(SeparatorSet set, int[] indexes, int[] separators, bool separatorFirst)
        {
            var builder = new StringBuilder();
            for (int position = 0; position < indexes.Length; position++)
            {
                if (position > 0 || separatorFirst)
                    builder.Append(set.Values[separators[position]]);

                builder.Append(Words[indexes[position]]);
            }

            return builder.ToString();
        }

        private string TailWords(SeparatorSet set, InversionTails tails, int tail, int tailDepth, bool hasHead)
        {
            var indexes = new int[tailDepth];
            var separators = new int[tailDepth];
            tails.Decode(tail, indexes, separators);

            return JoinWords(set, indexes, separators, hasHead);
        }

        private double EstimateCandidates()
        {
            var total = 0.0;

            for (int count = MinCount; count <= MaxCount; count++)
            {
                var variations = Variations(count);

                if (variations <= 0)
                    break;

                total += variations * SeparatorCombinations(count, count == 1 ? 1 : SeparatorsCount);
            }

            return total * Prefixes.Length * Suffixes.Length;
        }

        private double Variations(int count)
        {
            var variations = 1.0;
            for (int i = 0; i < count; i++)
            {
                variations *= WithRepetition ? Words.Length : Words.Length - i;
            }

            return variations;
        }

        private int Depth(int count, int separatorsCount, int processorCount, out long tasksCount)
        {
            var depth = 0;
            tasksCount = 1;

            while (depth < count && tasksCount < (long)processorCount * TasksPerProcessor)
            {
                tasksCount *= VariationIndexes.Radix(Words.Length, depth, separatorsCount);
                depth++;
            }

            return depth;
        }

        private int HeadDepth(int headCount, int separatorsCount, int processorCount, out long headTasks)
        {
            var depth = 0;
            headTasks = 1;

            while (depth < headCount && Prefixes.Length * headTasks < (long)processorCount * TasksPerProcessor)
            {
                headTasks *= VariationIndexes.Radix(Words.Length, depth, separatorsCount);
                depth++;
            }

            return depth;
        }

        private int BufferLength(int count, int separatorLength, int suffixLength)
        {
            return MaxLength(PrefixesBytes) + count * MaxLength(WordsBytes) + Math.Max(0, count - 1) * separatorLength + suffixLength;
        }

        private static ParallelOptions Options(int processorCount, CancellationToken cancellationToken)
        {
            return new ParallelOptions
            {
                MaxDegreeOfParallelism = processorCount,
                CancellationToken = cancellationToken,
            };
        }

        private static int Write(byte[] buffer, int offset, byte[] value)
        {
            value.AsSpan().CopyTo(buffer.AsSpan(offset));
            return offset + value.Length;
        }

        private byte[][] Encode(string[] values)
        {
            return values.Select(HashFactory.GetBytes).ToArray();
        }

        private static int MaxLength(byte[][] values)
        {
            return values.Length == 0 ? 0 : values.Max(c => c.Length);
        }

        private class Segment
        {
            public byte[] Bytes { get; }
            public uint BinHash { get; }
            public uint BinPower { get; }

            public Segment(byte[] bytes)
            {
                Bytes = bytes;
                BinHash = Bin.Continue(0, bytes);
                BinPower = Bin.Power(bytes.Length);
            }
        }

        private class SeparatorSet
        {
            public string[] Values { get; }
            public byte[][] Bytes { get; }
            public Segment[] Segments { get; }
            public Segment[] MixedSegments { get; }
            public int Count => Values.Length;

            public SeparatorSet(string[] values, byte[][] bytes)
            {
                Values = values;
                Bytes = bytes;
                Segments = bytes.Select(separator => new Segment(separator)).ToArray();
                MixedSegments = Segments.Length > 1 ? Segments : null;
            }
        }

        private class SearchState
        {
            public VariationIndexes VariationIndexes { get; }
            public byte[] Buffer { get; }
            public int[] Offsets { get; }
            public HashState[] States { get; }
            public List<LaneHit> Hits { get; } = new List<LaneHit>();
            public int Iterations { get; set; }
            public int ReportedIterations { get; set; }

            public SearchState(VariationIndexes variationIndexes, int bufferLength)
            {
                VariationIndexes = variationIndexes;
                Buffer = new byte[bufferLength];
                Offsets = new int[variationIndexes.Indexes.Length + 1];
                States = new HashState[variationIndexes.Indexes.Length + 1];
            }
        }
    }
}
