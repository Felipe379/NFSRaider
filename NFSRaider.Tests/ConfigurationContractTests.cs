using NFSRaider.Enums;
using NFSRaider.Helpers;
using NFSRaider.Raider.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Xunit;

namespace NFSRaider.Tests
{
    public class ConfigurationContractTests
    {
        public static IEnumerable<object[]> InstancesToKeepConfigurationValues => new List<object[]>
        {
            new object[] { HashType.Bin, "Bin" },
            new object[] { HashType.Vlt, "Vlt" },
            new object[] { HashType.Vlt64, "Vlt64" },
            new object[] { HashType.VltBin, "VltBin" },
            new object[] { HashType.VltVlt, "VltVlt" },
            new object[] { Endianness.BigEndian, "BigEndian" },
            new object[] { Endianness.LittleEndian, "LittleEndian" },
            new object[] { Endianness.Both, "Both" },
            new object[] { NumericBase.Hexadecimal, "Hexadecimal" },
            new object[] { NumericBase.Decimal, "Decimal" },
            new object[] { NumericBase.Octal, "Octal" },
            new object[] { NumericBase.Binary, "Binary" },
            new object[] { CaseOptions.None, "None" },
            new object[] { CaseOptions.Uppercase, "Uppercase" },
            new object[] { CaseOptions.Lowercase, "Lowercase" },
            new object[] { CaseOptions.All, "All" },
            new object[] { RaiderMode.Unhasher, "Unhasher" },
            new object[] { RaiderMode.Hasher, "Hasher" },
            new object[] { FileLayoutFieldType.Read, "Read" },
            new object[] { FileLayoutFieldType.Skip, "Skip" },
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
            new object[] { HashType.VltBin, "VLT(BIN)" },
            new object[] { HashType.VltVlt, "VLT(VLT)" },
        };

        [Fact]
        public void ShouldSerializeConfigurationWithExpectedPropertyNames()
        {
            var expected = new[]
            {
                "Prefixes", "Suffixes", "WordsBetweenVariations", "MixSeparators", "Variations", "LoadedFromText", "MinVariations",
                "MaxVariations", "ProcessorsCount", "WithRepetition", "NumericBase", "HashType", "Endianness",
                "TryToBruteforce", "UseSimd", "UseMainKeys", "UseUserKeys", "UseMergedKeys", "KeepKeyFilesLoaded", "ForceHashListCase", "LoadOptionsTab", "RaiderMode", "FilePath",
                "FileStartOffset", "FileEndOffset", "FileLayout", "FileRemoveDuplicates",
            };

            using var json = JsonDocument.Parse(JsonSerializer.Serialize(new RaiderConfiguration()));
            var actual = json.RootElement.EnumerateObject().Select(p => p.Name);

            Assert.Equal(expected.OrderBy(n => n, StringComparer.Ordinal), actual.OrderBy(n => n, StringComparer.Ordinal));
        }

        [Fact]
        public void ShouldDeserializeConfigurationIgnoringPropertyNameCase()
        {
            var json = "{\"endianness\":\"Both\",\"hashtype\":\"VltBin\",\"prefixes\":\"a\",\"withrepetition\":true,\"filelayout\":[{\"type\":\"Skip\",\"size\":4}]}";

            var actual = JsonSerializer.Deserialize<RaiderConfiguration>(json, RaiderConfiguration.JsonOptions);

            Assert.Equal(Endianness.Both, actual.Endianness);
            Assert.Equal(HashType.VltBin, actual.HashType);
            Assert.Equal("a", actual.Prefixes);
            Assert.True(actual.WithRepetition);
            Assert.Null(actual.MinVariations);
            Assert.Equal(FileLayoutFieldType.Skip, Assert.Single(actual.FileLayout).Type);
        }

        [Fact]
        public void ShouldRejectEnumsAsNumbers()
        {
            Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<RaiderConfiguration>("{\"HashType\":1}", RaiderConfiguration.JsonOptions));
        }

        [Theory]
        [MemberData(nameof(InstancesToKeepConfigurationValues))]
        public void ShouldKeepConfigurationValues(Enum value, string expected)
        {
            Assert.Equal($"\"{expected}\"", JsonSerializer.Serialize(value, value.GetType(), RaiderConfiguration.JsonOptions));
        }

        [Theory]
        [MemberData(nameof(InstancesToKeepResultsFileValues))]
        public void ShouldKeepResultsFileValues(Enum value, string expected)
        {
            Assert.Equal(expected, value is HashType ? value.GetDisplayName() : value.GetEnumMemberValue());
        }
    }
}
