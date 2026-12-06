using NFSRaider.Enums;

namespace NFSRaider.Hash
{
    public class BinRelation
    {
        public BinRelationKind Kind { get; set; }
        public int Position { get; set; }
        public int Delta { get; set; }
        public int SecondDelta { get; set; }
        public string Tail { get; set; }
        public bool Remove { get; set; }
    }
}
