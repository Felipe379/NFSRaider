using NFSRaider.Case;
using NFSRaider.Enums;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace NFSRaider.Tests
{
    public class CaseFactoryTests
    {
        public static IEnumerable<object[]> InstancesToChangeCaseCorrectly => new List<object[]>
        {
            new object[] { CaseOptions.None, "Ab", new[] { "Ab" } },
            new object[] { CaseOptions.Uppercase, "Ab", new[] { "AB" } },
            new object[] { CaseOptions.Lowercase, "Ab", new[] { "ab" } },
            new object[] { CaseOptions.All, "Ab", new[] { "Ab", "ab", "AB" } },
            new object[] { CaseOptions.All, "ab", new[] { "ab", "AB" } },
            new object[] { CaseOptions.All, "AB", new[] { "AB", "ab" } },
            new object[] { CaseOptions.All, "12", new[] { "12" } },
        };

        [Theory]
        [MemberData(nameof(InstancesToChangeCaseCorrectly))]
        public void ShouldChangeCaseCorrectly(CaseOptions caseOption, string value, string[] expected)
        {
            var actual = CaseFactory.GetCaseType(caseOption).ChangeCase(value).ToArray();

            Assert.Equal(expected, actual);
        }
    }
}
