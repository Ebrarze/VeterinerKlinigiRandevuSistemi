using System.ComponentModel.DataAnnotations;
using VeterinerKlinigi.Web.Models.Entities;

namespace VeterinerKlinigi.Web.Models.ViewModels;

public class CalismaSaatiSatirViewModel
{
    public DayOfWeek Gun { get; set; }
    public string GunAdi { get; set; } = string.Empty;
    public bool CalisiyorMu { get; set; }

    [DataType(DataType.Time)]
    public TimeSpan BaslangicSaati { get; set; } = new TimeSpan(9, 0, 0);

    [DataType(DataType.Time)]
    public TimeSpan BitisSaati { get; set; } = new TimeSpan(18, 0, 0);
}

public class VeterinerFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ad Soyad alanı zorunludur.")]
    [MaxLength(100)]
    [Display(Name = "Ad Soyad")]
    public string AdSoyad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Uzmanlık alanı zorunludur.")]
    [MaxLength(150)]
    [Display(Name = "Uzmanlık Alanı")]
    public string UzmanlikAlani { get; set; } = string.Empty;

    [MaxLength(20)]
    [Display(Name = "Telefon")]
    public string? Telefon { get; set; }

    [MaxLength(500)]
    [Display(Name = "Hakkında")]
    public string? Biyografi { get; set; }

    [Display(Name = "Aktif mi?")]
    public bool AktifMi { get; set; } = true;

    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    [Display(Name = "Giriş E-postası")]
    public string? Email { get; set; }

    [MinLength(3, ErrorMessage = "Şifre en az 3 karakter olmalıdır.")]
    [DataType(DataType.Password)]
    [Display(Name = "Giriş Şifresi")]
    public string? Sifre { get; set; }

    public List<int> SeciliHizmetIdleri { get; set; } = new();
    public List<Hizmet> TumHizmetler { get; set; } = new();
    public List<CalismaSaatiSatirViewModel> CalismaGunleri { get; set; } = new();

    public static List<CalismaSaatiSatirViewModel> VarsayilanGunler()
    {
        var gunler = new (DayOfWeek Gun, string Ad, bool VarsayilanAktif)[]
        {
            (DayOfWeek.Monday, "Pazartesi", true),
            (DayOfWeek.Tuesday, "Salı", true),
            (DayOfWeek.Wednesday, "Çarşamba", true),
            (DayOfWeek.Thursday, "Perşembe", true),
            (DayOfWeek.Friday, "Cuma", true),
            (DayOfWeek.Saturday, "Cumartesi", false),
            (DayOfWeek.Sunday, "Pazar", false)
        };

        return gunler.Select(g => new CalismaSaatiSatirViewModel
        {
            Gun = g.Gun,
            GunAdi = g.Ad,
            CalisiyorMu = g.VarsayilanAktif,
            BaslangicSaati = new TimeSpan(9, 0, 0),
            BitisSaati = new TimeSpan(18, 0, 0)
        }).ToList();
    }
}
