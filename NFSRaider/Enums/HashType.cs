using System.ComponentModel.DataAnnotations;

namespace NFSRaider.Enums
{
    public enum HashType
    {
        [Display(Name = "BIN")]
        Bin,
        [Display(Name = "VLT")]
        Vlt,
        [Display(Name = "VLT64")]
        Vlt64,
        [Display(Name = "VLT+BIN")]
        VltBin,
        [Display(Name = "VLT+VLT")]
        VltVlt,
    }
}
