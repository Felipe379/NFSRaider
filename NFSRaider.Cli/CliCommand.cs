using System.ComponentModel.DataAnnotations;

namespace NFSRaider.Cli
{
    public enum CliCommand
    {
        [Display(Name = "unhash")]
        Unhash,
        [Display(Name = "unhash-file")]
        UnhashFile,
        [Display(Name = "hash")]
        Hash,
        [Display(Name = "hash-file")]
        HashFile,
        [Display(Name = "unresolved")]
        Unresolved,
        [Display(Name = "export-keys")]
        ExportKeys,
        [Display(Name = "hash-diff")]
        HashDiff
    }
}
