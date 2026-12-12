using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Web.Models.Entities;

public class CalismaSaati
{
    public int Id { get; set; }

    [Required]
    public int VeterinerId { get; set; }
    public Veteriner? Veteriner { get; set; }

    [Required]
    [Display(Name = "Gün")]
    public DayOfWeek Gun { get; set; }

    [Required]
    [Display(Name = "Başlangıç Saati")]
    public TimeSpan BaslangicSaati { get; set; }

    [Required]
    [Display(Name = "Bitiş Saati")]
    public TimeSpan BitisSaati { get; set; }

    [Display(Name = "Müsait mi?")]
    public bool MusaitMi { get; set; } = true;
}
