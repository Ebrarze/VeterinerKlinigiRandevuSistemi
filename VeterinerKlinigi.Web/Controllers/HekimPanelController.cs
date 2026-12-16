using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Web.Data;
using VeterinerKlinigi.Web.Models.Entities;
using VeterinerKlinigi.Web.Models.ViewModels;

namespace VeterinerKlinigi.Web.Controllers;

[Authorize(Roles = $"{Roller.Veteriner},{Roller.Admin}")]
public class HekimPanelController : Controller
{
    private readonly AppDbContext _context;

    public HekimPanelController(AppDbContext context)
    {
        _context = context;
    }

    private string? MevcutKullaniciId() => User.FindFirstValue(ClaimTypes.NameIdentifier);

    private bool YetkiliMi(Randevu randevu)
    {
        if (User.IsInRole(Roller.Admin))
            return true;

        var userId = MevcutKullaniciId();
        return randevu.Veteriner?.ApplicationUserId == userId;
    }

    // GET: /HekimPanel
    public async Task<IActionResult> Index(RandevuDurumu? durum = null)
    {
        var userId = MevcutKullaniciId();

        var sorgu = _context.Randevular
            .Include(r => r.EvcilHayvan)
                .ThenInclude(e => e!.Sahip)
            .Include(r => r.Veteriner)
            .Include(r => r.Hizmet)
            .AsQueryable();

        if (!User.IsInRole(Roller.Admin))
        {
            sorgu = sorgu.Where(r => r.Veteriner != null && r.Veteriner.ApplicationUserId == userId);
        }

        if (durum.HasValue)
        {
            sorgu = sorgu.Where(r => r.Durum == durum.Value);
        }

        var randevular = await sorgu
            .OrderByDescending(r => r.RandevuTarihi)
            .ThenBy(r => r.BaslangicSaati)
            .ToListAsync();

        ViewData["SeciliDurum"] = durum;
        return View(randevular);
    }

    // POST: /HekimPanel/Onayla/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Onayla(int id)
    {
        var randevu = await _context.Randevular
            .Include(r => r.Veteriner)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (randevu == null || !YetkiliMi(randevu))
            return NotFound();

        if (randevu.Durum != RandevuDurumu.Bekliyor)
        {
            TempData["Hata"] = "Yalnızca 'Bekliyor' durumundaki randevular onaylanabilir.";
            return RedirectToAction(nameof(Index));
        }

        randevu.Durum = RandevuDurumu.Onaylandi;
        await _context.SaveChangesAsync();

        TempData["Basari"] = "Randevu onaylandı.";
        return RedirectToAction(nameof(Index));
    }

