using VeterinerKlinigi.Web.Models.DTOs;

namespace VeterinerKlinigi.Web.Services;

/// <summary>
/// MVC sayfaları, REST API ve MCP araçlarının ortak kullanacağı randevu iş kuralları sözleşmesi.
/// </summary>
public interface IRandevuService
{
    Task<List<UygunSaatDto>> UygunSaatleriGetirAsync(int hizmetId, DateTime tarih);
    Task<bool> CakismaVarMiAsync(int veterinerId, DateTime tarih, TimeSpan baslangicSaati, int sureDakika);
    Task<RandevuSonucDto> RandevuOlusturAsync(string sahipUserId, RandevuOlusturDto dto);
}
