using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Web.Data;
using VeterinerKlinigi.Web.Models.Entities;

namespace VeterinerKlinigi.Web.Controllers;

[Authorize(Roles = VeterinerKlinigi.Web.Data.Roller.Uye)]
public class EvcilHayvanController : Controller
{
    private readonly AppDbContext _context;

    public EvcilHayvanController(AppDbContext context)
    {
        _context = context;
    }

    private string? MevcutKullaniciId() => User.FindFirstValue(ClaimTypes.NameIdentifier);

    // GET: /EvcilHayvan
    public async Task<IActionResult> Index()
    {
        var userId = MevcutKullaniciId();
        if (string.IsNullOrEmpty(userId))
            return Challenge();

        var hayvanlar = await _context.EvcilHayvanlar
            .Where(e => e.SahipId == userId)
            .OrderBy(e => e.Ad)
            .ToListAsync();

        return View(hayvanlar);
    }

    // GET: /EvcilHayvan/Create
    public IActionResult Create()
    {
        return View(new EvcilHayvan { DogumTarihi = DateTime.Today.AddYears(-1) });
    }

    // POST: /EvcilHayvan/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Ad,Tur,Irk,DogumTarihi,Kilo,FotografYolu")] EvcilHayvan evcilHayvan)
    {
        var userId = MevcutKullaniciId();
        if (string.IsNullOrEmpty(userId))
            return Challenge();

        // SahipId formdan değil, oturumdaki kullanıcıdan atanır (Ownership güvenliği)
        evcilHayvan.SahipId = userId;
        ModelState.Remove(nameof(EvcilHayvan.SahipId));
        ModelState.Remove(nameof(EvcilHayvan.Sahip));

        if (evcilHayvan.DogumTarihi.Date > DateTime.Today)
        {
            ModelState.AddModelError(nameof(EvcilHayvan.DogumTarihi), "Doğum tarihi bugünden ileri bir tarih olamaz.");
        }

        if (!ModelState.IsValid)
            return View(evcilHayvan);

        _context.EvcilHayvanlar.Add(evcilHayvan);
        await _context.SaveChangesAsync();

        TempData["Basari"] = $"{evcilHayvan.Ad} başarıyla eklendi.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /EvcilHayvan/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var userId = MevcutKullaniciId();
        var evcilHayvan = await _context.EvcilHayvanlar
            .FirstOrDefaultAsync(e => e.Id == id && e.SahipId == userId);

        if (evcilHayvan == null)
            return NotFound();

        return View(evcilHayvan);
    }

    // POST: /EvcilHayvan/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Ad,Tur,Irk,DogumTarihi,Kilo,FotografYolu")] EvcilHayvan formModel)
    {
        if (id != formModel.Id)
            return NotFound();

        var userId = MevcutKullaniciId();
        var mevcut = await _context.EvcilHayvanlar
            .FirstOrDefaultAsync(e => e.Id == id && e.SahipId == userId);

        if (mevcut == null)
            return NotFound();

        ModelState.Remove(nameof(EvcilHayvan.SahipId));
        ModelState.Remove(nameof(EvcilHayvan.Sahip));

        if (formModel.DogumTarihi.Date > DateTime.Today)
        {
            ModelState.AddModelError(nameof(EvcilHayvan.DogumTarihi), "Doğum tarihi bugünden ileri bir tarih olamaz.");
        }

        if (!ModelState.IsValid)
            return View(formModel);

        mevcut.Ad = formModel.Ad;
        mevcut.Tur = formModel.Tur;
        mevcut.Irk = formModel.Irk;
        mevcut.DogumTarihi = formModel.DogumTarihi;
        mevcut.Kilo = formModel.Kilo;
        mevcut.FotografYolu = formModel.FotografYolu;

        await _context.SaveChangesAsync();

        TempData["Basari"] = $"{mevcut.Ad} bilgileri güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /EvcilHayvan/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var userId = MevcutKullaniciId();
        var evcilHayvan = await _context.EvcilHayvanlar
            .FirstOrDefaultAsync(e => e.Id == id && e.SahipId == userId);

        if (evcilHayvan == null)
            return NotFound();

        return View(evcilHayvan);
    }

    // POST: /EvcilHayvan/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var userId = MevcutKullaniciId();
        var evcilHayvan = await _context.EvcilHayvanlar
            .FirstOrDefaultAsync(e => e.Id == id && e.SahipId == userId);

        if (evcilHayvan == null)
            return NotFound();

        bool randevusuVarMi = await _context.Randevular.AnyAsync(r => r.EvcilHayvanId == id);
        if (randevusuVarMi)
        {
            TempData["Hata"] = $"{evcilHayvan.Ad} adına kayıtlı randevu bulunduğu için silinemez.";
            return RedirectToAction(nameof(Index));
        }

        _context.EvcilHayvanlar.Remove(evcilHayvan);
        await _context.SaveChangesAsync();

        TempData["Basari"] = $"{evcilHayvan.Ad} kaydı silindi.";
        return RedirectToAction(nameof(Index));
    }
}