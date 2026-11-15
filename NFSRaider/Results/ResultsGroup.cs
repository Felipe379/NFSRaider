using NFSRaider.Enums;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NFSRaider.Results
{
    public class ResultsGroup
    {
        private List<RaiderResult> _header;

        public ulong Hash { get; set; }
        public bool IsHash64 { get; set; }
        public ResultsGroupKind Kind { get; set; }
        public IReadOnlyList<RaiderResult> Header => (IReadOnlyList<RaiderResult>)_header ?? Array.Empty<RaiderResult>();
        public List<RaiderResult> Children { get; } = new List<RaiderResult>();
        public HashStatus Status { get; private set; }
        public int TypesMask { get; private set; }
        public int StatusesMask { get; private set; }
        public int MaxValueLength { get; private set; }
        public string HashDigits { get; set; }
        public string HashText { get; set; }

        public bool IsEmpty => Header.Count == 0 && Children.Count == 0;

        public bool IsExpandable => Children.Count > 1 || (Children.Count == 1 && Header.Count > 0);

        public string CollapsedValue
        {
            get
            {
                if (Header.Count == 0 && Children.Count == 1)
                    return Children[0].Value;

                return string.Join(" / ", Header.Concat(Children).Select(c => c.Value).Distinct());
            }
        }

        public string HeaderValue => string.Join(" / ", Header.Select(c => c.Value).Distinct());

        public void AddHeader(RaiderResult result)
        {
            _header ??= new List<RaiderResult>();
            _header.Add(result);
            Added(result);
        }

        public void AddChild(RaiderResult result)
        {
            Children.Add(result);
            Added(result);
        }

        private void Added(RaiderResult result)
        {
            if (result.Status > Status)
                Status = result.Status;

            TypesMask |= 1 << (int)result.HashType;
            StatusesMask |= 1 << (int)result.Status;
            MaxValueLength = Math.Max(MaxValueLength, result.Value?.Length ?? 0);
        }
    }
}
