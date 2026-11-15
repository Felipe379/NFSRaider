using NFSRaider.Hash;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace NFSRaider.Raider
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

        private HashFactory HashFactory { get; }
        private HashSet<ulong> Hashes { get; }
        private bool WithRepetition { get; }
        private Action<ulong, string> OnMatch { get; }
        private int MinCount { get; }
        private int MaxCount { get; }
        private int SeparatorsCount { get; }
        private bool UseSimd { get; }
        private int InversionBudget { get; }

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

        public BruteforceSearch(HashFactory hashFactory, HashSet<ulong> hashes, bool withRepetition, Action<ulong, string> onMatch, string[] words, string[] prefixes, string[] suffixes,
            int minCount, int maxCount, int separatorsCount, bool useSimd, int inversionBudget = DefaultInversionBudget)
        {
            HashFactory = hashFactory;
            Hashes = hashes;
            WithRepetition = withRepetition;
            OnMatch = onMatch;
            MinCount = minCount;
            MaxCount = maxCount;
            SeparatorsCount = separatorsCount;
            UseSimd = useSimd;
            InversionBudget = inversionBudget;
            Words = words;
            WordsBytes = Encode(words);
            Prefixes = prefixes;
            PrefixesBytes = Encode(prefixes);
            Suffixes = suffixes;
            SuffixesBytes = Encode(suffixes);
            UseTargets(hashFactory, hashes);
        }

        public void UseInnerTargets(HashSet<ulong> innerTargets)
        {
            if (!(HashFactory is VltBin || HashFactory is VltVlt))
                throw new InvalidOperationException($"Inner targets are only supported for {nameof(VltBin)} and {nameof(VltVlt)}.");

            UseTargets(HashFactory is VltBin ? new Bin() : new Vlt(), innerTargets);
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
                    if (filter.MayContain(hash) && hashes.Contains(hash))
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
            if (!Prepared)
            {
                if ((HashFactory is VltBin || HashFactory is VltVlt) && EstimateCandidates() >= InnerTargetsThreshold)
                    UseTargets(HashFactory is VltBin ? new Bin() : new Vlt(), FindInnerTargets(Hashes, 0, 1L << 32, processorCount, cancellationToken));

                Prepared = true;
            }

            if (SearchHashes.Count == 0)
                return;

            var separatorsBytes = Encode(separators);

            if (CanInvert(count, out var tailDepth))
            {
                for (int s = 0; s < separators.Length; s++)
                {
                    RunInverted(count, tailDepth, separators[s], separatorsBytes[s], processorCount, cancellationToken);
                }
            }
            else if (!RunLanes(count, separators, separatorsBytes, processorCount, cancellationToken))
            {
                RunSuffixes(count, separators, separatorsBytes, processorCount, cancellationToken);
            }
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

        private void RunSuffixes(int count, string[] separators, byte[][] separatorsBytes, int processorCount, CancellationToken cancellationToken)
        {
            var bufferLength = BufferLength(count, MaxLength(separatorsBytes), MaxLength(SuffixesBytes));
            var depth = Depth(count, processorCount, out var tasksCount);

            Parallel.For(0L, tasksCount, Options(processorCount, cancellationToken),
                () => new SearchState(new VariationIndexes(Words.Length, count, WithRepetition), bufferLength),
                (task, _, state) =>
                {
                    SearchSuffixes(task, depth, separators, separatorsBytes, state, cancellationToken);
                    return state;
                },
                _ => { });
        }

        private void SearchSuffixes(long task, int depth, string[] separators, byte[][] separatorsBytes, SearchState state, CancellationToken cancellationToken)
        {
            var variationIndexes = state.VariationIndexes;
            var count = variationIndexes.Indexes.Length;
            var searchFactory = SearchFactory;
            var searchHashes = SearchHashes;
            var searchFilter = SearchFilter;
            var suffixesBytes = SuffixesBytes;
            var buffer = state.Buffer;
            var offsets = state.Offsets;
            var states = state.States;

            for (int s = 0; s < separatorsBytes.Length; s++)
            {
                var separator = new Segment(separatorsBytes[s]);

                for (int p = 0; p < PrefixesBytes.Length; p++)
                {
                    if (!variationIndexes.Start(task, depth))
                        return;

                    StartLevels(state, p);

                    do
                    {
                        if ((++state.Iterations & CancellationCheckMask) == 0 && cancellationToken.IsCancellationRequested)
                        {
                            variationIndexes.Stop();
                            return;
                        }

                        BuildLevels(state, separator);

                        var head = offsets[count];
                        for (int x = 0; x < suffixesBytes.Length; x++)
                        {
                            var length = Write(buffer, head, suffixesBytes[x]);
                            var hash = searchFactory.Finish(states[count], new ReadOnlySpan<byte>(buffer, 0, length));
                            if (searchFilter.MayContain(hash) && searchHashes.Contains(hash))
                                Deliver(hash, Prefixes[p] + JoinWords(separators[s], variationIndexes.Indexes) + Suffixes[x]);
                        }
                    }
                    while (variationIndexes.Advance(depth));

                    variationIndexes.Stop();
                }
            }
        }

        private bool RunLanes(int count, string[] separators, byte[][] separatorsBytes, int processorCount, CancellationToken cancellationToken)
        {
            if (!UseSimd || !LaneTable.IsSupported(SearchFactory))
                return false;

            var preferSuffixes = PreferSuffixesTable(count);

            if (preferSuffixes && TryRunSuffixesTable(count, separators, separatorsBytes, processorCount, cancellationToken))
                return true;

            if (TryRunWordsTables(count, separators, separatorsBytes, processorCount, cancellationToken))
                return true;

            return !preferSuffixes && TryRunSuffixesTable(count, separators, separatorsBytes, processorCount, cancellationToken);
        }

        private bool PreferSuffixesTable(int count)
        {
            var lanes = LaneTable.GetLaneCount(SearchFactory);
            var heads = Prefixes.Length * Math.Pow(Words.Length, count - 1);
            var suffixesCost = heads * Words.Length * (HeadStepCost + Math.Ceiling((double)Suffixes.Length / lanes)) + PlacementCost * Suffixes.Length;
            var wordsCost = heads * Suffixes.Length * (HeadStepCost + Math.Ceiling((double)Words.Length / lanes)) + PlacementCost * Suffixes.Length * Words.Length;

            return suffixesCost <= wordsCost;
        }

        private bool TryRunSuffixesTable(int count, string[] separators, byte[][] separatorsBytes, int processorCount, CancellationToken cancellationToken)
        {
            if (!LaneTable.CanCreate(SearchFactory, SuffixesBytes.Select(suffix => suffix.Length)))
                return false;

            cancellationToken.ThrowIfCancellationRequested();
            var table = LaneTable.Create(SearchFactory, SuffixesBytes);

            for (int s = 0; s < separators.Length; s++)
            {
                RunLaneTable(count, separators[s], separatorsBytes[s], table, -1, processorCount, cancellationToken);
            }

            return true;
        }

        private bool TryRunWordsTables(int count, string[] separators, byte[][] separatorsBytes, int processorCount, CancellationToken cancellationToken)
        {
            var longestSuffix = MaxLength(SuffixesBytes);

            if (!LaneTable.CanCreate(SearchFactory, WordsBytes.Select(word => word.Length + longestSuffix)))
                return false;

            for (int x = 0; x < Suffixes.Length; x++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var suffixBytes = SuffixesBytes[x];
                var table = LaneTable.Create(SearchFactory, WordsBytes.Select(word => word.Concat(suffixBytes).ToArray()).ToArray());

                for (int s = 0; s < separators.Length; s++)
                {
                    RunLaneTable(count - 1, separators[s], separatorsBytes[s], table, x, processorCount, cancellationToken);
                }
            }

            return true;
        }

        private void RunLaneTable(int headCount, string separator, byte[] separatorBytes, LaneTable table, int suffix, int processorCount, CancellationToken cancellationToken)
        {
            var bufferLength = BufferLength(headCount, separatorBytes.Length, separatorBytes.Length);
            var segment = new Segment(separatorBytes);
            var depth = 0;
            var headTasks = 1L;

            while (depth < headCount && Prefixes.Length * headTasks < (long)processorCount * TasksPerProcessor)
            {
                headTasks *= Words.Length;
                depth++;
            }

            Parallel.For(0L, Prefixes.Length * headTasks, Options(processorCount, cancellationToken),
                () => new SearchState(new VariationIndexes(Words.Length, headCount, WithRepetition), bufferLength),
                (task, _, state) =>
                {
                    SearchLanes((int)(task / headTasks), task % headTasks, depth, separator, segment, table, suffix, state, cancellationToken);
                    return state;
                },
                _ => { });
        }

        private void SearchLanes(int prefix, long task, int depth, string separator, Segment segment, LaneTable table, int suffix, SearchState state, CancellationToken cancellationToken)
        {
            var variationIndexes = state.VariationIndexes;
            var headCount = variationIndexes.Indexes.Length;
            var separatorBeforeItem = suffix >= 0 && headCount > 0;
            var buffer = state.Buffer;
            var searchFilter = SearchFilter;
            var searchHashes = SearchHashes;
            var hits = state.Hits;
            var stepsPerCheck = Math.Max(1, (CancellationCheckMask + 1) / Math.Max(1, table.Count));
            var stepsUntilCheck = stepsPerCheck;

            if (!variationIndexes.Start(task, depth))
                return;

            StartLevels(state, prefix);

            do
            {
                if (--stepsUntilCheck == 0)
                {
                    stepsUntilCheck = stepsPerCheck;

                    if (cancellationToken.IsCancellationRequested)
                    {
                        variationIndexes.Stop();
                        return;
                    }
                }

                BuildLevels(state, segment);

                var head = state.States[headCount];
                var length = state.Offsets[headCount];

                if (separatorBeforeItem)
                {
                    length = Write(buffer, length, segment.Bytes);
                    SearchFactory.Absorb(ref head, new ReadOnlySpan<byte>(buffer, 0, length));
                }

                table.Search(head, new ReadOnlySpan<byte>(buffer, 0, length), searchFilter, searchHashes, hits);

                if (hits.Count > 0)
                {
                    DeliverHits(prefix, separator, suffix, variationIndexes.Indexes, hits);
                    hits.Clear();
                }
            }
            while (variationIndexes.Advance(depth));

            variationIndexes.Stop();
        }

        private void DeliverHits(int prefix, string separator, int suffix, int[] indexes, List<LaneHit> hits)
        {
            var head = Prefixes[prefix] + JoinWords(separator, indexes);

            foreach (var hit in hits)
            {
                if (suffix < 0)
                {
                    Deliver(hit.Hash, head + Suffixes[hit.Item]);
                    continue;
                }

                if (!WithRepetition && Array.IndexOf(indexes, hit.Item) >= 0)
                    continue;

                Deliver(hit.Hash, head + (indexes.Length > 0 ? separator : string.Empty) + Words[hit.Item] + Suffixes[suffix]);
            }
        }

        private void RunInverted(int count, int tailDepth, string separator, byte[] separatorBytes, int processorCount, CancellationToken cancellationToken)
        {
            var headCount = count - tailDepth;
            var tails = new InversionTails(WordsBytes, tailDepth, headCount > 0, separatorBytes);
            var entriesPerSuffix = (long)SearchTargets.Length * tails.Count;
            var batchSize = (int)Math.Min(Suffixes.Length, Math.Max(1, InversionBudget / entriesPerSuffix));
            var capacity = (int)(entriesPerSuffix * batchSize);
            var bufferLength = BufferLength(headCount, separatorBytes.Length, 0);
            var depth = Depth(headCount, processorCount, out var tasksCount);
            var segment = new Segment(separatorBytes);

            if (Table == null || Table.Capacity < capacity)
                Table = new InversionTable(capacity);

            var table = Table;

            for (int first = 0; first < Suffixes.Length; first += batchSize)
            {
                var batchStart = first;
                FillInversionTable(table, tails, batchStart, Math.Min(Suffixes.Length, batchStart + batchSize), cancellationToken);

                Parallel.For(0L, tasksCount, Options(processorCount, cancellationToken),
                    () => new SearchState(new VariationIndexes(Words.Length, headCount, WithRepetition), bufferLength),
                    (task, _, state) =>
                    {
                        SearchInverted(task, depth, separator, segment, table, tails, tailDepth, batchStart, state, cancellationToken);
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

        private void SearchInverted(long task, int depth, string separator, Segment segment, InversionTable table, InversionTails tails, int tailDepth, int firstSuffix,
            SearchState state, CancellationToken cancellationToken)
        {
            var variationIndexes = state.VariationIndexes;
            var headCount = variationIndexes.Indexes.Length;
            var states = state.States;

            for (int p = 0; p < PrefixesBytes.Length; p++)
            {
                if (!variationIndexes.Start(task, depth))
                    return;

                StartLevels(state, p);

                do
                {
                    if ((++state.Iterations & CancellationCheckMask) == 0 && cancellationToken.IsCancellationRequested)
                    {
                        variationIndexes.Stop();
                        return;
                    }

                    BuildLevels(state, segment);

                    var key = (uint)states[headCount].A;
                    for (var slot = table.First(key); slot >= 0; slot = table.Next(slot, key))
                    {
                        var payload = table.Payload(slot);
                        var suffix = firstSuffix + payload / tails.Count;
                        var candidate = Prefixes[p] + JoinWords(separator, variationIndexes.Indexes) + TailWords(separator, payload % tails.Count, tailDepth, headCount > 0) + Suffixes[suffix];
                        var hash = HashFactory.Hash(candidate);
                        if (Hashes.Contains(hash))
                            OnMatch(hash, candidate);
                    }
                }
                while (variationIndexes.Advance(depth));

                variationIndexes.Stop();
            }
        }

        private bool CanInvert(int count, out int tailDepth)
        {
            tailDepth = 0;

            if (!(SearchFactory is Bin) || SearchTargets.Length > InversionBudget)
                return false;

            var entries = (long)Math.Max(1, SearchTargets.Length);

            if (WithRepetition)
            {
                while (tailDepth < count && entries * Words.Length <= InversionBudget)
                {
                    entries *= Words.Length;
                    tailDepth++;
                }
            }

            return tailDepth > 0 || Suffixes.Length > 1;
        }

        private void StartLevels(SearchState state, int prefix)
        {
            var length = Write(state.Buffer, 0, PrefixesBytes[prefix]);
            state.Offsets[0] = length;
            state.States[0] = SearchFactory.Begin();
            SearchFactory.Absorb(ref state.States[0], new ReadOnlySpan<byte>(state.Buffer, 0, length));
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

        private string JoinWords(string separator, int[] indexes)
        {
            return string.Join(separator, indexes.Select(i => Words[i]));
        }

        private string TailWords(string separator, int tail, int tailDepth, bool hasHead)
        {
            var indexes = new int[tailDepth];
            for (int position = tailDepth - 1; position >= 0; position--)
            {
                indexes[position] = tail % Words.Length;
                tail /= Words.Length;
            }

            var joined = JoinWords(separator, indexes);

            return hasHead && tailDepth > 0 ? separator + joined : joined;
        }

        private double EstimateCandidates()
        {
            var total = 0.0;

            for (int count = MinCount; count <= MaxCount; count++)
            {
                var variations = 1.0;
                for (int i = 0; i < count; i++)
                {
                    variations *= WithRepetition ? Words.Length : Words.Length - i;
                }

                if (variations <= 0)
                    break;

                total += variations * (count == 1 ? 1 : SeparatorsCount);
            }

            return total * Prefixes.Length * Suffixes.Length;
        }

        private int Depth(int count, int processorCount, out long tasksCount)
        {
            var depth = 0;
            tasksCount = 1;

            while (depth < count && tasksCount < (long)processorCount * TasksPerProcessor)
            {
                tasksCount *= Words.Length;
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

        private class SearchState
        {
            public VariationIndexes VariationIndexes { get; }
            public byte[] Buffer { get; }
            public int[] Offsets { get; }
            public HashState[] States { get; }
            public List<LaneHit> Hits { get; } = new List<LaneHit>();
            public int Iterations { get; set; }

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
