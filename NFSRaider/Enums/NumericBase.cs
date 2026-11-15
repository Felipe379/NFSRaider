using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace NFSRaider.Enums
{
    public enum NumericBase
    {
        [Display(Name = "Hexadecimal")]
        [EnumMember(Value = "0x")]
        Hexadecimal,
        [Display(Name = "Decimal")]
        [EnumMember(Value = "0d")]
        Decimal,
        [Display(Name = "Octal")]
        [EnumMember(Value = "0o")]
        Octal,
        [Display(Name = "Binary")]
        [EnumMember(Value = "0b")]
        Binary,
    }
}
