using System.ComponentModel.DataAnnotations;

namespace NFSRaider.Enums
{
    public enum ResultsPlaceholder
    {
        [Display(Name = "(HASH)")]
        Hash,
        [Display(Name = "(TYPE)")]
        Type,
        [Display(Name = "(STRING)")]
        String
    }
}
