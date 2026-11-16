using NFSRaider.Enums;
using NFSRaider.Helpers;
using NFSRaider.Raider.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Xunit;

namespace NFSRaiderTests
{
    public class ConfigurationContractTests
    {
        public static IEnumerable<object[]> InstancesToKeepComboBoxIndexes => new List<object[]>
        {
            new object[] { HashType.Bin, 0 },
            new object[] { HashType.Vlt, 1 },
            new object[] { HashType.Vlt64, 2 },
            new object[] { HashType.VltBin, 3 },
            new object[] { HashType.VltVlt, 4 },
            new object[] { Endianness.BigEndian, 0 },
            new object[] { Endianness.LittleEndian, 1 },
            new object[] { Endianness.Both, 2 },
            new object[] { NumericBase.Hexadecimal, 0 },
            new object[] { NumericBase.Decimal, 1 },
            new object[] { NumericBase.Octal, 2 },
            new object[] { NumericBase.Binary, 3 },
            new object[] { CaseOptions.None, 0 },
            new object[] { CaseOptions.Uppercase, 1 },
            new object[] { CaseOptions.Lowercase, 2 },
            new object[] { CaseOptions.All, 3 },
        };

        public static IEnumerable<object[]> InstancesToKeepResultsFileValues => new List<object[]>
        {
            new object[] { NumericBase.Hexadecimal, "0x" },
            new object[] { NumericBase.Decimal, "0d" },
            new object[] { NumericBase.Octal, "0o" },
            new object[] { NumericBase.Binary, "0b" },
            new object[] { HashStatus.Unknown, "HASH_UNKNOWN" },
            new object[] { HashStatus.Unresolved, "HASH_UNRESOLVED" },
            new object[] { HashType.Bin, "BIN" },
            new object[] { HashType.Vlt, "VLT" },
            new object[] { HashType.Vlt64, "VLT64" },
            new object[] { HashType.VltBin, "VLT+BIN" },
            new object[] { HashType.VltVlt, "VLT+VLT" },
        };

        [Fact]
        public void ShouldSerializeConfigurationWithExpectedPropertyNames()
        {
            var expected = new[]
            {
                "Prefixes", "Suffixes", "WordsBetweenVariations", "Variations", "LoadedFromText", "MinVariations",
                "MaxVariations", "ProcessorsCount", "WithRepetition", "NumericBase", "HashType", "Endianness",
                "TryToBruteforce", "UseSimd", "UseMainKeys", "UseUserKeys", "UseMergedKeys", "KeepKeyFilesLoaded", "ForceHashListCase", "LoadOptionsTab", "RaiderMode", "FilePath",
                "FileStartOffset", "FileEndOffset", "FileReadHashes", "FileSkipHashes",
            };

            using var json = JsonDocument.Parse(JsonSerializer.Serialize(new RaiderConfiguration()));
            var actual = json.RootElement.EnumerateObject().Select(p => p.Name);

            Assert.Equal(expected.OrderBy(n => n, StringComparer.Ordinal), actual.OrderBy(n => n, StringComparer.Ordinal));
        }

        [Fact]
        public void ShouldDeserializeConfigurationIgnoringPropertyNameCase()
        {
            var json = "{\"endianness\":2,\"hashtype\":3,\"prefixes\":\"a\",\"withrepetition\":true}";

            var actual = JsonSerializer.Deserialize<RaiderConfiguration>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            Assert.Equal(2, actual.Endianness);
            Assert.Equal(3, actual.HashType);
            Assert.Equal("a", actual.Prefixes);
            Assert.True(actual.WithRepetition);
            Assert.Null(actual.MinVariations);
        }

        [Theory]
        [MemberData(nameof(InstancesToKeepComboBoxIndexes))]
        public void ShouldKeepComboBoxIndexes(Enum value, int expected)
        {
            Assert.Equal(expected, Array.IndexOf(Enum.GetValues(value.GetType()), value));
        }

        [Theory]
        [MemberData(nameof(InstancesToKeepResultsFileValues))]
        public void ShouldKeepResultsFileValues(Enum value, string expected)
        {
            Assert.Equal(expected, value is HashType ? value.GetDisplayName() : value.GetEnumMemberValue());
        }
    }
}
