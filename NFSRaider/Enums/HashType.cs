using System;
using System.ComponentModel.DataAnnotations;

namespace NFSRaider.Enums
{
    [Flags]
    public enum HashType
    {
        [Display(Name = "BIN")]
        Bin = 1,
        [Display(Name = "VLT")]
        Vlt = 2,
        [Display(Name = "VLT64")]
        Vlt64 = 4,
        [Display(Name = "VLT(BIN)")]
        VltBin = 8,
        [Display(Name = "VLT(VLT)")]
        VltVlt = 16,
    }
}
