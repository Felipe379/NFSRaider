using System.ComponentModel.DataAnnotations;

namespace NFSRaider.Enums
{
    public enum CaseOptions
    {
        [Display(Name = "None")]
        None,
        [Display(Name = "Uppercase")]
        Uppercase,
        [Display(Name = "Lowercase")]
        Lowercase,
        [Display(Name = "All")]
        All
    }
}
