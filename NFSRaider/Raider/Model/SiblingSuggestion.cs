using NFSRaider.Hash;

namespace NFSRaider.Raider.Model
{
    public class SiblingSuggestion
    {
        public uint Hash { get; set; }
        public string Value { get; set; }
        public string Sibling { get; set; }
        public BinRelation Relation { get; set; }
        public bool MatchesKnownStart { get; set; }
    }
}
