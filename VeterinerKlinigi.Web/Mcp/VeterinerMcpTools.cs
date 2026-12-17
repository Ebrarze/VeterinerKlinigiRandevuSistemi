using System.ComponentModel;
using System.Globalization;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using ModelContextProtocol.Server;
using VeterinerKlinigi.Web.Models.DTOs;
using VeterinerKlinigi.Web.Services;

namespace VeterinerKlinigi.Web.Mcp;

[McpServerToolType]
public class VeterinerMcpTools(
    IRandevuService randevuService,
    IAsiService asiService,
    IHttpContextAccessor httpContextAccessor)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    [McpServerTool(Name = "uygun_saatler")]
    [Description("Seçilen hizmet ve tarih için uygun veteriner randevu saatlerini listeler.")]
    public async Task<string> UygunSaatlerAsync(
        [Description("Hizmet ID değeri (ör. 1).")] int hizmetId,
        [Description("Tarih (yyyy-MM-dd formatında, ör. 2026-12-20).")] string tarih)
    {
        if (!TarihCozumle(tarih, out var parsedTarih))
        {
            return JsonSerializer.Serialize(new
            {
                basarili = false,
                mesaj = "Geçersiz tarih formatı. Lütfen yyyy-MM-dd formatında girin (ör. 2026-12-20)."
            }, JsonOptions);
        }

        List<UygunSaatDto> saatler = await randevuService.UygunSaatleriGetirAsync(hizmetId, parsedTarih);
        return JsonSerializer.Serialize(new
        {
            basarili = true,
            adet = saatler.Count,
            uygunSaatler = saatler
        }, JsonOptions);
    }

    [McpServerTool(Name = "asi_takvimi")]
    [Description("Oturum açmış hayvan sahibinin belirtilen evcil hayvanına ait aşı takvimini getirir.")]
    public async Task<string> AsiTakvimiAsync(
        [Description("Aşı takvimi sorgulanacak evcil hayvanın adı.")] string hayvanAdi)
    {
        var userId = AktifKullaniciIdGetir();
        if (string.IsNullOrEmpty(userId))
        {
            return JsonSerializer.Serialize(new
            {
                basarili = false,
                mesaj = "Bu aracı kullanmak için oturum açmanız gerekiyor."
            }, JsonOptions);
        }

        List<AsiTakvimiDto> kayitlar = await asiService.AsiTakviminiGetirAsync(userId, hayvanAdi);
        return JsonSerializer.Serialize(new
        {
            basarili = true,
            adet = kayitlar.Count,
            asiTakvimi = kayitlar
        }, JsonOptions);
    }

    [McpServerTool(Name = "randevu_olustur")]
    [Description("Oturum açmış hayvan sahibi adına yeni bir veteriner randevusu oluşturur.")]
    public async Task<string> RandevuOlusturAsync(
        [Description("Oturum açmış kullanıcıya ait evcil hayvan ID değeri.")] int evcilHayvanId,
        [Description("Seçilen veteriner hekim ID değeri.")] int veterinerId,
        [Description("Seçilen hizmet ID değeri.")] int hizmetId,
        [Description("Randevu tarihi (yyyy-MM-dd formatında, ör. 2026-12-20).")] string randevuTarihi,
        [Description("Randevu başlangıç saati (HH:mm formatında, ör. 10:30).")] string baslangicSaati)
    {
        var userId = AktifKullaniciIdGetir();
        if (string.IsNullOrEmpty(userId))
        {
            return JsonSerializer.Serialize(new
            {
                basarili = false,
                mesaj = "Randevu oluşturmak için oturum açmanız gerekiyor."
            }, JsonOptions);
        }

        if (!TarihCozumle(randevuTarihi, out var parsedTarih))
        {
            return JsonSerializer.Serialize(new
            {
                basarili = false,
                mesaj = "Geçersiz tarih formatı. Lütfen yyyy-MM-dd formatında girin."
            }, JsonOptions);
        }

        if (!TimeSpan.TryParseExact(
                baslangicSaati,
                [@"hh\:mm", @"h\:mm", @"hh\:mm\:ss"],
                CultureInfo.InvariantCulture,
                out var parsedSaat))
        {
            return JsonSerializer.Serialize(new
            {
                basarili = false,
                mesaj = "Geçersiz saat formatı. Lütfen HH:mm formatında girin (ör. 10:30)."
            }, JsonOptions);
        }

        var dto = new RandevuOlusturDto
        {
            EvcilHayvanId = evcilHayvanId,
            VeterinerId = veterinerId,
            HizmetId = hizmetId,
            RandevuTarihi = parsedTarih,
            BaslangicSaati = parsedSaat
        };

        RandevuSonucDto sonuc = await randevuService.RandevuOlusturAsync(userId, dto);
        return JsonSerializer.Serialize(sonuc, JsonOptions);
    }

    private string? AktifKullaniciIdGetir()
    {
        return httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
    }

    private static bool TarihCozumle(string deger, out DateTime tarih)
    {
        return DateTime.TryParseExact(
            deger,
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out tarih);
    }
}