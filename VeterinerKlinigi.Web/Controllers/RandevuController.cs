using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Web.Data;
using VeterinerKlinigi.Web.Models.DTOs;
using VeterinerKlinigi.Web.Models.Entities;
using VeterinerKlinigi.Web.Services;

namespace VeterinerKlinigi.Web.Controllers;

[Authorize(Roles = VeterinerKlinigi.Web.Data.Roller.Uye)]
public class RandevuController : Controller
{
    private readonly AppDbContext _context;
    private readonly IRandevuService _randevuService;

    public RandevuController(AppDbContext context, IRandevuService randevuService)
    {
        _context = context;
        _randevuService = randevuService;
    }

    private string? MevcutKullaniciId() => User.FindFirstValue(ClaimTypes.NameIdentifier);

    // GET: /Randevu
    public async Task<IActionResult> Index()
    {
        var userId = MevcutKullaniciId();
        if (string.IsNullOrEmpty(userId))
            return Challenge();

        var randevular = await _context.Randevular
            .AsNoTracking()
            .Include(r => r.EvcilHayvan)
            .Include(r => r.Veteriner)
            .Include(r => r.Hizmet)
            .Where(r => r.EvcilHayvan != null && r.EvcilHayvan.SahipId == userId)
            .OrderByDescending(r => r.RandevuTarihi)
            .ThenByDescending(r => r.BaslangicSaati)
            .ToListAsync();

        return View(randevular);
    }

    // GET: /Randevu/Create
    public async Task<IActionResult> Create()
    {
        var userId = MevcutKullaniciId();
        if (string.IsNullOrEmpty(userId))
            return Challenge();

        await SecimListeleriniDoldurAsync(userId);

        var model = new RandevuOlusturDto
        {
            RandevuTarihi = DateTime.Today.AddDays(1)
        };

        return View(model);
    }

    // POST: /Randevu/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RandevuOlusturDto dto)
    {
        var userId = MevcutKullaniciId();
        if (string.IsNullOrEmpty(userId))
            return Challenge();

        if (dto.EvcilHayvanId <= 0)
            ModelState.AddModelError(nameof(dto.EvcilHayvanId), "Lütfen evcil hayvanınızı seçin.");

        if (dto.HizmetId <= 0)
            ModelState.AddModelError(nameof(dto.HizmetId), "Lütfen bir hizmet seçin.");

        if (dto.VeterinerId <= 0 || dto.BaslangicSaati == TimeSpan.Zero)
            ModelState.AddModelError(nameof(dto.BaslangicSaati), "Lütfen listeden uygun bir hekim ve randevu saati seçin.");

        if (!ModelState.IsValid)
        {
            await SecimListeleriniDoldurAsync(userId);
            return View(dto);
        }

        var sonuc = await _randevuService.RandevuOlusturAsync(userId, dto);
        if (!sonuc.Basarili)
        {
            TempData["Hata"] = sonuc.Mesaj;
            await SecimListeleriniDoldurAsync(userId);
            return View(dto);
        }

        TempData["Basari"] = sonuc.Mesaj;
        return RedirectToAction(nameof(Index));
    }

    // POST: /Randevu/IptalEt/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> IptalEt(int id)
    {
        var userId = MevcutKullaniciId();
        if (string.IsNullOrEmpty(userId))
            return Challenge();

        // Ownership / IDOR kontrolü: Yalnızca kendi hayvanına ait randevuyu iptal edebilir
        var randevu = await _context.Randevular
            .Include(r => r.EvcilHayvan)
            .FirstOrDefaultAsync(r => r.Id == id && r.EvcilHayvan != null && r.EvcilHayvan.SahipId == userId);

        if (randevu == null)
            return NotFound();

        if (randevu.Durum != RandevuDurumu.Bekliyor && randevu.Durum != RandevuDurumu.Onaylandi)
        {
            TempData["Hata"] = "Yalnızca 'Bekliyor' veya 'Onaylandı' durumundaki randevular iptal edilebilir.";
            return RedirectToAction(nameof(Index));
        }

        randevu.Durum = RandevuDurumu.IptalEdildi;
        await _context.SaveChangesAsync();

        TempData["Basari"] = "Randevunuz başarıyla iptal edildi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task SecimListeleriniDoldurAsync(string userId)
    {
        var hayvanlar = await _context.EvcilHayvanlar
            .AsNoTracking()
            .Where(e => e.SahipId == userId)
            .OrderBy(e => e.Ad)
            .Select(e => new { e.Id, AdTur = $"{e.Ad} ({e.Tur})" })
            .ToListAsync();

        var hizmetler = await _context.Hizmetler
            .AsNoTracking()
            .Where(h => h.AktifMi)
            .OrderBy(h => h.Ad)
            .Select(h => new { h.Id, Aciklama = $"{h.Ad} — {h.SureDakika} dk ({h.Ucret:N2} TL)" })
            .ToListAsync();

        ViewBag.HayvanSayisi = hayvanlar.Count;
        ViewBag.EvcilHayvanlar = new SelectList(hayvanlar, "Id", "AdTur");
        ViewBag.Hizmetler = new SelectList(hizmetler, "Id", "Aciklama");
    }
}