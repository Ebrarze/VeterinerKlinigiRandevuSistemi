using VeterinerKlinigi.Web.Models.Entities;

namespace VeterinerKlinigi.Web.Models.ViewModels;

public class MusteriSatirViewModel
{
    public string UserId { get; set; } = string.Empty;
    public string AdSoyad { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telefon { get; set; }
    public int HayvanSayisi { get; set; }
    public List<string> HayvanAdlari { get; set; } = new();
    public int ToplamRandevu { get; set; }
    public int TamamlananRandevu { get; set; }
    public decimal ToplamHarcama { get; set; }
    public DateTime? SonZiyaretTarihi { get; set; }
}

public class MusteriIndexViewModel
{
    public string? Arama { get; set; }
    public List<MusteriSatirViewModel> Musteriler { get; set; } = new();
    public int ToplamHayvan { get; set; }
    public decimal ToplamHarcama { get; set; }
}

public class MusteriDetayViewModel
{
    public ApplicationUser Musteri { get; set; } = new();
    public List<EvcilHayvan> Hayvanlar { get; set; } = new();
    public List<AsiKaydi> AsiKayitlari { get; set; } = new();
    public List<Randevu> Randevular { get; set; } = new();
    public decimal ToplamHarcama { get; set; }

    public static string YasMetni(DateTime dogumTarihi)
    {
        var bugun = DateTime.Today;
        var aylar = (bugun.Year - dogumTarihi.Year) * 12 + bugun.Month - dogumTarihi.Month;
        if (bugun.Day < dogumTarihi.Day)
            aylar--;

        if (aylar < 0)
            return "0 ay";
        if (aylar < 12)
            return $"{aylar} ay";

        var yil = aylar / 12;
        var kalanAy = aylar % 12;
        return kalanAy == 0 ? $"{yil} yaş" : $"{yil} yaş {kalanAy} ay";
    }
}