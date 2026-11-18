using NFSRaider.Enums;
using NFSRaider.Helpers;
using NFSRaider.Raider.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace NFSRaider.Raider
{
    public static class RaidValidation
    {
        public static string KeysFiles(bool useKeys)
        {
            return useKeys ? string.Empty : $"- You must use at least one of the keys files.{Environment.NewLine}";
        }

        public static string UnhashFromText(bool useKeys, bool tryBruteforce, string hashes, int minVariations, int maxVariations, string prefixes, string variations, string suffixes)
        {
            var message = string.Empty;

            if (!useKeys && !tryBruteforce)
                message += $"- You must either use the keys files or try to bruteforce.{Environment.NewLine}";
            if (string.IsNullOrWhiteSpace(hashes))
                message += $"- You must include hashes on the list.{Environment.NewLine}";
            if (tryBruteforce)
            {
                if (minVariations > maxVariations)
                    message += $"- Minimum amount of variations cannot be bigger than the maximum amount of variations.{Environment.NewLine}";
                if (string.IsNullOrWhiteSpace(prefixes) && string.IsNullOrWhiteSpace(variations) && string.IsNullOrWhiteSpace(suffixes))
                    message += $"- You must fill at least one of those: Prefixes, Variations or Suffixes.";
            }

            return message;
        }

        public static string HashFromText(string strings)
        {
            return string.IsNullOrWhiteSpace(strings) ? $"- You must include hashes on the list.{Environment.NewLine}" : string.Empty;
        }

        public static string FromFile(string filePath, RaiderMode mode, bool useKeys, string startOffsetText, string endOffsetText, IReadOnlyList<FileLayoutField> layout, out long startOffset, out long endOffset)
        {
            var message = string.Empty;
            startOffset = 0L;
            endOffset = 0L;

            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                message += $"- File not found.{Environment.NewLine}";

            if (mode == RaiderMode.Unhasher)
            {
                message += KeysFiles(useKeys);

                if (!Numeric.TryParseOffset(startOffsetText, out startOffset))
                    message += $"- Start offset must be a positive decimal number or a hexadecimal number starting with 0x.{Environment.NewLine}";

                if (!Numeric.TryParseOffset(endOffsetText, out endOffset))
                    message += $"- End offset must be a positive decimal number or a hexadecimal number starting with 0x.{Environment.NewLine}";

                if (layout.Count > 0 && layout.All(f => f.Type == FileLayoutFieldType.Skip))
                    message += $"- Layout must have at least one Read row.{Environment.NewLine}";
            }

            return message;
        }
    }
}
