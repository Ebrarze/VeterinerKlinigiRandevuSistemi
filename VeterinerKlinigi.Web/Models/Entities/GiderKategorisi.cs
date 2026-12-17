using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Web.Models.Entities;

public enum GiderKategorisi
{
    [Display(Name = "Aşı ve İlaç Alımı")]
    AsiVeIlac = 0,

    [Display(Name = "Tıbbi Sarf Malzeme")]
    SarfMalzeme = 1,

    [Display(Name = "Personel / Maaş")]
    Personel = 2,

    [Display(Name = "Kira ve Faturalar")]
    KiraVeFatura = 3,

    [Display(Name = "Cihaz ve Bakım")]
    CihazVeBakim = 4,

    [Display(Name = "Diğer")]
    Diger = 5
}

public static class GiderKategorisiExtensions
{
    public static string GorunenAd(this GiderKategorisi kategori) => kategori switch
    {
        GiderKategorisi.AsiVeIlac => "Aşı ve İlaç Alımı",
        GiderKategorisi.SarfMalzeme => "Tıbbi Sarf Malzeme",
        GiderKategorisi.Personel => "Personel / Maaş",
        GiderKategorisi.KiraVeFatura => "Kira ve Faturalar",
        GiderKategorisi.CihazVeBakim => "Cihaz ve Bakım",
        GiderKategorisi.Diger => "Diğer",
        _ => kategori.ToString()
    };

    public static string RozetSinifi(this GiderKategorisi kategori) => kategori switch
    {
        GiderKategorisi.AsiVeIlac => "vet-badge-mint",
        GiderKategorisi.SarfMalzeme => "vet-badge-lavender",
        GiderKategorisi.Personel => "vet-badge-peach",
        GiderKategorisi.KiraVeFatura => "vet-badge-butter",
        GiderKategorisi.CihazVeBakim => "vet-badge-rose",
        _ => "vet-badge-soft"
    };
}