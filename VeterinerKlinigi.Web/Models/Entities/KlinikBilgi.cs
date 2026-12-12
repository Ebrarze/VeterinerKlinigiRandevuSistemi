using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Web.Models.Entities;

public class KlinikBilgi
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Klinik adı zorunludur.")]
    [MaxLength(150)]
    [Display(Name = "Klinik Adı")]
    public string KlinikAdi { get; set; } = string.Empty;

    [Required(ErrorMessage = "Adres alanı zorunludur.")]
    [MaxLength(300)]
    [Display(Name = "Adres")]
    public string Adres { get; set; } = string.Empty;

    [Required(ErrorMessage = "Telefon numarası zorunludur.")]
    [MaxLength(20)]
    [Display(Name = "Telefon")]
    public string Telefon { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    [Display(Name = "Çalışma Günleri")]
    public string CalismaGunleri { get; set; } = "Pazartesi - Cumartesi";

    [Display(Name = "Açılış Saati")]
    public TimeSpan AcilisSaati { get; set; } = new TimeSpan(9, 0, 0);

    [Display(Name = "Kapanış Saati")]
    public TimeSpan KapanisSaati { get; set; } = new TimeSpan(18, 0, 0);
}
