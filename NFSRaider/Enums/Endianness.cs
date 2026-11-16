using System.ComponentModel.DataAnnotations;

namespace NFSRaider.Enums
{
    public enum Endianness
    {
        [Display(Name = "Big-endian")]
        BigEndian,
        [Display(Name = "Little-endian")]
        LittleEndian,
        [Display(Name = "Both")]
        Both
    }
}
