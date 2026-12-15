using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Web.Data;
using VeterinerKlinigi.Web.Models.DTOs;
using VeterinerKlinigi.Web.Models.Entities;
using VeterinerKlinigi.Web.Services;

namespace VeterinerKlinigi.Web.Controllers.Api;

[ApiController]
[Route("api/randevu")]
public class RandevuApiController : ControllerBase
{
    private readonly IRandevuService _randevuService;
    private readonly AppDbContext _context;

    public RandevuApiController(IRandevuService randevuService, AppDbContext context)
    {
        _randevuService = randevuService;
        _context = context;
    }

    // GET: /api/randevu/hizmetler
    [HttpGet("hizmetler")]
    public async Task<ActionResult<List<HizmetOzetDto>>> AktifHizmetleriGetir()
    {
        var hizmetler = await _context.Hizmetler
            .AsNoTracking()
            .Where(h => h.AktifMi)
            .OrderBy(h => h.Ad)
            .Select(h => new HizmetOzetDto
            {
                Id = h.Id,
                Ad = h.Ad,
                SureDakika = h.SureDakika,
                Ucret = h.Ucret
            })
            .ToListAsync();

        return Ok(hizmetler);
    }

    // GET: /api/randevu/uygun-saatler?hizmetId=1&tarih=2026-12-20
    [HttpGet("uygun-saatler")]
    public async Task<ActionResult<List<UygunSaatDto>>> UygunSaatleriGetir([FromQuery] int hizmetId, [FromQuery] DateTime tarih)
    {
        if (hizmetId <= 0)
            return BadRequest(new { mesaj = "Geçerli bir hizmet seçilmelidir." });

        var uygunSaatler = await _randevuService.UygunSaatleriGetirAsync(hizmetId, tarih);
        return Ok(uygunSaatler);
    }

    // GET: /api/randevu/hizmet-raporu?baslangic=2026-12-01&bitis=2026-12-31&hizmetId=1
    [HttpGet("hizmet-raporu")]
    public async Task<ActionResult<List<HizmetRaporDto>>> HizmetRaporuGetir(
        [FromQuery] DateTime? baslangic,
        [FromQuery] DateTime? bitis,
        [FromQuery] int? hizmetId)
    {
        var sorgu = _context.Randevular
            .AsNoTracking()
            .Include(r => r.Hizmet)
            .AsQueryable();

        if (baslangic.HasValue)
            sorgu = sorgu.Where(r => r.RandevuTarihi.Date >= baslangic.Value.Date);

        if (bitis.HasValue)
            sorgu = sorgu.Where(r => r.RandevuTarihi.Date <= bitis.Value.Date);

        if (hizmetId.HasValue && hizmetId.Value > 0)
            sorgu = sorgu.Where(r => r.HizmetId == hizmetId.Value);

        var rapor = await sorgu
            .GroupBy(r => new { r.HizmetId, HizmetAdi = r.Hizmet != null ? r.Hizmet.Ad : "Bilinmeyen Hizmet" })
            .Select(g => new HizmetRaporDto
            {
                HizmetId = g.Key.HizmetId,
                HizmetAdi = g.Key.HizmetAdi,
                ToplamRandevuSayisi = g.Count(),
                BekleyenRandevuSayisi = g.Count(x => x.Durum == RandevuDurumu.Bekliyor),
                ToplamCiro = g.Sum(x => x.Ucret),
                OrtalamaSureDakika = Math.Round(g.Average(x => (double)x.SureDakika), 1)
            })
            .OrderByDescending(r => r.ToplamCiro)
            .ToListAsync();

        return Ok(rapor);
    }
}