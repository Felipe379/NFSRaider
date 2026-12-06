using NFSRaider.Enums;
using NFSRaider.Results;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace NFSRaider.Helpers
{
    public static class Hashes
    {
        private static readonly Regex Hash32Hexadecimal = new(@"^(((0x)|(0X)){0,1}[0-9a-fA-F]{1,8})$", RegexOptions.Compiled);
        private static readonly Regex Hash32Decimal = new(@"^(((0d)|(0D)){0,1}[0-9]{1,10})$", RegexOptions.Compiled);
        private static readonly Regex Hash32Octal = new(@"^(((0o)|(0O)){0,1}[0-7]{1,11})$", RegexOptions.Compiled);
        private static readonly Regex Hash32Binary = new(@"^(((0b)|(0B)){0,1}[0-1]{1,32})$", RegexOptions.Compiled);


        private static readonly Regex HashAnyLengthHexadecimal = new(@"^(((0x)|(0X)){0,1}[0-9a-fA-F]{1,16})$", RegexOptions.Compiled);
        private static readonly Regex HashAnyLengthDecimal = new(@"^(((0d)|(0D)){0,1}[0-9]{1,20})$", RegexOptions.Compiled);
        private static readonly Regex HashAnyLengthOctal = new(@"^(((0o)|(0O)){0,1}[0-7]{1,22})$", RegexOptions.Compiled);
        private static readonly Regex HashAnyLengthBinary = new(@"^(((0b)|(0B)){0,1}[0-1]{1,64})$", RegexOptions.Compiled);

        public static bool IsValidHash(string hash, bool isHash64, int numericBase)
        {
            if (!isHash64)
                return IsHash32(hash, numericBase);

            var regex = numericBase switch
            {
                16 => HashAnyLengthHexadecimal,
                10 => HashAnyLengthDecimal,
                8 => HashAnyLengthOctal,
                2 => HashAnyLengthBinary,
                _ => throw new NotImplementedException(),
            };

            return regex.IsMatch(hash) && TryParse(hash, numericBase, out _);
        }

        public static IEnumerable<ulong> ParseList(string text, bool isHash64, int numericBase, Endianness endianness)
        {
            var validHashes = text.Split(new[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(c => Regex.Replace(c, @"[^0-9A-Za-z]", ""))
                .Where(c => IsValidHash(c, isHash64, numericBase))
                .ToArray();

            var reversedHashes = validHashes.Select(h => Reverse(h, isHash64, numericBase));
            var hashes = validHashes.Select(h => Parse(h, numericBase));

            return endianness switch
            {
                Endianness.BigEndian => hashes,
                Endianness.LittleEndian => reversedHashes,
                Endianness.Both => hashes.Concat(reversedHashes),
                _ => throw new ArgumentOutOfRangeException(nameof(endianness), endianness, null)
            };
        }

        public static string FirstFieldOfResultLines(string text)
        {
            var lines = text.Split('\n')
                .Select(c => c.TrimEnd('\r'))
                .Where(c => !c.StartsWith(':') && !c.StartsWith('['))
                .Select(c =>
                {
                    var separator = c.IndexOf(ResultsFile.Separator, StringComparison.Ordinal);
                    return separator < 0 ? c : c[..separator];
                });

            return string.Join("\n", lines);
        }

        public static ulong Parse(string hash, int numericBase)
        {
            return Convert.ToUInt64(RemovePrefix(hash, numericBase), numericBase);
        }

        public static ulong Reverse(string hash, bool isHash64, int numericBase)
        {
            return isHash64
                ? BinaryPrimitives.ReverseEndianness(Parse(hash, numericBase))
                : BinaryPrimitives.ReverseEndianness((uint)Parse(hash, numericBase));
        }

        public static ulong Reverse(ulong hash, bool isHash64)
        {
            return isHash64
                ? BinaryPrimitives.ReverseEndianness(Convert.ToUInt64(hash))
                : BinaryPrimitives.ReverseEndianness(Convert.ToUInt32(hash));
        }

        public static bool IsHash32(string hash, int numericBase)
        {
            var regex = numericBase switch
            {
                16 => Hash32Hexadecimal,
                10 => Hash32Decimal,
                8 => Hash32Octal,
                2 => Hash32Binary,
                _ => throw new NotImplementedException(),
            };

            return regex.IsMatch(hash) && TryParse(hash, numericBase, out var value) && value <= uint.MaxValue;
        }


        private static bool TryParse(string hash, int numericBase, out ulong value)
        {
            try
            {
                value = Parse(hash, numericBase);
                return true;
            }
            catch (OverflowException)
            {
                value = 0;
                return false;
            }
        }

        private static string RemovePrefix(string hash, int numericBase)
        {
            var prefix = numericBase switch
            {
                16 => "0x",
                10 => "0d",
                8 => "0o",
                2 => "0b",
                _ => throw new NotImplementedException(),
            };

            return hash.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) ? hash[prefix.Length..] : hash;
        }
    }
}
