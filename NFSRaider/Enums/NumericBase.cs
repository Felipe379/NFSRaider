using System.ComponentModel.DataAnnotations;

namespace NFSRaider.Enums
{
    public enum NumericBase
    {
        [Display(Name = "Hexadecimal")]
        Hexadecimal,
        [Display(Name = "Decimal")]
        Decimal,
        [Display(Name = "Octal")]
        Octal,
        [Display(Name = "Binary")]
        Binary,
    }
}
