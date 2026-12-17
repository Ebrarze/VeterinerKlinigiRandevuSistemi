namespace VeterinerKlinigi.Web.Models.ViewModels;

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

public class AdminDashboardViewModel
{
    public int ToplamMusteri { get; set; }
    public int ToplamEvcilHayvan { get; set; }
    public int AktifHekimSayisi { get; set; }
    public int ToplamHekimSayisi { get; set; }
    public int AktifHizmetSayisi { get; set; }
    public int ToplamRandevu { get; set; }
    public int BekleyenRandevu { get; set; }
    public int TamamlananRandevu { get; set; }
    public decimal ToplamCiro { get; set; }

    public List<HizmetCiroSatirViewModel> HizmetRaporu { get; set; } = new();
    public List<HekimDurumSatirViewModel> HekimDurumlari { get; set; } = new();
}
