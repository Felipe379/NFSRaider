using NFSRaider.Enums;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NFSRaider.Results
{
    public class ResultsGroup
    {
        public ulong Hash { get; set; }
        public bool IsHash64 { get; set; }
        public ResultsGroupKind Kind { get; set; }
        public RaiderResult? Header { get; private set; }
        public List<RaiderResult> Children { get; } = new List<RaiderResult>(1);
        public HashStatus Status { get; private set; }
        public HashType Types { get; private set; }
        public int StatusesMask { get; private set; }
        public int MaxValueLength { get; private set; }
        public int MaxInfoLength { get; private set; }
        public bool HasInfo { get; private set; }
        public string HashText { get; set; }
        public int Number { get; set; }

        public bool IsEmpty => Header == null && Children.Count == 0;

        public bool IsExpandable => Children.Count > 1 || (Children.Count == 1 && Header != null);

        public RaiderResult First => Header ?? Children[0];

        public IEnumerable<RaiderResult> Items => Header == null ? Children : Children.Prepend(Header.Value);

        public string JoinedValue => string.Join(" / ", Items.Select(c => c.Value).Distinct());

        public void SetHeader(RaiderResult result)
        {
            Header = result;
            Added(result);
        }

        public void AddChild(RaiderResult result)
        {
            Children.Add(result);
            Added(result);
        }

        public void SortChildren<TKey>(Func<RaiderResult, TKey> key, IComparer<TKey> comparer)
        {
            if (Children.Count < 2)
                return;

            var children = Children.OrderBy(key, comparer).ToList();
            Children.Clear();
            Children.AddRange(children);
        }

        private void Added(RaiderResult result)
        {
            if (result.Status > Status)
                Status = result.Status;

            Types |= result.HashType;
            StatusesMask |= 1 << (int)result.Status;
            MaxValueLength = Math.Max(MaxValueLength, result.Value?.Length ?? 0);
            MaxInfoLength = Math.Max(MaxInfoLength, result.Info?.Length ?? 0);
            HasInfo |= !string.IsNullOrEmpty(result.Info);
        }
    }
}
