using NFSRaider.Enums;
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
        public static IEnumerable<object[]> InstancesToKeepEnumValues => new List<object[]>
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
            new object[] { OrderOptions.None, 0 },
            new object[] { OrderOptions.HashAsc, 1 },
            new object[] { OrderOptions.HashDesc, 2 },
            new object[] { OrderOptions.StringAsc, 3 },
            new object[] { OrderOptions.StringDesc, 4 },
        };

        [Fact]
        public void ShouldSerializeConfigurationWithExpectedPropertyNames()
        {
            var expected = new[]
            {
                "Prefixes", "Suffixes", "WordsBetweenVariations", "Variations", "LoadedFromText", "MinVariations",
                "MaxVariations", "ProcessorsCount", "WithRepetition", "NumericBase", "HashType", "Endianess",
                "TryToBruteforce", "UseMainKeys", "UseUserKeys", "UseMergedKeys", "ForceHashListCase", "LoadOptionsTab", "RaiderMode", "FilePath",
            };

            using var json = JsonDocument.Parse(JsonSerializer.Serialize(new RaiderConfiguration()));
            var actual = json.RootElement.EnumerateObject().Select(p => p.Name);

            Assert.Equal(expected.OrderBy(n => n, StringComparer.Ordinal), actual.OrderBy(n => n, StringComparer.Ordinal));
        }

        [Fact]
        public void ShouldDeserializeConfigurationIgnoringPropertyNameCase()
        {
            var json = "{\"endianess\":2,\"hashtype\":3,\"prefixes\":\"a\",\"withrepetition\":true}";

            var actual = JsonSerializer.Deserialize<RaiderConfiguration>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            Assert.Equal(2, actual.Endianess);
            Assert.Equal(3, actual.HashType);
            Assert.Equal("a", actual.Prefixes);
            Assert.True(actual.WithRepetition);
            Assert.Null(actual.MinVariations);
        }

        [Theory]
        [MemberData(nameof(InstancesToKeepEnumValues))]
        public void ShouldKeepEnumValues(Enum value, int expected)
        {
            Assert.Equal(expected, Convert.ToInt32(value));
        }
    }
}
