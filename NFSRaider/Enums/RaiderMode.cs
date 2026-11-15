using System.ComponentModel.DataAnnotations;

namespace NFSRaider.Enums
{
    public enum RaiderMode
    {
        [Display(Name = "Unhasher")]
        Unhasher,
        [Display(Name = "Hasher")]
        Hasher,
    }
}
