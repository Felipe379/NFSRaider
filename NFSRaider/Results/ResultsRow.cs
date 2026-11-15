using System;

namespace NFSRaider.Results
{
    public readonly struct ResultsRow : IEquatable<ResultsRow>
    {
        public ResultsRow(ResultsGroup group, int child)
        {
            Group = group;
            Child = child;
        }

        public ResultsGroup Group { get; }
        public int Child { get; }

        public bool IsHeader => Child < 0;

        public bool Equals(ResultsRow other)
        {
            return ReferenceEquals(Group, other.Group) && Child == other.Child;
        }

        public override bool Equals(object obj)
        {
            return obj is ResultsRow other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Group, Child);
        }
    }
}
