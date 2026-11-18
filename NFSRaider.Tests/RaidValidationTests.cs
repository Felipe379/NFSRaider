using NFSRaider.Enums;
using NFSRaider.Raider;
using NFSRaider.Raider.Model;
using System.Collections.Generic;
using System.IO;
using Xunit;

namespace NFSRaider.Tests
{
    public class RaidValidationTests
    {
        [Theory]
        [InlineData(false, false, "0x1", 1, 6, "", "", "", "You must either use the keys files or try to bruteforce")]
        [InlineData(true, false, " ", 1, 6, "", "", "", "You must include hashes on the list")]
        [InlineData(true, true, "0x1", 3, 2, "", "a", "", "Minimum amount of variations cannot be bigger")]
        [InlineData(true, true, "0x1", 1, 2, "", "", "", "You must fill at least one of those: Prefixes, Variations or Suffixes")]
        public void ShouldExplainInvalidUnhashFromText(bool useKeys, bool bruteforce, string hashes, int min, int max, string prefixes, string variations, string suffixes, string expected)
        {
            Assert.Contains(expected, RaidValidation.UnhashFromText(useKeys, bruteforce, hashes, min, max, prefixes, variations, suffixes));
        }

        [Fact]
        public void ShouldAcceptValidUnhashFromText()
        {
            Assert.Empty(RaidValidation.UnhashFromText(true, true, "0x1", 1, 2, "", "a", ""));
        }

        [Theory]
        [InlineData("x", "0", "Start offset must be")]
        [InlineData("0", "-1", "End offset must be")]
        public void ShouldExplainInvalidOffsets(string start, string end, string expected)
        {
            var file = Path.GetTempFileName();

            try
            {
                Assert.Contains(expected, RaidValidation.FromFile(file, RaiderMode.Unhasher, true, start, end, new List<FileLayoutField>(), out _, out _));
            }
            finally
            {
                File.Delete(file);
            }
        }

        [Fact]
        public void ShouldRequireAReadRowInTheLayout()
        {
            var file = Path.GetTempFileName();

            try
            {
                var layout = new List<FileLayoutField> { new FileLayoutField { Type = FileLayoutFieldType.Skip, Size = 4 } };

                Assert.Contains("Layout must have at least one Read row", RaidValidation.FromFile(file, RaiderMode.Unhasher, true, "0", "0", layout, out _, out _));
            }
            finally
            {
                File.Delete(file);
            }
        }

        [Fact]
        public void ShouldOnlyCheckTheFileWhenHashing()
        {
            var file = Path.GetTempFileName();

            try
            {
                Assert.Empty(RaidValidation.FromFile(file, RaiderMode.Hasher, false, "x", "x", new List<FileLayoutField>(), out _, out _));
            }
            finally
            {
                File.Delete(file);
            }

            Assert.Contains("File not found", RaidValidation.FromFile(Path.Combine(Path.GetTempPath(), "missing-nfsraider-file"), RaiderMode.Hasher, false, "x", "x", new List<FileLayoutField>(), out _, out _));
        }
    }
}
