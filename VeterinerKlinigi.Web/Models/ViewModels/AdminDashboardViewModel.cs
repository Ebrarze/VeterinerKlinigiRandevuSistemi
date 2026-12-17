using VeterinerKlinigi.Web.Models.Entities;

namespace VeterinerKlinigi.Web.Models.ViewModels;

public static class AdminDurumHelper
{
    public static string DurumAdi(RandevuDurumu durum) => durum switch
    {
        RandevuDurumu.Bekliyor => "Bekliyor",
        RandevuDurumu.Onaylandi => "Onaylandı",
        RandevuDurumu.Reddedildi => "Reddedildi",
        RandevuDurumu.Tamamlandi => "Tamamlandı",
        RandevuDurumu.IptalEdildi => "İptal Edildi",
        _ => durum.ToString()
    };

    public static string DurumRozeti(RandevuDurumu durum) => durum switch
    {
        RandevuDurumu.Bekliyor => "vet-badge-peach",
        RandevuDurumu.Onaylandi => "vet-badge-lavender",
        RandevuDurumu.Tamamlandi => "vet-badge-mint",
        RandevuDurumu.Reddedildi => "vet-badge-rose",
        RandevuDurumu.IptalEdildi => "vet-badge-soft",
        _ => "vet-badge-soft"
    };
}

public class HizmetCiroSatirViewModel
{
    public string HizmetAdi { get; set; } = string.Empty;
    public int ToplamRandevu { get; set; }
    public int TamamlananRandevu { get; set; }
    public decimal ToplamCiro { get; set; }
}

public class HekimDurumSatirViewModel
{
    public int VeterinerId { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string UzmanlikAlani { get; set; } = string.Empty;
    public bool AktifMi { get; set; }
    public int BekleyenSayisi { get; set; }
    public int OnayliSayisi { get; set; }
    public int TamamlananSayisi { get; set; }
    public decimal Kazanc { get; set; }
}

public class AylikFinansSatirViewModel
{
    public int Yil { get; set; }
    public int Ay { get; set; }
    public string Etiket { get; set; } = string.Empty;
    public decimal Gelir { get; set; }
    public decimal Gider { get; set; }
    public decimal Net => Gelir - Gider;
}

public class BugunkuRandevuSatirViewModel
{
    public int RandevuId { get; set; }
    public TimeSpan BaslangicSaati { get; set; }
    public TimeSpan BitisSaati { get; set; }
    public string HayvanAdi { get; set; } = string.Empty;
    public string SahipAdi { get; set; } = string.Empty;
    public string HizmetAdi { get; set; } = string.Empty;
    public string HekimAdi { get; set; } = string.Empty;
    public RandevuDurumu Durum { get; set; }
    public decimal Ucret { get; set; }
}

public class YaklasanAsiSatirViewModel
{
    public string HayvanAdi { get; set; } = string.Empty;
    public string HayvanTuru { get; set; } = string.Empty;
    public string SahipId { get; set; } = string.Empty;
    public string SahipAdi { get; set; } = string.Empty;
    public string SahipIletisim { get; set; } = string.Empty;
    public string AsiAdi { get; set; } = string.Empty;
    public DateTime SonrakiDozTarihi { get; set; }
    public int KalanGun { get; set; }
}

public class AdminDashboardViewModel
{
    // Dönem filtresi
    public string SeciliDonem { get; set; } = "son12ay";
    public string DonemEtiketi { get; set; } = "Son 12 Ay";
    public DateTime? BaslangicTarihi { get; set; }
    public DateTime? BitisTarihi { get; set; }

    // Canlı klinik özeti
    public int ToplamMusteri { get; set; }
    public int ToplamEvcilHayvan { get; set; }
    public int AktifHekimSayisi { get; set; }
    public int ToplamHekimSayisi { get; set; }
    public int AktifHizmetSayisi { get; set; }
    public int ToplamHizmetSayisi { get; set; }

    // Seçili dönem randevu ve finans özeti
    public int ToplamRandevu { get; set; }
    public int BekleyenRandevu { get; set; }
    public int OnayliRandevu { get; set; }
    public int TamamlananRandevu { get; set; }
    public int ReddedilenRandevu { get; set; }
    public int IptalRandevu { get; set; }

    public decimal ToplamCiro { get; set; }
    public decimal BeklenenCiro { get; set; }
    public decimal ToplamGider { get; set; }
    public decimal NetDurum => ToplamCiro - ToplamGider;

    // Canlı operasyonel takip
    public int ToplamYaklasanAsiSayisi { get; set; }
    public int GecikmisAsiSayisi { get; set; }
    public List<BugunkuRandevuSatirViewModel> BugunkuRandevular { get; set; } = new();
    public List<YaklasanAsiSatirViewModel> YaklasanAsilar { get; set; } = new();

    // Rapor tabloları ve grafikler
    public List<AylikFinansSatirViewModel> AylikOzet { get; set; } = new();
    public List<GiderKategoriOzetViewModel> GiderKategorileri { get; set; } = new();
    public List<HizmetCiroSatirViewModel> HizmetRaporu { get; set; } = new();
    public List<HekimDurumSatirViewModel> HekimDurumlari { get; set; } = new();
}