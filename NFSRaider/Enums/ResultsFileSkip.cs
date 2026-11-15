using System.ComponentModel.DataAnnotations;

namespace NFSRaider.Enums
{
    public enum ResultsFileSkip
    {
        [Display(Name = "before a header line")]
        WithoutHeader,
        [Display(Name = "without TYPE")]
        WithoutType,
        [Display(Name = "with an invalid TYPE")]
        InvalidType,
        [Display(Name = "mixing 32 and 64 bit types")]
        MixedWidths,
        [Display(Name = "with an invalid HASH")]
        InvalidHash,
        [Display(Name = "without HASH and STRING")]
        WithoutHashAndString
    }
}
