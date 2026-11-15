using NFSRaider.Enums;

namespace NFSRaider.Results
{
    public class ResultsListOptions
    {
        public ResultsColumn? SortColumn { get; set; }
        public bool SortDescending { get; set; }
        public bool IgnoreRepeatedStrings { get; set; }
        public bool GroupByHashes { get; set; }
        public bool SeparateUnmatching { get; set; }
        public bool IgnoreUnmatching { get; set; }
        public bool ReverseHashes { get; set; }
        public string Format { get; set; } = "0x(HASH) - (STRING)";
        public NumericBase NumericBase { get; set; }

        public bool SameAs(ResultsListOptions other)
        {
            return SortColumn == other.SortColumn &&
                SortDescending == other.SortDescending &&
                IgnoreRepeatedStrings == other.IgnoreRepeatedStrings &&
                GroupByHashes == other.GroupByHashes &&
                SeparateUnmatching == other.SeparateUnmatching &&
                IgnoreUnmatching == other.IgnoreUnmatching &&
                ReverseHashes == other.ReverseHashes &&
                Format == other.Format &&
                NumericBase == other.NumericBase;
        }
    }
}
