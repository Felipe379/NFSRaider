using System.ComponentModel.DataAnnotations;

namespace NFSRaider.Enums
{
    public enum ResultsColumn
    {
        [Display(Name = "Hash")]
        Hash,
        [Display(Name = "Type")]
        Type,
        [Display(Name = "Status")]
        Status,
        [Display(Name = "Info")]
        Info,
        [Display(Name = "String")]
        String
    }
}
