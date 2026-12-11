using NFSRaider.Enums;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NFSRaider.Raider.Model
{
    public class RaiderConfiguration
    {
        public static JsonSerializerOptions JsonOptions { get; } = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter(allowIntegerValues: false) },
        };

        public string Prefixes { get; set; }
        public string Suffixes { get; set; }
        public string WordsBetweenVariations { get; set; }
        public bool? MixSeparators { get; set; }
        public string Variations { get; set; }
        public string LoadedFromText { get; set; }
        public decimal? MinVariations { get; set; }
        public decimal? MaxVariations { get; set; }
        public decimal? ProcessorsCount { get; set; }
        public bool? WithRepetition { get; set; }
        public NumericBase? NumericBase { get; set; }
        public HashType? HashType { get; set; }
        public Endianness? Endianness { get; set; }
        public bool? TryToBruteforce { get; set; }
        public bool? UseSimd { get; set; }
        public bool? UseMainKeys { get; set; }
        public bool? UseUserKeys { get; set; }
        public bool? UseMergedKeys { get; set; }
        public bool? KeepKeyFilesLoaded { get; set; }
        public CaseOptions? ForceHashListCase { get; set; }
        public int? LoadOptionsTab { get; set; }
        public RaiderMode? RaiderMode { get; set; }
        public string FilePath { get; set; }
        public string FileStartOffset { get; set; }
        public string FileEndOffset { get; set; }
        public List<FileLayoutField> FileLayout { get; set; }
        public bool? FileRemoveDuplicates { get; set; }
    }
}
