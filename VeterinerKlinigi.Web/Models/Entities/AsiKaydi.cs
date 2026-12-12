using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Web.Models.Entities;

public class AsiKaydi
{
    public int Id { get; set; }

    [Required]
    public int EvcilHayvanId { get; set; }
    public EvcilHayvan? EvcilHayvan { get; set; }

    [Required(ErrorMessage = "Aşı adı zorunludur.")]
    [MaxLength(120)]
    [Display(Name = "Aşı Adı")]
    public string AsiAdi { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yapıldığı tarih zorunludur.")]
    [DataType(DataType.Date)]
    [Display(Name = "Yapıldığı Tarih")]
    public DateTime YapildigiTarih { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Bir Sonraki Doz Tarihi")]
    public DateTime? SonrakiDozTarihi { get; set; }

    [MaxLength(500)]
    [Display(Name = "Notlar")]
    public string? Notlar { get; set; }
}
