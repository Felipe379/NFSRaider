using System.ComponentModel.DataAnnotations;

namespace NFSRaider.Enums
{
    public enum Endianness
    {
        [Display(Name = "Big-endian (file)")]
        BigEndian,
        [Display(Name = "Little-endian (memory)")]
        LittleEndian,
        [Display(Name = "Both")]
        Both
    }
}
