using System.ComponentModel.DataAnnotations;
using VeterinerKlinigi.Web.Models.Entities;

namespace VeterinerKlinigi.Web.Models.ViewModels;

public static class HekimGunHelper
{
    public static int GunSirasi(DayOfWeek gun) => gun == DayOfWeek.Sunday ? 7 : (int)gun;

    public static string GunAdi(DayOfWeek gun) => gun switch
    {
        DayOfWeek.Monday => "Pazartesi",
        DayOfWeek.Tuesday => "Salı",
        DayOfWeek.Wednesday => "Çarşamba",
        DayOfWeek.Thursday => "Perşembe",
        DayOfWeek.Friday => "Cuma",
        DayOfWeek.Saturday => "Cumartesi",
        DayOfWeek.Sunday => "Pazar",
        _ => gun.ToString()
    };

    public static string? GuvenliFotoUrl(string? yol)
    {
        if (string.IsNullOrWhiteSpace(yol))
            return null;

        var temiz = yol.Trim();
        if (temiz.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            temiz.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            return temiz;

        if (temiz.StartsWith("javascript:", StringComparison.OrdinalIgnoreCase) ||
            temiz.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
            return null;

        return "/" + temiz.TrimStart('~', '/');
    }
}

public class HekimAjandaSatirViewModel
{
    public int RandevuId { get; set; }
    public int EvcilHayvanId { get; set; }
    public TimeSpan BaslangicSaati { get; set; }
    public TimeSpan BitisSaati { get; set; }
    public string HayvanAdi { get; set; } = string.Empty;
    public string HayvanTuru { get; set; } = string.Empty;
    public string SahipAdi { get; set; } = string.Empty;
    public string HizmetAdi { get; set; } = string.Empty;
    public string HekimAdi { get; set; } = string.Empty;
    public RandevuDurumu Durum { get; set; }
    public decimal Ucret { get; set; }
}

public class HekimYaklasanAsiViewModel
{
    public int EvcilHayvanId { get; set; }
    public string HayvanAdi { get; set; } = string.Empty;
    public string HayvanTuru { get; set; } = string.Empty;
    public string SahipAdi { get; set; } = string.Empty;
    public string SahipIletisim { get; set; } = string.Empty;
    public string AsiAdi { get; set; } = string.Empty;
    public DateTime SonrakiDozTarihi { get; set; }
    public int KalanGun { get; set; }
}

public class HekimPanelIndexViewModel
{
    public bool AdminMi { get; set; }
    public bool HekimProfiliVarMi { get; set; }
    public string HekimAdi { get; set; } = string.Empty;
    public string UzmanlikAlani { get; set; } = string.Empty;

    // Filtreler
    public RandevuDurumu? SeciliDurum { get; set; }
    public bool SadeceBugun { get; set; }
    public DateTime? Baslangic { get; set; }
    public DateTime? Bitis { get; set; }
    public string? Arama { get; set; }

    // Canlı KPI sayıları
    public int BugunkuRandevuSayisi { get; set; }
    public int BekleyenSayisi { get; set; }
    public int OnayliSayisi { get; set; }
    public int TamamlananSayisi { get; set; }
    public int ToplamYaklasanAsiSayisi { get; set; }
    public int GecikmisAsiSayisi { get; set; }

    // Alt tablolar
    public List<HekimAjandaSatirViewModel> BugunkuRandevular { get; set; } = new();
    public List<HekimYaklasanAsiViewModel> YaklasanAsilar { get; set; } = new();
    public List<Randevu> Randevular { get; set; } = new();
}

public class HekimHastaSatirViewModel
{
    public int EvcilHayvanId { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Tur { get; set; } = string.Empty;
    public string Irk { get; set; } = string.Empty;
    public DateTime DogumTarihi { get; set; }
    public decimal Kilo { get; set; }
    public string SahipAdi { get; set; } = string.Empty;
    public string SahipIletisim { get; set; } = string.Empty;
    public int RandevuSayisi { get; set; }
    public DateTime? SonZiyaretTarihi { get; set; }
    public int AsiSayisi { get; set; }
    public DateTime? EnYakinAsiTarihi { get; set; }
    public bool GecikmisAsiVarMi { get; set; }
}

public class HekimHastalarimViewModel
{
    public bool AdminMi { get; set; }
    public bool HekimProfiliVarMi { get; set; }
    public string? Arama { get; set; }
    public List<HekimHastaSatirViewModel> Hastalar { get; set; } = new();
}

public class HekimHastaRandevuSatirViewModel
{
    public Randevu Randevu { get; set; } = new();
    public bool MuayeneDuzenleyebilirMi { get; set; }
}

public class HekimHastaKartiViewModel
{
    public bool AdminMi { get; set; }
    public EvcilHayvan Hayvan { get; set; } = new();
    public List<AsiKaydi> AsiKayitlari { get; set; } = new();
    public List<HekimHastaRandevuSatirViewModel> Randevular { get; set; } = new();
    public int? DuzenlenebilirSonRandevuId { get; set; }
}

public class HekimCalismaProfilFormViewModel
{
    [MaxLength(20, ErrorMessage = "Telefon en fazla 20 karakter olabilir.")]
    [Display(Name = "Telefon")]
    public string? Telefon { get; set; }

    [MaxLength(500, ErrorMessage = "Hakkında alanı en fazla 500 karakter olabilir.")]
    [Display(Name = "Hakkında / Biyografi")]
    public string? Biyografi { get; set; }
}

public class HekimCalismaBilgilerimViewModel
{
    public bool AdminMi { get; set; }
    public Veteriner? Hekim { get; set; }
    public List<CalismaSaati> CalismaSaatleri { get; set; } = new();
    public List<Hizmet> VerilenHizmetler { get; set; } = new();
    public HekimCalismaProfilFormViewModel ProfilForm { get; set; } = new();
}