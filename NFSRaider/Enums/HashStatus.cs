using System.ComponentModel.DataAnnotations;

namespace NFSRaider.Enums
{
    public enum HashStatus
    {
        [Display(Name = "Unknown")]
        Unknown,
        [Display(Name = "Unresolved")]
        Unresolved,
        [Display(Name = "Known")]
        Known
    }
}
