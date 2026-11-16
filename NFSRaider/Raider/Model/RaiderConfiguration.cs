namespace NFSRaider.Raider.Model
{
    public class RaiderConfiguration
    {
        public string Prefixes { get; set; }
        public string Suffixes { get; set; }
        public string WordsBetweenVariations { get; set; }
        public string Variations { get; set; }
        public string LoadedFromText { get; set; }
        public decimal? MinVariations { get; set; }
        public decimal? MaxVariations { get; set; }
        public decimal? ProcessorsCount { get; set; }
        public bool? WithRepetition { get; set; }
        public int? NumericBase { get; set; }
        public int? HashType { get; set; }
        public int? Endianness { get; set; }
        public bool? TryToBruteforce { get; set; }
        public bool? UseSimd { get; set; }
        public bool? UseMainKeys { get; set; }
        public bool? UseUserKeys { get; set; }
        public bool? UseMergedKeys { get; set; }
        public bool? KeepKeyFilesLoaded { get; set; }
        public int? ForceHashListCase { get; set; }
        public int? LoadOptionsTab { get; set; }
        public int? RaiderMode { get; set; }
        public string FilePath { get; set; }
        public string FileStartOffset { get; set; }
        public string FileEndOffset { get; set; }
        public string FileReadHashes { get; set; }
        public string FileSkipHashes { get; set; }
    }
}
