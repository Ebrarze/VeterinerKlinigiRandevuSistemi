using VeterinerKlinigi.Web.Models.DTOs;

namespace VeterinerKlinigi.Web.Services;

/// <summary>
/// MVC sayfaları, REST API ve MCP araçlarının ortak kullanacağı aşı takibi iş kuralları sözleşmesi.
/// </summary>
public interface IAsiService
{
    Task<List<AsiTakvimiDto>> AsiTakviminiGetirAsync(string sahipUserId, string hayvanAdi);
}
