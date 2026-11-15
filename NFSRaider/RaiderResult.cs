using NFSRaider.Enums;

namespace NFSRaider
{
    public struct RaiderResult
    {
        public ulong Hash { get; set; }
        public string Value { get; set; }
        public HashStatus Status { get; set; }
        public string KnownStart { get; set; }
        public string Info { get; set; }
        public HashType HashType { get; set; }

        public bool IsHash64 => HashType == HashType.Vlt64;
    }
}
