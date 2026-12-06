using NFSRaider.Enums;
using NFSRaider.Hash;
using NFSRaider.Helpers;
using NFSRaider.Raider.Model;
using NFSRaider.Results;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace NFSRaider.Cli
{
    public class HashDiffWriter
    {
        private const string Separator = ResultsFile.Separator;

        private readonly TextWriter _writer;

        public HashDiffWriter(TextWriter writer)
        {
            _writer = writer;
        }

        public void Write(SiblingSearchResult result, IReadOnlyDictionary<uint, string> infos)
        {
            for (int i = 0; i < result.Groups.Count; i++)
            {
                var group = result.Groups[i];
                var missing = group.MissingOffsets.Count == 0 ? string.Empty : $"{Separator}missing offsets {string.Join(", ", group.MissingOffsets)}";

                _writer.WriteLine($"[Group {i + 1}] {BinRelationKind.Character.GetDisplayName()}{Separator}position {group.Position}{Separator}{group.Members.Count} hashes{missing}");

                foreach (var (hash, offset) in group.Members)
                    _writer.WriteLine($"{HashText(hash)}{Separator}+{offset}{Info(infos, hash)}");
            }

            foreach (var pair in result.Pairs)
                _writer.WriteLine($"[Pair] {HashText(pair.First)}{Separator}{HashText(pair.Second)}{Separator}{string.Join(" | ", pair.Readings.Select(c => RelationText(c, false)))}");

            foreach (var suggestion in result.Suggestions)
            {
                var knownStart = suggestion.MatchesKnownStart ? $"{Separator}matches known start" : string.Empty;
                _writer.WriteLine($"[Suggestion] {HashText(suggestion.Hash)}{Separator}{suggestion.Value}{Separator}sibling {suggestion.Sibling}{Separator}{RelationText(suggestion.Relation, true)}{knownStart}{Info(infos, suggestion.Hash)}");
            }

            _writer.Flush();
        }

        private static string RelationText(BinRelation relation, bool withKind)
        {
            return relation.Kind switch
            {
                BinRelationKind.Character => $"{(withKind ? relation.Kind.GetDisplayName() + " " : string.Empty)}position {relation.Position} {Signed(relation.Delta)}",
                BinRelationKind.DigitPair => $"{relation.Kind.GetDisplayName()} position {relation.Position} {Signed(relation.Delta)} {Signed(relation.SecondDelta)}",
                _ => $"{relation.Kind.GetDisplayName()} {(relation.Remove ? "-" : "+")}{relation.Tail}"
            };
        }

        private static string Signed(int value)
        {
            return value > 0 ? $"+{value}" : value.ToString();
        }

        private static string Info(IReadOnlyDictionary<uint, string> infos, uint hash)
        {
            return infos.TryGetValue(hash, out var info) && !string.IsNullOrEmpty(info) ? $"{Separator}info {info}" : string.Empty;
        }

        private static string HashText(uint hash)
        {
            return ResultsFile.HashText(hash, false, NumericBase.Hexadecimal);
        }
    }
}
