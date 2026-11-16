using NFSRaider.Enums;
using System.Collections.Generic;

namespace NFSRaider.Results
{
    public class ResultsListOptions
    {
        public ResultsColumn? SortColumn { get; set; }
        public bool SortDescending { get; set; }
        public bool IgnoreRepeatedStrings { get; set; }
        public bool ShowUniqueCollidingStrings { get; set; }
        public HashType HiddenHashTypes { get; set; }
        public HashSet<HashStatus> HiddenStatuses { get; set; } = new HashSet<HashStatus>();
        public bool GroupByHashes { get; set; }
        public bool SeparateUnmatching { get; set; }
        public bool IgnoreUnmatching { get; set; }
        public bool ReverseHashes { get; set; }
        public NumericBase NumericBase { get; set; }

        public bool SameAs(ResultsListOptions other)
        {
            return SortColumn == other.SortColumn &&
                SortDescending == other.SortDescending &&
                SameAsExceptSort(other);
        }

        public bool SameAsExceptSort(ResultsListOptions other)
        {
            return IgnoreRepeatedStrings == other.IgnoreRepeatedStrings &&
                ShowUniqueCollidingStrings == other.ShowUniqueCollidingStrings &&
                HiddenHashTypes == other.HiddenHashTypes &&
                HiddenStatuses.SetEquals(other.HiddenStatuses) &&
                GroupByHashes == other.GroupByHashes &&
                SeparateUnmatching == other.SeparateUnmatching &&
                IgnoreUnmatching == other.IgnoreUnmatching &&
                ReverseHashes == other.ReverseHashes &&
                NumericBase == other.NumericBase;
        }
    }
}
