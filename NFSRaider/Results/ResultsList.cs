using NFSRaider.Enums;
using NFSRaider.Helpers;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace NFSRaider.Results
{
    public class ResultsList
    {
        private const string CollapsedMarker = "[+]";
        private const string ExpandedMarker = "[-]";
        private const string InfoMarker = "*";
        private const string ChildIndent = "    ";

        private static readonly ConcurrentDictionary<int, string> StatusesTexts = new ConcurrentDictionary<int, string>();
        private static readonly HashType[] HashTypes = Enum.GetValues<HashType>();

        private readonly HashSet<(ulong Hash, bool IsHash64, bool IsUnmatching)> _expanded = new HashSet<(ulong Hash, bool IsHash64, bool IsUnmatching)>();
        private readonly Dictionary<(ulong Hash, bool IsHash64), HashGroups> _hashGroups = new Dictionary<(ulong Hash, bool IsHash64), HashGroups>();
        private readonly Dictionary<(ulong Hash, bool IsHash64), HashStatus> _hashStatuses = new Dictionary<(ulong Hash, bool IsHash64), HashStatus>();
        private readonly int[] _statusCounts = new int[Enum.GetValues<HashStatus>().Length];
        private readonly Dictionary<string, ulong> _keptValues = new Dictionary<string, ulong>();
        private readonly Dictionary<(ulong Hash, HashType HashType), (string First, HashSet<string> Values)> _knownValues = new Dictionary<(ulong Hash, HashType HashType), (string First, HashSet<string> Values)>();
        private ResultsListOptions _options = new ResultsListOptions();
        private bool _rowsDirty;
        private int _rowGroups;
        private int _groupNumber;

        public List<ResultsGroup> Groups { get; private set; } = new List<ResultsGroup>();
        public List<ResultsRow> Rows { get; } = new List<ResultsRow>();
        public int MaxStringLength { get; private set; }
        public int MaxInfoLength { get; private set; }
        public bool HasHash64 { get; private set; }
        public bool IsSortPending { get; private set; }
        public int CollidingStrings { get; private set; }

        public int CountOf(HashStatus status)
        {
            return _statusCounts[(int)status];
        }

        public void Build(IEnumerable<RaiderResult> results, ResultsListOptions options)
        {
            Reset(options);

            foreach (var result in results)
            {
                Add(Copy(result));
            }

            IsSortPending = options.SortColumn != null;
            BuildRows();
        }

        public bool TryAppend(IEnumerable<RaiderResult> results, ResultsListOptions options)
        {
            if (!_options.SameAs(options))
                return false;

            foreach (var result in results)
            {
                Add(Copy(result));
            }

            if (options.SortColumn == null && !_rowsDirty)
                RefreshRows();
            else
                IsSortPending = true;

            return true;
        }

        public bool TryChangeSort(ResultsListOptions options)
        {
            if (!_options.SameAsExceptSort(options) || options.SortColumn == null || (_options.SortColumn != null && _options.SortColumn != options.SortColumn))
                return false;

            _options = options;
            IsSortPending = true;
            return true;
        }

        public void ApplySort()
        {
            BuildRows();
        }

        public void Clear()
        {
            _expanded.Clear();
            Reset(_options);
            BuildRows();

            _expanded.TrimExcess();
            _hashGroups.TrimExcess();
            _hashStatuses.TrimExcess();
            _keptValues.TrimExcess();
            _knownValues.TrimExcess();
            Rows.TrimExcess();
        }

        public string GetRowText(int row)
        {
            var current = Rows[row];
            var group = current.Group;

            if (!current.IsHeader)
                return ChildIndent + (current.Child + 1) + (string.IsNullOrEmpty(group.Children[current.Child].Info) ? string.Empty : InfoMarker);

            var text = group.Number + (group.HasInfo ? InfoMarker : string.Empty);

            if (_options.GroupByHashes && group.IsExpandable)
                text += $" {(IsExpanded(group) ? ExpandedMarker : CollapsedMarker)} ({group.Children.Count})";

            return text;
        }

        public string GetCellText(int row, ResultsColumn column)
        {
            var current = Rows[row];
            var group = current.Group;

            switch (column)
            {
                case ResultsColumn.Hash:
                    return group.HashText ??= HashText(group);
                case ResultsColumn.Type:
                    return current.IsHeader ? group.Types.GetDisplayNames() : group.Children[current.Child].HashType.GetDisplayNames();
                case ResultsColumn.Status:
                    return current.IsHeader ? StatusesText(group.StatusesMask) : group.Children[current.Child].Status.GetDisplayName();
                case ResultsColumn.Info:
                    return (current.IsHeader ? group.First.Info : group.Children[current.Child].Info) ?? string.Empty;
                default:
                    return StringText(current);
            }
        }

        public bool Toggle(int row)
        {
            var current = Rows[row];

            if (!current.IsHeader || !current.Group.IsExpandable)
                return false;

            if (_expanded.Remove(GroupKey(current.Group)))
            {
                CollapseRows(row, current.Group);
            }
            else
            {
                _expanded.Add(GroupKey(current.Group));
                ExpandRows(row, current.Group);
            }

            return true;
        }

        public bool Expand(int row)
        {
            var current = Rows[row];

            if (!current.IsHeader || !current.Group.IsExpandable || !_expanded.Add(GroupKey(current.Group)))
                return false;

            ExpandRows(row, current.Group);
            return true;
        }

        public bool Collapse(int row, out int headerRow)
        {
            var current = Rows[row];
            headerRow = row;

            if (!current.Group.IsExpandable || !_expanded.Remove(GroupKey(current.Group)))
                return false;

            headerRow = CollapseRows(current.IsHeader ? row : row - current.Child - 1, current.Group);
            return true;
        }

        public bool SetExpanded(IEnumerable<int> rows, bool expand, out int headerRow)
        {
            var groups = rows.Select(c => Rows[c].Group).Where(c => c.IsExpandable).Distinct().ToList();
            var changed = false;

            foreach (var group in groups)
                changed |= expand ? _expanded.Add(GroupKey(group)) : _expanded.Remove(GroupKey(group));

            headerRow = -1;

            if (!changed)
                return false;

            BuildRows();
            headerRow = Rows.FindIndex(c => c.IsHeader && c.Group == groups[0]);
            return true;
        }

        public bool SetAllExpanded(bool expand)
        {
            var changed = false;

            if (expand)
            {
                foreach (var group in Groups.Where(c => c.IsExpandable && !IsHidden(c)))
                    changed |= _expanded.Add(GroupKey(group));
            }
            else
            {
                changed = _expanded.Count > 0;
                _expanded.Clear();
            }

            if (changed)
                BuildRows();

            return changed;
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

        public List<string> GetLines(IReadOnlyList<ResultsColumn> columns)
        {
            return EnumerateLines(Enumerable.Range(0, Rows.Count), columns).ToList();
        }

        public List<string> GetLines(IEnumerable<int> rows, IReadOnlyList<ResultsColumn> columns)
        {
            return EnumerateLines(rows, columns).ToList();
        }

        public IEnumerable<string> EnumerateLines(IEnumerable<int> rows, IReadOnlyList<ResultsColumn> columns)
        {
            var withHash = columns.Contains(ResultsColumn.Hash);

            var sortedRows = rows.OrderBy(c => c).ToList();
            var selected = new HashSet<int>(sortedRows);

            foreach (var row in sortedRows)
            {
                var current = Rows[row];
                var hashText = withHash ? HashText(current.Group) : null;
                var items = RowItems(current);

                if (current.IsHeader && current.Group.IsExpandable && IsExpanded(current.Group) && current.Group.Header == null && !selected.Contains(row + 1))
                    items = new[] { current.Group.Children[0] };

                foreach (var item in items)
                    yield return ResultsFile.Line(item, columns, hashText);
            }
        }

        public List<string> GetHashes(IEnumerable<int> rows)
        {
            return rows.OrderBy(c => c).Select(c => HashText(Rows[c].Group)).ToList();
        }

        public bool HasGroupHeader(IEnumerable<int> rows)
        {
            return rows.Any(c => Rows[c].IsHeader && Rows[c].Group.IsExpandable);
        }

        public List<string> GetTypes(IEnumerable<int> rows)
        {
            return rows.OrderBy(c => c).Select(c => GetCellText(c, ResultsColumn.Type)).ToList();
        }

        public List<string> GetStatuses(IEnumerable<int> rows)
        {
            return rows.OrderBy(c => c).Select(c => GetCellText(c, ResultsColumn.Status)).ToList();
        }

        public List<string> GetInfos(IEnumerable<int> rows)
        {
            return rows.OrderBy(c => c).Select(c => GetCellText(c, ResultsColumn.Info)).ToList();
        }

        public List<string> GetStrings(IEnumerable<int> rows)
        {
            return rows.OrderBy(c => c).SelectMany(c => RowItems(Rows[c]).Select(d => d.Value).Distinct()).ToList();
        }

        public List<string> GetHeaderStrings(IEnumerable<int> rows)
        {
            return rows.OrderBy(c => c).Select(c => Rows[c].IsHeader ? Rows[c].Group.First.Value : Rows[c].Group.Children[Rows[c].Child].Value).ToList();
        }

        public List<string> GetGroupStrings(IEnumerable<int> rows)
        {
            return GroupRows(rows).SelectMany(c => c.IsHeader ? GroupValues(c.Group) : new[] { c.Group.Children[c.Child].Value }).ToList();
        }

        public List<string> GetJoinedGroupStrings(IEnumerable<int> rows)
        {
            return GroupRows(rows).Select(c => c.IsHeader ? c.Group.JoinedValue : c.Group.Children[c.Child].Value).ToList();
        }

        private IEnumerable<ResultsRow> GroupRows(IEnumerable<int> rows)
        {
            var sortedRows = rows.OrderBy(c => c).Select(c => Rows[c]).ToList();
            var headers = new HashSet<ResultsGroup>(sortedRows.Where(c => c.IsHeader).Select(c => c.Group));

            return sortedRows.Where(c => c.IsHeader || !headers.Contains(c.Group));
        }

        private static IEnumerable<string> GroupValues(ResultsGroup group)
        {
            return group.Items.Select(c => c.Value).Distinct();
        }

        private IEnumerable<RaiderResult> RowItems(ResultsRow row)
        {
            var group = row.Group;

            if (!row.IsHeader)
                return new[] { group.Children[row.Child] };

            if (!group.IsExpandable || !IsExpanded(group))
                return group.Items;

            return group.Header == null ? Array.Empty<RaiderResult>() : new[] { group.Header.Value };
        }

        private void Reset(ResultsListOptions options)
        {
            _options = options;
            _hashGroups.Clear();
            _hashStatuses.Clear();
            Array.Clear(_statusCounts);
            _keptValues.Clear();
            _knownValues.Clear();
            CollidingStrings = 0;
            IsSortPending = false;
            Groups = new List<ResultsGroup>();
            MaxStringLength = 0;
            MaxInfoLength = 0;
            HasHash64 = false;
        }

        private RaiderResult Copy(RaiderResult result)
        {
            return new RaiderResult
            {
                Hash = _options.ReverseHashes ? Hashes.Reverse(result.Hash, result.IsHash64) : result.Hash,
                Value = result.Value,
                Status = result.Status,
                KnownStart = result.KnownStart,
                Info = result.Info,
                HashType = result.HashType,
            };
        }

        private void Add(RaiderResult item)
        {
            if (!IsShown(item) && !FeedsKnownStarts(item))
                return;

            if (_options.IgnoreRepeatedStrings && item.Status == HashStatus.Known && !_keptValues.TryAdd(item.Value, item.Hash))
                return;

            if (_options.ShowUniqueCollidingStrings && item.Status == HashStatus.Known && IsKnownValue(item))
                return;

            if (!_options.GroupByHashes)
            {
                var group = NewGroup((item.Hash, item.IsHash64), ResultsGroupKind.Normal);
                group.AddChild(item);
                InsertGroup(group, null);
                Touched(group);
                CountKnown(item);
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

        private bool IsShown(RaiderResult item)
        {
            return (_options.HiddenHashTypes & item.HashType) == 0 && !_options.HiddenStatuses.Contains(item.Status);
        }

        private bool FeedsKnownStarts(RaiderResult item)
        {
            return _options.GroupByHashes && SplitsUnmatching() && item.Status == HashStatus.Unresolved && !string.IsNullOrEmpty(item.KnownStart);
        }

        private void AddToHash((ulong Hash, bool IsHash64) key, HashGroups hashGroups, RaiderResult item)
        {
            if (!IsShown(item))
                return;

            if (item.Status == HashStatus.Unresolved)
            {
                hashGroups.Main ??= InsertMain(key, hashGroups, ResultsGroupKind.Unresolved);

                if (hashGroups.Main.Header == null)
                {
                    hashGroups.Main.Kind = ResultsGroupKind.Unresolved;
                    hashGroups.Main.SetHeader(item);
                }
                else
                {
                    hashGroups.Main.AddChild(item);
                }

                Touched(hashGroups.Main);
            }
            else if (!SplitsUnmatching() || hashGroups.KnownStarts == null || StartsWithAny(item.Value, hashGroups.KnownStarts))
            {
                hashGroups.Main ??= InsertMain(key, hashGroups, ResultsGroupKind.Normal);
                hashGroups.Main.AddChild(item);
                Touched(hashGroups.Main);
                CountKnown(item);
            }
            else if (!_options.IgnoreUnmatching)
            {
                hashGroups.Unmatching ??= InsertGroup(NewGroup(key, ResultsGroupKind.Unmatching), hashGroups.Main);
                hashGroups.Unmatching.AddChild(item);
                Touched(hashGroups.Unmatching);
                CountKnown(item);
            }
        }

        private void Regroup((ulong Hash, bool IsHash64) key, HashGroups hashGroups)
        {
            var oldGroups = new[] { hashGroups.Main, hashGroups.Unmatching }.Where(c => c != null).ToList();
            var position = oldGroups.Count > 0 ? Groups.IndexOf(oldGroups[0]) : -1;

            foreach (var oldGroup in oldGroups)
            {
                Groups.Remove(oldGroup);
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
                _rowsDirty = true;
            }

            if (_hashStatuses.Remove(key, out var status))
                _statusCounts[(int)status]--;

            foreach (var hashType in HashTypes)
            {
                if ((hashType == HashType.Vlt64) == key.IsHash64 && _knownValues.Remove((key.Hash, hashType), out var known) && known.Values != null)
                    CollidingStrings -= known.Values.Count;
            }

            foreach (var item in items)
            {
                hashGroups.Items.Add(item);
                AddToHash(key, hashGroups, item);
            }

            if (hashGroups.Main?.IsEmpty == true)
            {
                Groups.Remove(hashGroups.Main);
                hashGroups.Main = null;
            }
        }

        private ResultsGroup InsertMain((ulong Hash, bool IsHash64) key, HashGroups hashGroups, ResultsGroupKind kind)
        {
            var group = NewGroup(key, kind);

            if (hashGroups.Unmatching == null)
                return InsertGroup(group, null);

            Groups.Insert(Groups.IndexOf(hashGroups.Unmatching), group);
            _rowsDirty = true;
            return group;
        }

        private ResultsGroup InsertGroup(ResultsGroup group, ResultsGroup sibling)
        {
            if (sibling != null)
            {
                Groups.Insert(Groups.IndexOf(sibling) + 1, group);
                _rowsDirty = true;
            }
            else
            {
                Groups.Add(group);
            }

            return group;
        }

        private void SortGroups()
        {
            switch (_options.SortColumn)
            {
                case ResultsColumn.Hash:
                    SortGroups(c => c.Hash, Comparer<ulong>.Default);
                    break;
                case ResultsColumn.Type:
                    SortGroups(c => c.HashType, Comparer<HashType>.Default);
                    break;
                case ResultsColumn.Status:
                    SortGroups(c => c.Status, Comparer<HashStatus>.Default);
                    break;
                case ResultsColumn.Info:
                    SortGroups(c => c.Info, StringComparer.Ordinal);
                    break;
                case ResultsColumn.String:
                    SortGroups(c => c.Value, StringComparer.Ordinal);
                    break;
                default:
                    break;
            }

            IsSortPending = false;
        }

        private void SortGroups<TKey>(Func<RaiderResult, TKey> key, IComparer<TKey> comparer)
        {
            var itemComparer = _options.SortDescending ? Comparer<TKey>.Create((x, y) => comparer.Compare(y, x)) : comparer;
            var firstKeys = new Dictionary<ResultsGroup, TKey>(Groups.Count);

            foreach (var group in Groups)
            {
                if (_options.SortColumn != ResultsColumn.Hash)
                    group.SortChildren(key, itemComparer);

                var first = group.Header == null || (group.Children.Count > 0 && itemComparer.Compare(key(group.Children[0]), key(group.Header.Value)) < 0)
                    ? group.Children[0]
                    : group.Header.Value;

                firstKeys.Add(group, key(first));
            }

            if (!_options.GroupByHashes)
            {
                Groups = Groups.OrderBy(c => firstKeys[c], itemComparer).ToList();
                return;
            }

            var hashKeys = new Dictionary<(ulong Hash, bool IsHash64), (TKey Key, int Order)>();

            foreach (var group in Groups)
            {
                if (!hashKeys.TryGetValue((group.Hash, group.IsHash64), out var current))
                    hashKeys.Add((group.Hash, group.IsHash64), (firstKeys[group], hashKeys.Count));
                else if (itemComparer.Compare(firstKeys[group], current.Key) < 0)
                    hashKeys[(group.Hash, group.IsHash64)] = (firstKeys[group], current.Order);
            }

            Groups = Groups.OrderBy(c => hashKeys[(c.Hash, c.IsHash64)].Key, itemComparer)
                .ThenBy(c => hashKeys[(c.Hash, c.IsHash64)].Order)
                .ThenBy(c => c.Kind == ResultsGroupKind.Unmatching)
                .ToList();
        }

        private void Touched(ResultsGroup group)
        {
            MaxStringLength = Math.Max(MaxStringLength, ChildIndent.Length + group.MaxValueLength + 12);
            MaxInfoLength = Math.Max(MaxInfoLength, group.MaxInfoLength);
            HasHash64 |= group.IsHash64;
            SetHashStatus((group.Hash, group.IsHash64), group.Status);

            if (!_rowsDirty && IsExpanded(group))
                _rowsDirty = true;
        }

        private void SetHashStatus((ulong Hash, bool IsHash64) key, HashStatus status)
        {
            var exists = _hashStatuses.TryGetValue(key, out var current);

            if (exists && status <= current)
                return;

            if (exists)
                _statusCounts[(int)current]--;

            _hashStatuses[key] = status;
            _statusCounts[(int)status]++;
        }

        private void CountKnown(RaiderResult item)
        {
            if (item.Status != HashStatus.Known)
                return;

            var key = (item.Hash, item.HashType);

            if (!_knownValues.TryGetValue(key, out var known))
            {
                _knownValues.Add(key, (item.Value, null));
            }
            else if (known.Values == null)
            {
                if (known.First == item.Value)
                    return;

                _knownValues[key] = (known.First, new HashSet<string> { known.First, item.Value });
                CollidingStrings += 2;

                if (_options.ShowUniqueCollidingStrings)
                    _rowsDirty = true;
            }
            else if (known.Values.Add(item.Value))
            {
                CollidingStrings++;
            }
        }

        private bool IsKnownValue(RaiderResult item)
        {
            return _knownValues.TryGetValue((item.Hash, item.HashType), out var known) && (known.Values?.Contains(item.Value) ?? known.First == item.Value);
        }

        private bool IsHidden(ResultsGroup group)
        {
            return group.IsEmpty || (_options.ShowUniqueCollidingStrings && !Collides(group));
        }

        private bool Collides(ResultsGroup group)
        {
            foreach (var hashType in HashTypes)
            {
                if ((group.Types & hashType) != 0 && _knownValues.TryGetValue((group.Hash, hashType), out var known) && known.Values != null)
                    return true;
            }

            return false;
        }

        private static ResultsGroup NewGroup((ulong Hash, bool IsHash64) key, ResultsGroupKind kind)
        {
            return new ResultsGroup { Hash = key.Hash, IsHash64 = key.IsHash64, Kind = kind };
        }

        private static bool StartsWithAny(string value, List<string> knownStarts)
        {
            return value != null && knownStarts.Exists(c => value.StartsWith(c, StringComparison.Ordinal));
        }

        private void ExpandRows(int headerRow, ResultsGroup group)
        {
            if (_rowsDirty || IsSortPending)
                BuildRows();
            else
                Rows.InsertRange(headerRow + 1, Enumerable.Range(0, group.Children.Count).Select(c => new ResultsRow(group, c)));
        }

        private int CollapseRows(int headerRow, ResultsGroup group)
        {
            if (!_rowsDirty && !IsSortPending)
            {
                Rows.RemoveRange(headerRow + 1, group.Children.Count);
                return headerRow;
            }

            BuildRows();
            return Rows.IndexOf(new ResultsRow(group, -1));
        }

        private void BuildRows()
        {
            if (IsSortPending)
                SortGroups();

            Rows.Clear();
            _rowGroups = 0;
            _groupNumber = 0;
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

                if (IsHidden(group))
                    continue;

                group.Number = ++_groupNumber;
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
                if (IsHidden(group))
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
                return ItemMatches(group.Children[entry.Child], text, comparison);

            if (group.IsExpandable)
                return group.Header != null && ItemMatches(group.Header.Value, text, comparison);

            return ItemMatches(group.First, text, comparison);
        }

        private static bool ItemMatches(RaiderResult item, string text, StringComparison comparison)
        {
            return item.Value?.Contains(text, comparison) == true || item.Info?.Contains(text, comparison) == true;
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

            return row.IsHeader ? group.First.Value : ChildIndent + group.Children[row.Child].Value;
        }

        private string HashText(ResultsGroup group)
        {
            if (group.HashText != null)
                return group.HashText;

            return ResultsFile.HashText(group.Hash, group.IsHash64, _options.NumericBase);
        }

        private static string StatusesText(int mask)
        {
            return StatusesTexts.GetOrAdd(mask, c => string.Join("|", Enum.GetValues<HashStatus>().Where(d => (c & 1 << (int)d) != 0).Select(d => d.GetDisplayName())));
        }

        private bool IsExpanded(ResultsGroup group)
        {
            return _expanded.Count > 0 && _expanded.Contains(GroupKey(group));
        }

        private static (ulong Hash, bool IsHash64, bool IsUnmatching) GroupKey(ResultsGroup group)
        {
            return (group.Hash, group.IsHash64, group.Kind == ResultsGroupKind.Unmatching);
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
