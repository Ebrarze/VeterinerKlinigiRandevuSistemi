namespace VeterinerKlinigi.Web.Models.DTOs;

public class AsiTakvimiDto
{
    public int AsiKaydiId { get; set; }
    public string EvcilHayvanAdi { get; set; } = string.Empty;
    public string AsiAdi { get; set; } = string.Empty;
    public DateTime YapildigiTarih { get; set; }
    public DateTime? SonrakiDozTarihi { get; set; }
    public bool YaklasanMi { get; set; }
    public string? Notlar { get; set; }
}
