using System.Collections.Generic;

namespace NFSRaider.Raider.Model
{
    public class SiblingSearchResult
    {
        public List<SiblingGroup> Groups { get; set; } = new List<SiblingGroup>();
        public List<SiblingPair> Pairs { get; set; } = new List<SiblingPair>();
        public List<SiblingSuggestion> Suggestions { get; set; } = new List<SiblingSuggestion>();
    }
}
