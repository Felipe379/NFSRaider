using NFSRaider.Enums;

namespace NFSRaider.Raider.Model
{
    public class UnhashOptions
    {
        public GenerateOption GenerateOption { get; set; }
        public Endianness Endianness { get; set; }
        public string Hashes { get; set; }
        public int NumericBase { get; set; }
        public bool CheckMainKeys { get; set; }
        public bool CheckUserKeys { get; set; }
        public bool CheckMergedKeys { get; set; }
        public bool TryBruteForce { get; set; }
        public string Prefixes { get; set; }
        public string Suffixes { get; set; }
        public string Variations { get; set; }
        public string WordsBetweenVariations { get; set; }
        public bool MixSeparators { get; set; }
        public int MinVariations { get; set; }
        public int MaxVariations { get; set; }
        public int ProcessorCount { get; set; }
        public bool UseSimd { get; set; }
        public Game? GameFilter { get; set; }
    }
}
