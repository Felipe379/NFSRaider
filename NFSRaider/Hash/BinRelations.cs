using NFSRaider.Enums;
using System;
using System.Collections.Generic;

namespace NFSRaider.Hash
{
    public static class BinRelations
    {
        public static IReadOnlyList<BinRelation> Decode(uint difference, int maxPosition, int maxDelta)
        {
            var relations = new List<BinRelation>();

            for (int position = maxPosition; position >= 0; position--)
            {
                var delta = unchecked((int)(difference * Bin.InversePower(position)));

                if (delta != 0 && Math.Abs(delta) <= maxDelta)
                    relations.Add(new BinRelation { Kind = BinRelationKind.Character, Position = position, Delta = delta });
            }

            return relations;
        }

        public static bool TryApply(string known, BinRelation relation, out string sibling)
        {
            sibling = relation.Kind switch
            {
                BinRelationKind.Character => ChangeDigits(known, relation.Position, 0, relation.Delta),
                BinRelationKind.DigitPair => ChangeDigits(known, relation.Position, relation.Delta, relation.SecondDelta),
                _ when relation.Remove => known.Length > relation.Tail.Length && known.EndsWith(relation.Tail, StringComparison.Ordinal) ? known[..^relation.Tail.Length] : null,
                _ => known + relation.Tail
            };

            return sibling != null;
        }

        public static bool IsDigit(char value)
        {
            return value >= '0' && value <= '9';
        }

        private static string ChangeDigits(string known, int position, int tensDelta, int onesDelta)
        {
            var characters = known.ToCharArray();
            var ones = known.Length - 1 - position;

            if (!TryChange(characters, ones, onesDelta) || tensDelta != 0 && !TryChange(characters, ones - 1, tensDelta))
                return null;

            return new string(characters);
        }

        private static bool TryChange(char[] value, int index, int delta)
        {
            if (delta == 0 || index < 0 || index >= value.Length || !IsDigit(value[index]) || !IsDigit((char)(value[index] + delta)))
                return false;

            value[index] = (char)(value[index] + delta);
            return true;
        }
    }
}
