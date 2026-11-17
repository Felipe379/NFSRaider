using NFSRaider.Enums;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;

namespace NFSRaider.Helpers
{
    public static class EnumHelper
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

        public static int GetIndex<TEnum>(this TEnum value) where TEnum : struct, Enum
        {
            return Array.IndexOf(Enum.GetValues<TEnum>(), value);
        }

        public static TEnum GetValueAt<TEnum>(int index) where TEnum : struct, Enum
        {
            return Enum.GetValues<TEnum>()[index];
        }
    }
}
