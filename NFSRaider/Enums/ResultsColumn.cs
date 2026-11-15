using System.ComponentModel.DataAnnotations;

namespace NFSRaider.Enums
{
    public enum ResultsColumn
    {
        [Display(Name = "Hash")]
        Hash,
        [Display(Name = "Type")]
        Type,
        [Display(Name = "String")]
        String,
        [Display(Name = "Status")]
        Status
    }
}
