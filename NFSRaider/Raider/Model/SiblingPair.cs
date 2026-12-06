using NFSRaider.Hash;
using System.Collections.Generic;

namespace NFSRaider.Raider.Model
{
    public class SiblingPair
    {
        public uint First { get; set; }
        public uint Second { get; set; }
        public IReadOnlyList<BinRelation> Readings { get; set; }
    }
}
