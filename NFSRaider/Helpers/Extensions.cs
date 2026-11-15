using NFSRaider.Enums;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text;

namespace NFSRaider.Helpers
{
    public static class Extensions
    {
        private static ConcurrentDictionary<Enum, string> DisplayNames { get; } = new ConcurrentDictionary<Enum, string>();
        private static ConcurrentDictionary<Enum, string> EnumMemberValues { get; } = new ConcurrentDictionary<Enum, string>();
        private static ConcurrentDictionary<HashType, string> HashTypesNames { get; } = new ConcurrentDictionary<HashType, string>();

        public static string GetDisplayName(this Enum value)
        {
            return DisplayNames.GetOrAdd(value, c => c.GetType().GetField(c.ToString())?.GetCustomAttribute<DisplayAttribute>()?.GetName() ?? c.ToString());
        }

        public static string GetEnumMemberValue(this Enum value)
        {
            return EnumMemberValues.GetOrAdd(value, c => c.GetType().GetField(c.ToString())?.GetCustomAttribute<EnumMemberAttribute>()?.Value);
        }

        public static string GetDisplayNames(this HashType hashTypes)
        {
            return HashTypesNames.GetOrAdd(hashTypes, c => string.Join("|", c.GetFlags().Select(d => d.GetDisplayName())));
        }

        public static IEnumerable<HashType> GetFlags(this HashType hashTypes)
        {
            return Enum.GetValues<HashType>().Where(c => hashTypes.HasFlag(c));
        }

        public static IEnumerable<string> SplitBy(this string text, char[] splitBy, char escape, StringSplitOptions stringSplitOptions = StringSplitOptions.None)
        {
            var word = new StringBuilder();
            var listOfWords = new List<string>();

            for (int i = 0; i < text.Length; i++)
            {
                var current = text[i];

                if (current == escape && i + 1 < text.Length)
                {
                    word.Append(text[++i]);
                }
                else if (splitBy.Contains(current))
                {
                    if (current == '\r' && i + 1 < text.Length && text[i + 1] == '\n' && splitBy.Contains('\n'))
                        i++;

                    listOfWords.Add(word.ToString());
                    word.Clear();
                }
                else
                {
                    word.Append(current);
                }
            }

            listOfWords.Add(word.ToString());

            if (stringSplitOptions == StringSplitOptions.RemoveEmptyEntries)
                listOfWords = listOfWords.Where(s => !string.IsNullOrEmpty(s)).ToList();

            return listOfWords;
        }
    }
}
