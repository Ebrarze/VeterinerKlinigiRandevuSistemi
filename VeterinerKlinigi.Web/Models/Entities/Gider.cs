using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinerKlinigi.Web.Models.Entities;

public class Gider
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Gider başlığı zorunludur.")]
    [MaxLength(150, ErrorMessage = "Başlık en fazla 150 karakter olabilir.")]
    [Display(Name = "Gider Başlığı")]
    public string Baslik { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kategori seçimi zorunludur.")]
    [Display(Name = "Kategori")]
    public GiderKategorisi Kategori { get; set; } = GiderKategorisi.AsiVeIlac;

    [Required(ErrorMessage = "Tutar zorunludur.")]
    [Range(0.01, 10000000, ErrorMessage = "Tutar 0'dan büyük olmalıdır.")]
    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Tutar (TL)")]
    public decimal Tutar { get; set; }

    [Required(ErrorMessage = "Tarih zorunludur.")]
    [DataType(DataType.Date)]
    [Display(Name = "Gider Tarihi")]
    public DateTime Tarih { get; set; } = DateTime.Today;

    [MaxLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }

    [MaxLength(256)]
    [Display(Name = "Kaydeden")]
    public string? KaydedenEmail { get; set; }

    [Display(Name = "Oluşturulma Tarihi")]
    public DateTime OlusturulmaTarihi { get; set; } = DateTime.Now;
}