namespace VeterinerKlinigi.Web.Models.DTOs;

public class RandevuOlusturDto
{
    public int EvcilHayvanId { get; set; }
    public int VeterinerId { get; set; }
    public int HizmetId { get; set; }
    public DateTime RandevuTarihi { get; set; }
    public TimeSpan BaslangicSaati { get; set; }
}

public class RandevuSonucDto
{
    public bool Basarili { get; set; }
    public string Mesaj { get; set; } = string.Empty;
    public int? RandevuId { get; set; }
}
