using NFSRaider.Helpers;
using Xunit;

namespace NFSRaider.Tests
{
    public class NumericTests
    {
        [Theory]
        [InlineData("256", 256L)]
        [InlineData("0x100", 256L)]
        [InlineData("0X1f", 31L)]
        [InlineData(" 10 ", 10L)]
        [InlineData("0", 0L)]
        public void ShouldParseDecimalAndHexadecimalOffsets(string text, long expected)
        {
            Assert.True(Numeric.TryParseOffset(text, out var actual));
            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData("")]
        [InlineData("abc")]
        [InlineData("1A")]
        [InlineData("-4")]
        [InlineData("0x")]
        [InlineData("1.000")]
        [InlineData("0xFFFFFFFFFFFFFFFF")]
        [InlineData("99999999999999999999")]
        public void ShouldRejectInvalidOffsets(string text)
        {
            Assert.False(Numeric.TryParseOffset(text, out _));
        }
    }
}
