using System.ComponentModel.DataAnnotations;

namespace NFSRaider.Enums
{
    public enum BinRelationKind
    {
        [Display(Name = "Character")]
        Character,
        [Display(Name = "Digit pair")]
        DigitPair,
        [Display(Name = "Tail")]
        Tail
    }
}
