using NFSRaider.Enums;
using NFSRaider.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NFSRaider.Results
{
    public class ResultsList
    {
        private const string CollapsedMarker = "[+] ";
        private const string ExpandedMarker = "[-] ";
        private const string ChildIndent = "    ";

        private readonly HashSet<(ulong Hash, bool IsHash64, bool IsUnmatching)> _expanded = new HashSet<(ulong Hash, bool IsHash64, bool IsUnmatching)>();
        private readonly Dictionary<(ulong Hash, bool IsHash64), HashGroups> _hashGroups = new Dictionary<(ulong Hash, bool IsHash64), HashGroups>();
        private readonly Dictionary<(ulong Hash, bool IsHash64), HashStatus> _hashStatuses = new Dictionary<(ulong Hash, bool IsHash64), HashStatus>();
        private readonly int[] _statusCounts = new int[Enum.GetValues<HashStatus>().Length];
        private readonly Dictionary<string, ulong> _keptValues = new Dictionary<string, ulong>();
        private readonly List<ResultsGroup> _pendingGroups = new List<ResultsGroup>();
        private readonly HashSet<ResultsGroup> _pendingGroupsSet = new HashSet<ResultsGroup>();
        private readonly StringBuilder _lineBuilder = new StringBuilder();
        private ResultsListOptions _options = new ResultsListOptions();
        private List<(string Literal, ResultsPlaceholder? Placeholder)> _formatParts = ParseFormat(new ResultsListOptions().Format);
        private bool _sortedInsert;
        private bool _needsRebuild;
        private bool _rowsDirty;
        private int _rowGroups;

        public List<ResultsGroup> Groups { get; private set; } = new List<ResultsGroup>();
        public List<ResultsRow> Rows { get; } = new List<ResultsRow>();
        public int MaxStringLength { get; private set; }

        public static bool CanAppend(ResultsColumn? sortColumn)
        {
            return sortColumn == null || sortColumn == ResultsColumn.Hash;
        }

        public int CountOf(HashStatus status)
        {
            return _statusCounts[(int)status];
        }

        public void Build(IEnumerable<RaiderResult> results, ResultsListOptions options)
        {
            Reset(options);

            var items = results.Select(Copy);

            switch (options.SortColumn)
            {
                case ResultsColumn.Hash:
                    items = options.SortDescending ? items.OrderByDescending(c => c.Hash) : items.OrderBy(c => c.Hash);
                    break;
                case ResultsColumn.Type:
                    items = options.SortDescending ? items.OrderByDescending(c => c.HashType) : items.OrderBy(c => c.HashType);
                    break;
                case ResultsColumn.String:
                    items = options.SortDescending ? items.OrderByDescending(c => c.Value, StringComparer.Ordinal) : items.OrderBy(c => c.Value, StringComparer.Ordinal);
                    break;
                case ResultsColumn.Status:
                    items = options.SortDescending ? items.OrderByDescending(c => c.Status) : items.OrderBy(c => c.Status);
                    break;
                default:
                    break;
            }

            _sortedInsert = false;

            foreach (var item in items)
            {
                Add(item);
            }

            BuildRows();
        }

        public bool TryAppend(IEnumerable<RaiderResult> results, ResultsListOptions options)
        {
            if (!_options.SameAs(options) || !CanAppend(options.SortColumn))
                return false;

            _sortedInsert = options.SortColumn == ResultsColumn.Hash;
            _needsRebuild = false;

            foreach (var result in results)
            {
                Add(Copy(result));

                if (_needsRebuild)
                    return false;
            }

            MergePendingGroups();
            RefreshRows();
            return true;
        }

        public void Clear()
        {
            _expanded.Clear();
            Reset(_options);
            BuildRows();
        }

        public string GetGroupText(int row)
        {
            var current = Rows[row];

            if (!current.IsHeader || !current.Group.IsExpandable)
                return string.Empty;

            return (IsExpanded(current.Group) ? ExpandedMarker : CollapsedMarker) + current.Group.Children.Count;
        }

        public string GetCellText(int row, ResultsColumn column)
        {
            var current = Rows[row];
            var group = current.Group;

            switch (column)
            {
                case ResultsColumn.Hash:
                    return HashText(group);
                case ResultsColumn.Type:
                    return current.IsHeader ? MaskText<HashType>(group.TypesMask) : group.Children[current.Child].HashType.GetDisplayName();
                case ResultsColumn.Status:
                    return current.IsHeader ? MaskText<HashStatus>(group.StatusesMask) : group.Children[current.Child].Status.GetDisplayName();
                default:
                    return StringText(current);
            }
        }

        public bool Toggle(int row)
        {
            var current = Rows[row];

            if (!current.IsHeader || !current.Group.IsExpandable)
                return false;

            if (!_expanded.Remove(GroupKey(current.Group)))
                _expanded.Add(GroupKey(current.Group));

            BuildRows();
            return true;
        }

        public bool Expand(int row)
        {
            var current = Rows[row];

            if (!current.IsHeader || !current.Group.IsExpandable || !_expanded.Add(GroupKey(current.Group)))
                return false;

            BuildRows();
            return true;
        }

        public bool Collapse(int row, out int headerRow)
        {
            var current = Rows[row];
            headerRow = row;

            if (!current.Group.IsExpandable || !_expanded.Remove(GroupKey(current.Group)))
                return false;

            BuildRows();
            headerRow = Rows.IndexOf(new ResultsRow(current.Group, -1));
            return true;
        }

        public int Find(string text, StringComparison comparison, int currentRow, bool forward)
        {
            var entries = GetEntries();

            if (entries.Count == 0)
                return -1;

            var start = currentRow >= 0 && currentRow < Rows.Count ? entries.IndexOf(Rows[currentRow]) : -1;

            for (int step = 1; step <= entries.Count; step++)
            {
                var index = start < 0
                    ? (forward ? step - 1 : entries.Count - step)
                    : ((start + (forward ? step : -step)) % entries.Count + entries.Count) % entries.Count;

                if (EntryMatches(entries[index], text, comparison))
                    return Reveal(entries[index]);
            }

            return -1;
        }

        public List<int> FindAll(string text, StringComparison comparison)
        {
            var matches = new HashSet<ResultsRow>(GetEntries().Where(c => EntryMatches(c, text, comparison)));
            var expandedAny = false;

            foreach (var match in matches)
            {
                if (!match.IsHeader)
                    expandedAny |= _expanded.Add(GroupKey(match.Group));
            }

            if (expandedAny)
                BuildRows();

            var rows = new List<int>();

            for (int i = 0; i < Rows.Count; i++)
            {
                if (matches.Contains(Rows[i]))
                    rows.Add(i);
            }

            return rows;
        }

        public List<string> GetExportLines()
        {
            return ExportLines(Enumerable.Range(0, Rows.Count));
        }

        public List<string> GetExportLines(IEnumerable<int> rows)
        {
            return ExportLines(rows.OrderBy(c => c));
        }

        public List<string> GetHashes(IEnumerable<int> rows)
        {
            return rows.OrderBy(c => c).Select(c => HashText(Rows[c].Group)).ToList();
        }

        public List<string> GetStrings(IEnumerable<int> rows)
        {
            var strings = new List<string>();

            foreach (var row in rows.OrderBy(c => c))
            {
                var current = Rows[row];
                var group = current.Group;

                if (!current.IsHeader)
                    strings.Add(group.Children[current.Child].Value);
                else if (!group.IsExpandable || !IsExpanded(group))
                    strings.AddRange(group.Header.Concat(group.Children).Select(c => c.Value).Distinct());
                else
                    strings.AddRange(group.Header.Select(c => c.Value).Distinct());
            }

            return strings;
        }

        public List<string> GetJoinedStrings(IEnumerable<int> rows)
        {
            var strings = new List<string>();

            foreach (var row in rows.OrderBy(c => c))
            {
                var current = Rows[row];
                var group = current.Group;

                if (!current.IsHeader)
                    strings.Add(group.Children[current.Child].Value);
                else if (!group.IsExpandable || !IsExpanded(group))
                    strings.Add(group.CollapsedValue);
                else if (group.Header.Count > 0)
                    strings.Add(group.HeaderValue);
            }

            return strings;
        }

        private List<string> ExportLines(IEnumerable<int> sortedRows)
        {
            var lines = new List<string>();

            foreach (var row in sortedRows)
            {
                var current = Rows[row];
                var group = current.Group;

                if (!current.IsHeader)
                    lines.Add(FormatLine(group, group.Children[current.Child].Value, group.Children[current.Child].HashType.GetDisplayName()));
                else if (!group.IsExpandable || !IsExpanded(group))
                    lines.Add(FormatLine(group, group.CollapsedValue, MaskText<HashType>(group.TypesMask)));
                else if (group.Header.Count > 0)
                    lines.Add(FormatLine(group, group.HeaderValue, MaskText<HashType>(group.Header.Aggregate(0, (mask, item) => mask | 1 << (int)item.HashType))));
            }

            return lines;
        }

        private void Reset(ResultsListOptions options)
        {
            _options = options;
            _formatParts = ParseFormat(options.Format);
            _hashGroups.Clear();
            _hashStatuses.Clear();
            Array.Clear(_statusCounts);
            _keptValues.Clear();
            _pendingGroups.Clear();
            _pendingGroupsSet.Clear();
            _needsRebuild = false;
            Groups = new List<ResultsGroup>();
            MaxStringLength = 0;
        }

        private RaiderResult Copy(RaiderResult result)
        {
            return new RaiderResult
            {
                Hash = _options.ReverseHashes ? Hashes.Reverse(result.Hash, result.IsHash64) : result.Hash,
                Value = result.Value,
                Status = result.Status,
                KnownStart = result.KnownStart,
                HashType = result.HashType,
            };
        }

        private void Add(RaiderResult item)
        {
            if (_options.IgnoreRepeatedStrings && item.Value != null)
            {
                if (_keptValues.TryGetValue(item.Value, out var keptHash))
                {
                    if (_sortedInsert && CompareHashes(item.Hash, keptHash) < 0)
                        _needsRebuild = true;

                    return;
                }

                _keptValues.Add(item.Value, item.Hash);
            }

            if (!_options.GroupByHashes)
            {
                var group = NewGroup((item.Hash, item.IsHash64), ResultsGroupKind.Normal);
                group.AddChild(item);
                InsertGroup(group, null);
                Touched(group);
                return;
            }

            var key = (item.Hash, item.IsHash64);

            if (!_hashGroups.TryGetValue(key, out var hashGroups))
            {
                hashGroups = new HashGroups();
                _hashGroups.Add(key, hashGroups);
            }

            if (!SplitsUnmatching())
            {
                AddToHash(key, hashGroups, item);
                return;
            }

            hashGroups.Items ??= new List<RaiderResult>();
            hashGroups.Items.Add(item);

            if (item.Status == HashStatus.Unresolved && !string.IsNullOrEmpty(item.KnownStart) && hashGroups.KnownStarts?.Contains(item.KnownStart) != true)
                Regroup(key, hashGroups);
            else
                AddToHash(key, hashGroups, item);
        }

        private bool SplitsUnmatching()
        {
            return _options.SeparateUnmatching || _options.IgnoreUnmatching;
        }

        private void AddToHash((ulong Hash, bool IsHash64) key, HashGroups hashGroups, RaiderResult item)
        {
            if (item.Status == HashStatus.Unresolved)
            {
                hashGroups.Main ??= InsertGroup(NewGroup(key, ResultsGroupKind.Unresolved), null);
                hashGroups.Main.Kind = ResultsGroupKind.Unresolved;
                hashGroups.Main.AddHeader(item);
                Touched(hashGroups.Main);
            }
            else if (!SplitsUnmatching() || hashGroups.KnownStarts == null || StartsWithAny(item.Value, hashGroups.KnownStarts))
            {
                hashGroups.Main ??= InsertGroup(NewGroup(key, ResultsGroupKind.Normal), null);
                hashGroups.Main.AddChild(item);
                Touched(hashGroups.Main);
            }
            else if (!_options.IgnoreUnmatching)
            {
                hashGroups.Unmatching ??= InsertGroup(NewGroup(key, ResultsGroupKind.Unmatching), hashGroups.Main);
                hashGroups.Unmatching.AddChild(item);
                Touched(hashGroups.Unmatching);
            }
        }

        private void Regroup((ulong Hash, bool IsHash64) key, HashGroups hashGroups)
        {
            var oldGroups = new[] { hashGroups.Main, hashGroups.Unmatching }.Where(c => c != null).ToList();
            var position = oldGroups.Count > 0 ? Groups.IndexOf(oldGroups[0]) : -1;
            var wasPending = oldGroups.Count > 0 && _pendingGroupsSet.Contains(oldGroups[0]);

            foreach (var oldGroup in oldGroups)
            {
                Groups.Remove(oldGroup);
                RemovePending(oldGroup);
            }

            var items = hashGroups.Items;
            hashGroups.Items = new List<RaiderResult>();
            hashGroups.Main = null;
            hashGroups.Unmatching = null;
            hashGroups.KnownStarts = items
                .Where(c => c.Status == HashStatus.Unresolved && !string.IsNullOrEmpty(c.KnownStart))
                .Select(c => c.KnownStart)
                .Distinct()
                .ToList();

            if (position >= 0)
            {
                hashGroups.Main = NewGroup(key, ResultsGroupKind.Unresolved);
                Groups.Insert(position, hashGroups.Main);

                if (wasPending)
                    AddPending(hashGroups.Main);
            }

            _rowsDirty = true;
            SetHashStatus(key, HashStatus.Unknown, true);

            foreach (var item in items)
            {
                hashGroups.Items.Add(item);
                AddToHash(key, hashGroups, item);
            }
        }

        private ResultsGroup InsertGroup(ResultsGroup group, ResultsGroup sibling)
        {
            if (sibling != null)
            {
                Groups.Insert(Groups.IndexOf(sibling) + 1, group);
                _rowsDirty = true;

                if (_pendingGroupsSet.Contains(sibling))
                    AddPending(group);
            }
            else
            {
                Groups.Add(group);

                if (_sortedInsert)
                    AddPending(group);
            }

            return group;
        }

        private void AddPending(ResultsGroup group)
        {
            _pendingGroups.Add(group);
            _pendingGroupsSet.Add(group);
        }

        private void RemovePending(ResultsGroup group)
        {
            if (_pendingGroupsSet.Remove(group))
                _pendingGroups.Remove(group);
        }

        private void MergePendingGroups()
        {
            if (_pendingGroups.Count == 0)
                return;

            var pending = _options.SortDescending
                ? _pendingGroups.OrderByDescending(c => c.Hash).ToList()
                : _pendingGroups.OrderBy(c => c.Hash).ToList();
            var merged = new List<ResultsGroup>(Groups.Count);
            var next = 0;

            foreach (var group in Groups)
            {
                if (_pendingGroupsSet.Contains(group))
                    continue;

                while (next < pending.Count && CompareHashes(pending[next].Hash, group.Hash) < 0)
                {
                    merged.Add(pending[next++]);
                }

                merged.Add(group);
            }

            while (next < pending.Count)
            {
                merged.Add(pending[next++]);
            }

            Groups = merged;
            _pendingGroups.Clear();
            _pendingGroupsSet.Clear();
            _rowsDirty = true;
        }

        private void Touched(ResultsGroup group)
        {
            MaxStringLength = Math.Max(MaxStringLength, ChildIndent.Length + group.MaxValueLength + 12);
            SetHashStatus((group.Hash, group.IsHash64), group.Status, false);

            if (!_rowsDirty && IsExpanded(group))
                _rowsDirty = true;
        }

        private void SetHashStatus((ulong Hash, bool IsHash64) key, HashStatus status, bool reset)
        {
            var exists = _hashStatuses.TryGetValue(key, out var current);

            if (exists && !reset && status <= current)
                return;

            if (exists)
                _statusCounts[(int)current]--;

            _hashStatuses[key] = status;
            _statusCounts[(int)status]++;
        }

        private int CompareHashes(ulong first, ulong second)
        {
            var comparison = first.CompareTo(second);
            return _options.SortDescending ? -comparison : comparison;
        }

        private static ResultsGroup NewGroup((ulong Hash, bool IsHash64) key, ResultsGroupKind kind)
        {
            return new ResultsGroup { Hash = key.Hash, IsHash64 = key.IsHash64, Kind = kind };
        }

        private static bool StartsWithAny(string value, List<string> knownStarts)
        {
            return value != null && knownStarts.Exists(c => value.StartsWith(c, StringComparison.Ordinal));
        }

        private void BuildRows()
        {
            Rows.Clear();
            _rowGroups = 0;
            _rowsDirty = false;
            RefreshRows();
        }

        private void RefreshRows()
        {
            if (_rowsDirty)
            {
                BuildRows();
                return;
            }

            for (; _rowGroups < Groups.Count; _rowGroups++)
            {
                var group = Groups[_rowGroups];

                if (group.IsEmpty)
                    continue;

                Rows.Add(new ResultsRow(group, -1));

                if (group.IsExpandable && IsExpanded(group))
                {
                    for (int i = 0; i < group.Children.Count; i++)
                    {
                        Rows.Add(new ResultsRow(group, i));
                    }
                }
            }
        }

        private List<ResultsRow> GetEntries()
        {
            var entries = new List<ResultsRow>(Groups.Count);

            foreach (var group in Groups)
            {
                if (group.IsEmpty)
                    continue;

                entries.Add(new ResultsRow(group, -1));

                if (group.IsExpandable)
                {
                    for (int i = 0; i < group.Children.Count; i++)
                    {
                        entries.Add(new ResultsRow(group, i));
                    }
                }
            }

            return entries;
        }

        private bool EntryMatches(ResultsRow entry, string text, StringComparison comparison)
        {
            var group = entry.Group;

            if (HashText(group).Contains(text, comparison))
                return true;

            if (!entry.IsHeader)
                return ValueContains(group.Children[entry.Child].Value, text, comparison);

            foreach (var item in group.Header)
            {
                if (ValueContains(item.Value, text, comparison))
                    return true;
            }

            if (group.IsExpandable)
                return false;

            foreach (var item in group.Children)
            {
                if (ValueContains(item.Value, text, comparison))
                    return true;
            }

            return false;
        }

        private static bool ValueContains(string value, string text, StringComparison comparison)
        {
            return value != null && value.Contains(text, comparison);
        }

        private int Reveal(ResultsRow entry)
        {
            if (!entry.IsHeader && _expanded.Add(GroupKey(entry.Group)))
                BuildRows();

            return Rows.IndexOf(entry);
        }

        private string StringText(ResultsRow row)
        {
            var group = row.Group;

            if (!row.IsHeader)
                return ChildIndent + group.Children[row.Child].Value;

            if (!group.IsExpandable)
                return group.CollapsedValue;

            if (IsExpanded(group))
                return ExpandedHeaderValue(group);

            return (group.Header.Count > 0 ? group.Header[0] : group.Children[0]).Value;
        }

        private static string ExpandedHeaderValue(ResultsGroup group)
        {
            if (group.Header.Count > 0)
                return group.HeaderValue;

            return group.Kind == ResultsGroupKind.Unmatching ? "(unmatching)" : "(collisions)";
        }

        private string HashDigits(ResultsGroup group)
        {
            if (group.HashDigits == null)
            {
                var numericBase = Numeric.Bases[_options.NumericBase];
                group.HashDigits = group.Hash.ToBaseString(numericBase.Base).PadLeft(group.IsHash64 ? numericBase.L64 : numericBase.L32, '0');
            }

            return group.HashDigits;
        }

        private string HashText(ResultsGroup group)
        {
            group.HashText ??= _options.NumericBase == NumericBase.Hexadecimal ? "0x" + HashDigits(group) : HashDigits(group);
            return group.HashText;
        }

        private string FormatLine(ResultsGroup group, string value, string types)
        {
            _lineBuilder.Clear();

            foreach (var part in _formatParts)
            {
                _lineBuilder.Append(part.Literal);

                switch (part.Placeholder)
                {
                    case ResultsPlaceholder.Hash:
                        _lineBuilder.Append(HashDigits(group));
                        break;
                    case ResultsPlaceholder.Type:
                        _lineBuilder.Append(types);
                        break;
                    case ResultsPlaceholder.String:
                        _lineBuilder.Append(value);
                        break;
                }
            }

            return _lineBuilder.ToString();
        }

        private static List<(string Literal, ResultsPlaceholder? Placeholder)> ParseFormat(string format)
        {
            var parts = new List<(string Literal, ResultsPlaceholder? Placeholder)>();
            var start = 0;

            while (true)
            {
                var next = Enum.GetValues<ResultsPlaceholder>()
                    .Select(c => (Placeholder: (ResultsPlaceholder?)c, Text: c.GetDisplayName(), Index: format.IndexOf(c.GetDisplayName(), start, StringComparison.Ordinal)))
                    .Where(c => c.Index >= 0)
                    .OrderBy(c => c.Index)
                    .FirstOrDefault();

                if (next.Placeholder == null)
                {
                    parts.Add((format[start..], null));
                    return parts;
                }

                parts.Add((format[start..next.Index], next.Placeholder));
                start = next.Index + next.Text.Length;
            }
        }

        private static string MaskText<TEnum>(int mask) where TEnum : struct, Enum
        {
            if (!MaskTexts<TEnum>.Texts.TryGetValue(mask, out var text))
            {
                text = string.Join("|", Enum.GetValues<TEnum>().Where(c => (mask & 1 << Convert.ToInt32(c)) != 0).Select(c => c.GetDisplayName()));
                MaskTexts<TEnum>.Texts.Add(mask, text);
            }

            return text;
        }

        private bool IsExpanded(ResultsGroup group)
        {
            return _expanded.Contains(GroupKey(group));
        }

        private static (ulong Hash, bool IsHash64, bool IsUnmatching) GroupKey(ResultsGroup group)
        {
            return (group.Hash, group.IsHash64, group.Kind == ResultsGroupKind.Unmatching);
        }

        private static class MaskTexts<TEnum> where TEnum : struct, Enum
        {
            public static Dictionary<int, string> Texts { get; } = new Dictionary<int, string>();
        }

        private class HashGroups
        {
            public List<RaiderResult> Items { get; set; }
            public List<string> KnownStarts { get; set; }
            public ResultsGroup Main { get; set; }
            public ResultsGroup Unmatching { get; set; }
        }
    }
}
