using NFSRaider.Enums;
using NFSRaider.Raider.Model;
using System.Collections.Generic;

namespace NFSRaider.Cli
{
    public class CliOptions
    {
        public CliCommand Command { get; set; }
        public HashType HashTypes { get; set; }
        public Game? GameFilter { get; set; }
        public string Output { get; set; }
        public int Threads { get; set; }
        public bool MainKeys { get; set; }
        public bool UserKeys { get; set; }
        public CaseOptions Case { get; set; }
        public Endianness Endianness { get; set; }
        public string Hashes { get; set; }
        public bool Bruteforce { get; set; }
        public string Prefixes { get; set; }
        public string Suffixes { get; set; }
        public string Variations { get; set; }
        public string WordsBetween { get; set; }
        public bool MixSeparators { get; set; }
        public int Min { get; set; }
        public int Max { get; set; }
        public bool Repetition { get; set; }
        public bool Simd { get; set; }
        public string Strings { get; set; }
        public string File { get; set; }
        public string Start { get; set; }
        public string End { get; set; }
        public List<FileLayoutField> Layout { get; set; }
        public int MaxPosition { get; set; }
        public string Tails { get; set; }
        public int MinGroup { get; set; }
        public bool Pairs { get; set; }
    }
}
