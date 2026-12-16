namespace VeterinerKlinigi.Web.Models.DTOs;

public class HizmetRaporDto
{
    public int HizmetId { get; set; }
    public string HizmetAdi { get; set; } = string.Empty;
    public int ToplamRandevuSayisi { get; set; }
    public int BekleyenRandevuSayisi { get; set; }
    public decimal ToplamCiro { get; set; }
    public double OrtalamaSureDakika { get; set; }
}

public class HizmetOzetDto
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public int SureDakika { get; set; }
    public decimal Ucret { get; set; }
}