    // POST: /HekimPanel/Reddet/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reddet(int id)
    {
        var randevu = await _context.Randevular
            .Include(r => r.Veteriner)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (randevu == null || !YetkiliMi(randevu))
            return NotFound();

        if (randevu.Durum != RandevuDurumu.Bekliyor)
        {
            TempData["Hata"] = "Yalnızca 'Bekliyor' durumundaki randevular reddedilebilir.";
            return RedirectToAction(nameof(Index));
        }

        randevu.Durum = RandevuDurumu.Reddedildi;
        await _context.SaveChangesAsync();

        TempData["Basari"] = "Randevu reddedildi.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /HekimPanel/Muayene/5
    public async Task<IActionResult> Muayene(int? id)
    {
        if (id == null)
            return NotFound();

        var randevu = await _context.Randevular
            .Include(r => r.EvcilHayvan)
                .ThenInclude(e => e!.Sahip)
            .Include(r => r.EvcilHayvan)
                .ThenInclude(e => e!.AsiKayitlari)
            .Include(r => r.Veteriner)
            .Include(r => r.Hizmet)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (randevu == null || !YetkiliMi(randevu))
            return NotFound();

        var model = new MuayeneViewModel
        {
            RandevuId = randevu.Id,
            EvcilHayvanId = randevu.EvcilHayvanId,
            EvcilHayvanAdi = randevu.EvcilHayvan?.Ad ?? "-",
            EvcilHayvanTurIrk = $"{randevu.EvcilHayvan?.Tur} / {randevu.EvcilHayvan?.Irk}",
            SahipAdSoyad = randevu.EvcilHayvan?.Sahip?.AdSoyad ?? "-",
            HizmetAdi = randevu.Hizmet?.Ad ?? "-",
            VeterinerAdi = randevu.Veteriner?.AdSoyad ?? "-",
            RandevuTarihi = randevu.RandevuTarihi,
            BaslangicSaati = randevu.BaslangicSaati,
            Durum = randevu.Durum,
            MuayeneNotu = randevu.MuayeneNotu ?? string.Empty,
            MevcutAsilar = randevu.EvcilHayvan?.AsiKayitlari
                .OrderByDescending(a => a.YapildigiTarih)
                .ToList() ?? new List<AsiKaydi>()
        };

        return View(model);
    }

    // POST: /HekimPanel/Muayene/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Muayene(int id, MuayeneViewModel model)
    {
        if (id != model.RandevuId)
            return NotFound();

        var randevu = await _context.Randevular
            .Include(r => r.EvcilHayvan)
                .ThenInclude(e => e!.Sahip)
            .Include(r => r.EvcilHayvan)
                .ThenInclude(e => e!.AsiKayitlari)
            .Include(r => r.Veteriner)
            .Include(r => r.Hizmet)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (randevu == null || !YetkiliMi(randevu))
            return NotFound();

        if (!ModelState.IsValid)
        {
            model.EvcilHayvanAdi = randevu.EvcilHayvan?.Ad ?? "-";
            model.EvcilHayvanTurIrk = $"{randevu.EvcilHayvan?.Tur} / {randevu.EvcilHayvan?.Irk}";
            model.SahipAdSoyad = randevu.EvcilHayvan?.Sahip?.AdSoyad ?? "-";
            model.HizmetAdi = randevu.Hizmet?.Ad ?? "-";
            model.VeterinerAdi = randevu.Veteriner?.AdSoyad ?? "-";
            model.RandevuTarihi = randevu.RandevuTarihi;
            model.BaslangicSaati = randevu.BaslangicSaati;
            model.Durum = randevu.Durum;
            model.MevcutAsilar = randevu.EvcilHayvan?.AsiKayitlari
                .OrderByDescending(a => a.YapildigiTarih)
                .ToList() ?? new List<AsiKaydi>();
            return View(model);
        }

        randevu.MuayeneNotu = model.MuayeneNotu.Trim();
        randevu.Durum = RandevuDurumu.Tamamlandi;

        if (!string.IsNullOrWhiteSpace(model.YeniAsiAdi))
        {
            _context.AsiKayitlari.Add(new AsiKaydi
            {
                EvcilHayvanId = randevu.EvcilHayvanId,
                AsiAdi = model.YeniAsiAdi.Trim(),
                YapildigiTarih = model.YeniAsiYapildigiTarih ?? DateTime.Today,
                SonrakiDozTarihi = model.YeniAsiSonrakiDozTarihi,
                Notlar = model.YeniAsiNotlar?.Trim()
            });
        }

        await _context.SaveChangesAsync();

        TempData["Basari"] = "Muayene notu kaydedildi ve randevu tamamlandı.";
        return RedirectToAction(nameof(Muayene), new { id = randevu.Id });
    }

    // GET: /HekimPanel/AsiDuzenle/5?randevuId=10
    public async Task<IActionResult> AsiDuzenle(int? id, int randevuId)
    {
        if (id == null)
            return NotFound();

        var randevu = await _context.Randevular
            .Include(r => r.Veteriner)
            .FirstOrDefaultAsync(r => r.Id == randevuId);
        var asi = await _context.AsiKayitlari.FindAsync(id);

        if (randevu == null || asi == null || !YetkiliMi(randevu) || asi.EvcilHayvanId != randevu.EvcilHayvanId)
            return NotFound();

        ViewData["RandevuId"] = randevuId;
        return View(asi);
    }

    // POST: /HekimPanel/AsiDuzenle/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AsiDuzenle(int id, int randevuId, [Bind("Id,EvcilHayvanId,AsiAdi,YapildigiTarih,SonrakiDozTarihi,Notlar")] AsiKaydi formModel)
    {
        if (id != formModel.Id)
            return NotFound();

        var randevu = await _context.Randevular
            .Include(r => r.Veteriner)
            .FirstOrDefaultAsync(r => r.Id == randevuId);
        var mevcut = await _context.AsiKayitlari.FindAsync(id);

        if (randevu == null || mevcut == null || !YetkiliMi(randevu) || mevcut.EvcilHayvanId != randevu.EvcilHayvanId)
            return NotFound();

        ModelState.Remove(nameof(AsiKaydi.EvcilHayvan));

        if (!ModelState.IsValid)
        {
            ViewData["RandevuId"] = randevuId;
            return View(formModel);
        }

        mevcut.AsiAdi = formModel.AsiAdi.Trim();
        mevcut.YapildigiTarih = formModel.YapildigiTarih;
        mevcut.SonrakiDozTarihi = formModel.SonrakiDozTarihi;
        mevcut.Notlar = formModel.Notlar?.Trim();

        await _context.SaveChangesAsync();

        TempData["Basari"] = "Aşı kaydı güncellendi.";
        return RedirectToAction(nameof(Muayene), new { id = randevuId });
    }

    // POST: /HekimPanel/AsiSil/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AsiSil(int id, int randevuId)
    {
        var randevu = await _context.Randevular
            .Include(r => r.Veteriner)
            .FirstOrDefaultAsync(r => r.Id == randevuId);
        var asi = await _context.AsiKayitlari.FindAsync(id);

        if (randevu == null || asi == null || !YetkiliMi(randevu) || asi.EvcilHayvanId != randevu.EvcilHayvanId)
            return NotFound();

        _context.AsiKayitlari.Remove(asi);
        await _context.SaveChangesAsync();

        TempData["Basari"] = "Aşı kaydı silindi.";
        return RedirectToAction(nameof(Muayene), new { id = randevuId });
    }
}
