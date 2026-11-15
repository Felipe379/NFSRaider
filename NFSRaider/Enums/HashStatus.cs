using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace NFSRaider.Enums
{
    public enum HashStatus
    {
        [Display(Name = "Unknown")]
        [EnumMember(Value = "HASH_UNKNOWN")]
        Unknown,
        [Display(Name = "Unresolved")]
        [EnumMember(Value = "HASH_UNRESOLVED")]
        Unresolved,
        [Display(Name = "Known")]
        Known
    }
}
