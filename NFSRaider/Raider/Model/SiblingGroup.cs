using System.Collections.Generic;

namespace NFSRaider.Raider.Model
{
    public class SiblingGroup
    {
        public int Position { get; set; }
        public List<(uint Hash, int Offset)> Members { get; set; }
        public IReadOnlyList<int> MissingOffsets { get; set; }
    }
}
