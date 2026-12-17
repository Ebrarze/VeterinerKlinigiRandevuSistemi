using VeterinerKlinigi.Web.Models.Entities;

namespace VeterinerKlinigi.Web.Models.ViewModels;

public class GiderKategoriOzetViewModel
{
    public GiderKategorisi Kategori { get; set; }
    public int Adet { get; set; }
    public decimal ToplamTutar { get; set; }
}

public class GiderIndexViewModel
{
    public List<Gider> Giderler { get; set; } = new();
    public List<GiderKategoriOzetViewModel> KategoriOzetleri { get; set; } = new();
    public decimal ToplamGider { get; set; }

    public GiderKategorisi? SeciliKategori { get; set; }
    public DateTime? BaslangicTarihi { get; set; }
    public DateTime? BitisTarihi { get; set; }
    public string? Arama { get; set; }
}