using System.ComponentModel.DataAnnotations;
using VeterinerKlinigi.Web.Models.Entities;

namespace VeterinerKlinigi.Web.Models.ViewModels;

public class MuayeneViewModel
{
    public int RandevuId { get; set; }
    public int EvcilHayvanId { get; set; }

    public string EvcilHayvanAdi { get; set; } = string.Empty;
    public string EvcilHayvanTurIrk { get; set; } = string.Empty;
    public DateTime? DogumTarihi { get; set; }
    public decimal? Kilo { get; set; }
    public string? FotografYolu { get; set; }

    public string SahipAdSoyad { get; set; } = string.Empty;
    public string? SahipTelefon { get; set; }
    public string? SahipEmail { get; set; }

    public string HizmetAdi { get; set; } = string.Empty;
    public string VeterinerAdi { get; set; } = string.Empty;
    public DateTime RandevuTarihi { get; set; }
    public TimeSpan BaslangicSaati { get; set; }
    public RandevuDurumu Durum { get; set; }

    [Required(ErrorMessage = "Muayene notu zorunludur.")]
    [MaxLength(2000, ErrorMessage = "Muayene notu en fazla 2000 karakter olabilir.")]
    [Display(Name = "Muayene Notu")]
    public string MuayeneNotu { get; set; } = string.Empty;

    // İsteğe bağlı: muayene sırasında yeni aşı kaydı ekleme
    [MaxLength(120)]
    [Display(Name = "Aşı Adı (Opsiyonel)")]
    public string? YeniAsiAdi { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Yapıldığı Tarih")]
    public DateTime? YeniAsiYapildigiTarih { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    [Display(Name = "Bir Sonraki Doz Tarihi")]
    public DateTime? YeniAsiSonrakiDozTarihi { get; set; }

    [MaxLength(500)]
    [Display(Name = "Aşı Notu")]
    public string? YeniAsiNotlar { get; set; }

    public List<AsiKaydi> MevcutAsilar { get; set; } = new();
    public List<Randevu> OncekiRandevular { get; set; } = new();
}