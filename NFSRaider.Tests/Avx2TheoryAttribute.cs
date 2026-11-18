using System.Runtime.Intrinsics.X86;
using Xunit;

namespace NFSRaider.Tests
{
    public class Avx2TheoryAttribute : TheoryAttribute
    {
        public Avx2TheoryAttribute()
        {
            if (!Avx2.IsSupported)
                Skip = "AVX2 is not supported on this machine.";
        }
    }
}
