using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Web.Data;
using VeterinerKlinigi.Web.Models.Entities;

namespace VeterinerKlinigi.Web.Controllers;

[Authorize(Roles = Roller.Admin)]
public class HizmetController : Controller
{
    private readonly AppDbContext _context;

    public HizmetController(AppDbContext context)
    {
        _context = context;
    }

    // GET: /Hizmet
    public async Task<IActionResult> Index()
    {
        var hizmetler = await _context.Hizmetler
            .OrderBy(h => h.Ad)
            .ToListAsync();
        return View(hizmetler);
    }

    // GET: /Hizmet/Create
    public IActionResult Create()
    {
        return View(new Hizmet { SureDakika = 30, AktifMi = true });
    }

    // POST: /Hizmet/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Ad,Aciklama,SureDakika,Ucret,AktifMi")] Hizmet hizmet)
    {
        if (!ModelState.IsValid)
            return View(hizmet);

        _context.Hizmetler.Add(hizmet);
        await _context.SaveChangesAsync();

        TempData["Basari"] = $"{hizmet.Ad} hizmeti eklendi.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Hizmet/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var hizmet = await _context.Hizmetler.FindAsync(id);
        if (hizmet == null)
            return NotFound();

        return View(hizmet);
    }

    // POST: /Hizmet/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Ad,Aciklama,SureDakika,Ucret,AktifMi")] Hizmet formModel)
    {
        if (id != formModel.Id)
            return NotFound();

        if (!ModelState.IsValid)
            return View(formModel);

        var mevcut = await _context.Hizmetler.FindAsync(id);
        if (mevcut == null)
            return NotFound();

        mevcut.Ad = formModel.Ad;
        mevcut.Aciklama = formModel.Aciklama;
        mevcut.SureDakika = formModel.SureDakika;
        mevcut.Ucret = formModel.Ucret;
        mevcut.AktifMi = formModel.AktifMi;

        await _context.SaveChangesAsync();

        TempData["Basari"] = $"{mevcut.Ad} hizmeti güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Hizmet/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var hizmet = await _context.Hizmetler.FindAsync(id);
        if (hizmet == null)
            return NotFound();

        return View(hizmet);
    }

    // POST: /Hizmet/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var hizmet = await _context.Hizmetler.FindAsync(id);
        if (hizmet == null)
            return NotFound();

        bool randevudaKullaniliyor = await _context.Randevular.AnyAsync(r => r.HizmetId == id);
        if (randevudaKullaniliyor)
        {
            TempData["Hata"] = $"{hizmet.Ad} hizmetine ait randevular bulunduğu için silinemez. Bunun yerine düzenle ekranından pasife alabilirsiniz.";
            return RedirectToAction(nameof(Index));
        }

        _context.Hizmetler.Remove(hizmet);
        await _context.SaveChangesAsync();

        TempData["Basari"] = $"{hizmet.Ad} hizmeti silindi.";
        return RedirectToAction(nameof(Index));
    }
}
