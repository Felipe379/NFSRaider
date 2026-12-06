using NFSRaider.Raider.Search;
using System;
using System.Collections.Generic;

namespace NFSRaider.Raider.Model
{
    public class SiblingSearchOptions
    {
        public int MaxPosition { get; set; } = SiblingSearch.DefaultMaxPosition;
        public string[] Tails { get; set; } = Array.Empty<string>();
        public int MinGroup { get; set; } = SiblingSearch.DefaultMinGroup;
        public bool IncludePairs { get; set; } = true;
        public int Threads { get; set; } = 1;
        public IReadOnlyDictionary<uint, string> KnownStarts { get; set; } = new Dictionary<uint, string>();
    }
}
