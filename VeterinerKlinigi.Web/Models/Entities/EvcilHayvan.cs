using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinerKlinigi.Web.Models.Entities;

public class EvcilHayvan
{
    public int Id { get; set; }

    [Required]
    public string SahipId { get; set; } = string.Empty;
    public ApplicationUser? Sahip { get; set; }

    [Required(ErrorMessage = "Evcil hayvan adı zorunludur.")]
    [MaxLength(100)]
    [Display(Name = "Ad")]
    public string Ad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tür alanı zorunludur.")]
    [MaxLength(50)]
    [Display(Name = "Tür")]
    public string Tur { get; set; } = string.Empty;

    [Required(ErrorMessage = "Irk alanı zorunludur.")]
    [MaxLength(80)]
    [Display(Name = "Irk")]
    public string Irk { get; set; } = string.Empty;

    [Required(ErrorMessage = "Doğum tarihi zorunludur.")]
    [DataType(DataType.Date)]
    [Display(Name = "Doğum Tarihi")]
    public DateTime DogumTarihi { get; set; }

    [Required(ErrorMessage = "Kilo bilgisi zorunludur.")]
    [Range(0.1, 200, ErrorMessage = "Kilo 0.1 ile 200 kg arasında olmalıdır.")]
    [Column(TypeName = "decimal(5,2)")]
    [Display(Name = "Kilo (kg)")]
    public decimal Kilo { get; set; }

    [MaxLength(300)]
    [Display(Name = "Fotoğraf")]
    public string? FotografYolu { get; set; }

    public ICollection<AsiKaydi> AsiKayitlari { get; set; } = new List<AsiKaydi>();
    public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
}
