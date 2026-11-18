using NFSRaider.Enums;
using NFSRaider.Hash;
using NFSRaider.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NFSRaider.Results
{
    public static class ResultsFile
    {
        public const string Separator = " :: ";
        private const string HeaderMark = ":";
        private const string CommentMark = "#";

        private static readonly Dictionary<string, ResultsColumn> ColumnsByName = Enum.GetValues<ResultsColumn>().ToDictionary(c => c.GetDisplayName(), StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<string, HashType> HashTypesByName = Enum.GetValues<HashType>().ToDictionary(c => c.GetDisplayName(), StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<string, HashStatus> StatusesByValue = Enum.GetValues<HashStatus>().Where(c => c.GetEnumMemberValue() != null).ToDictionary(c => c.GetEnumMemberValue());
        private static readonly NumericBase[] NumericBases = Enum.GetValues<NumericBase>();

        public static string Header(IEnumerable<ResultsColumn> columns)
        {
            return HeaderMark + string.Join(Separator, columns.Select(c => c.GetDisplayName())) + HeaderMark;
        }

        public static string HashText(ulong hash, bool isHash64, NumericBase numericBase)
        {
            var numericBaseValues = Numeric.Bases[numericBase];
            return numericBase.GetEnumMemberValue() + hash.ToBaseString(numericBaseValues.Base).PadLeft(isHash64 ? numericBaseValues.L64 : numericBaseValues.L32, '0');
        }

        public static string Line(RaiderResult result, IReadOnlyList<ResultsColumn> columns, string hashText)
        {
            return string.Join(Separator, columns.Select(c => c switch
            {
                ResultsColumn.Hash => hashText,
                ResultsColumn.Type => result.HashType.GetDisplayNames(),
                ResultsColumn.Status => result.Status.GetDisplayName(),
                ResultsColumn.Info => result.Info,
                _ => result.Value,
            }));
        }

        public static List<RaiderResult> Read(IEnumerable<string> lines, NumericBase defaultBase, bool reverseHashes, ResultsFileSummary summary)
        {
            var results = new List<RaiderResult>();
            var hashFactories = new Dictionary<HashType, HashFactory>();
            List<ResultsColumn> columns = null;

            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith(CommentMark, StringComparison.Ordinal))
                    continue;

                if (TryParseHeader(line, out var header))
                {
                    columns = header;
                    continue;
                }

                summary.Lines++;

                var skip = ReadLine(line, columns, defaultBase, reverseHashes, hashFactories, results, summary);

                if (skip != null)
                    summary.Skipped[skip.Value] = summary.Skipped.GetValueOrDefault(skip.Value) + 1;
            }

            return results;
        }

        private static ResultsFileSkip? ReadLine(string line, List<ResultsColumn> columns, NumericBase defaultBase, bool reverseHashes, Dictionary<HashType, HashFactory> hashFactories,
            List<RaiderResult> results, ResultsFileSummary summary)
        {
            if (columns == null)
                return ResultsFileSkip.WithoutHeader;

            var fields = line.Split(Separator, columns.Count);

            string Field(ResultsColumn column)
            {
                var index = columns.IndexOf(column);
                return index >= 0 && index < fields.Length ? fields[index] : null;
            }

            var typesText = Field(ResultsColumn.Type)?.Trim();

            if (string.IsNullOrEmpty(typesText))
                return ResultsFileSkip.WithoutType;

            if (!TryParseHashTypes(typesText, out var hashTypes))
                return ResultsFileSkip.InvalidType;

            var isHash64 = hashTypes.HasFlag(HashType.Vlt64);

            if (isHash64 && hashTypes != HashType.Vlt64)
                return ResultsFileSkip.MixedWidths;

            var hashText = Field(ResultsColumn.Hash)?.Trim();
            ulong? hash = null;

            if (!string.IsNullOrEmpty(hashText))
            {
                if (!TryParseHash(hashText, defaultBase, isHash64, out var parsedHash))
                    return ResultsFileSkip.InvalidHash;

                hash = reverseHashes ? Hashes.Reverse(parsedHash, isHash64) : parsedHash;
            }

            var value = Field(ResultsColumn.String);
            var info = Field(ResultsColumn.Info);
            HashStatus? sentinel = value != null && StatusesByValue.TryGetValue(value, out var status) ? status : null;

            if (hash == null && (string.IsNullOrEmpty(value) || sentinel != null))
                return ResultsFileSkip.WithoutHashAndString;

            var isKnownStart = false;

            foreach (var hashType in hashTypes.GetFlags())
            {
                var result = new RaiderResult { HashType = hashType, Info = string.IsNullOrEmpty(info) ? null : info };

                if (value == null || sentinel != null)
                {
                    result.Hash = hash.Value;
                    result.Status = sentinel ?? HashStatus.Unresolved;
                    result.Value = result.Status.GetEnumMemberValue();
                }
                else
                {
                    if (!hashFactories.TryGetValue(hashType, out var hashFactory))
                    {
                        hashFactory = HashFactory.GetHashType(hashType);
                        hashFactories.Add(hashType, hashFactory);
                    }

                    var valueHash = hashFactory.Hash(value);

                    result.Hash = hash ?? valueHash;

                    if (result.Hash == valueHash)
                    {
                        result.Status = HashStatus.Known;
                        result.Value = value;
                    }
                    else if (value.Length == 0)
                    {
                        result.Status = HashStatus.Unresolved;
                        result.Value = HashStatus.Unresolved.GetEnumMemberValue();
                    }
                    else
                    {
                        result.Status = HashStatus.Unresolved;
                        result.Value = value;
                        result.KnownStart = value;
                        isKnownStart = true;
                    }
                }

                results.Add(result);
                summary.Results++;
            }

            if (isKnownStart)
                summary.KnownStarts++;

            return null;
        }

        private static bool TryParseHeader(string line, out List<ResultsColumn> columns)
        {
            columns = null;

            var trimmed = line.Trim();

            if (trimmed.Length < 2 || !trimmed.StartsWith(HeaderMark, StringComparison.Ordinal) || !trimmed.EndsWith(HeaderMark, StringComparison.Ordinal))
                return false;

            var parsedColumns = new List<ResultsColumn>();

            foreach (var name in trimmed[1..^1].Split(Separator.Trim()))
            {
                if (!ColumnsByName.TryGetValue(name.Trim(), out var column))
                    return false;

                parsedColumns.Add(column);
            }

            columns = parsedColumns;
            return true;
        }

        private static bool TryParseHashTypes(string text, out HashType hashTypes)
        {
            hashTypes = 0;

            foreach (var name in text.Split('|'))
            {
                if (!HashTypesByName.TryGetValue(name.Trim(), out var hashType))
                    return false;

                hashTypes |= hashType;
            }

            return true;
        }

        private static bool TryParseHash(string text, NumericBase defaultBase, bool isHash64, out ulong hash)
        {
            hash = 0;

            var prefixBase = NumericBases.Where(c => text.StartsWith(c.GetEnumMemberValue(), StringComparison.OrdinalIgnoreCase)).Cast<NumericBase?>().FirstOrDefault();
            var radix = Numeric.Bases[prefixBase ?? defaultBase].Base;

            if (!Hashes.IsValidHash(text, isHash64, radix))
            {
                radix = Numeric.Bases[defaultBase].Base;

                if (prefixBase == null || !Hashes.IsValidHash(text, isHash64, radix))
                    return false;
            }

            hash = Hashes.Parse(text, radix);
            return true;
        }
    }
}
