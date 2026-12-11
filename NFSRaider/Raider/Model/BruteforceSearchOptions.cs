using NFSRaider.Raider.Search;

namespace NFSRaider.Raider.Model
{
    public class BruteforceSearchOptions
    {
        public string[] Words { get; set; }
        public string[] Prefixes { get; set; }
        public string[] Suffixes { get; set; }
        public bool WithRepetition { get; set; }
        public int MinCount { get; set; }
        public int MaxCount { get; set; }
        public int SeparatorsCount { get; set; }
        public bool MixSeparators { get; set; }
        public bool UseSimd { get; set; }
        public int InversionBudget { get; set; } = BruteforceSearch.DefaultInversionBudget;
        public int? InversionTailDepth { get; set; }
    }
}
