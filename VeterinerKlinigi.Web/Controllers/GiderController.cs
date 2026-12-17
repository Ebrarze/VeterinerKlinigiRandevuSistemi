using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Web.Data;
using VeterinerKlinigi.Web.Models.Entities;
using VeterinerKlinigi.Web.Models.ViewModels;

namespace VeterinerKlinigi.Web.Controllers;

[Authorize(Roles = Roller.Admin)]
public class GiderController : Controller
{
    private readonly AppDbContext _context;

    public GiderController(AppDbContext context)
    {
        _context = context;
    }

    // GET: /Gider
    public async Task<IActionResult> Index(
        GiderKategorisi? kategori = null,
        DateTime? baslangic = null,
        DateTime? bitis = null,
        string? arama = null)
    {
        var sorgu = _context.Giderler.AsNoTracking().AsQueryable();

        if (kategori.HasValue)
            sorgu = sorgu.Where(g => g.Kategori == kategori.Value);

        if (baslangic.HasValue)
            sorgu = sorgu.Where(g => g.Tarih >= baslangic.Value.Date);

        if (bitis.HasValue)
            sorgu = sorgu.Where(g => g.Tarih <= bitis.Value.Date);

        var aramaTemiz = arama?.Trim();
        if (!string.IsNullOrEmpty(aramaTemiz))
        {
            sorgu = sorgu.Where(g =>
                g.Baslik.Contains(aramaTemiz) ||
                (g.Aciklama != null && g.Aciklama.Contains(aramaTemiz)));
        }

        var giderler = await sorgu
            .OrderByDescending(g => g.Tarih)
            .ThenByDescending(g => g.Id)
            .ToListAsync();

        var model = new GiderIndexViewModel
        {
            Giderler = giderler,
            ToplamGider = giderler.Sum(g => g.Tutar),
            KategoriOzetleri = giderler
                .GroupBy(g => g.Kategori)
                .Select(grp => new GiderKategoriOzetViewModel
                {
                    Kategori = grp.Key,
                    Adet = grp.Count(),
                    ToplamTutar = grp.Sum(g => g.Tutar)
                })
                .OrderByDescending(x => x.ToplamTutar)
                .ToList(),
            SeciliKategori = kategori,
            BaslangicTarihi = baslangic,
            BitisTarihi = bitis,
            Arama = aramaTemiz
        };

        return View(model);
    }

    // GET: /Gider/Create
    public IActionResult Create()
    {
        return View(new Gider { Tarih = DateTime.Today });
    }

    // POST: /Gider/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Baslik,Kategori,Tutar,Tarih,Aciklama")] Gider gider)
    {
        if (!ModelState.IsValid)
            return View(gider);

        gider.KaydedenEmail = User.Identity?.Name;
        gider.OlusturulmaTarihi = DateTime.Now;

        _context.Giderler.Add(gider);
        await _context.SaveChangesAsync();

        TempData["Basari"] = $"\"{gider.Baslik}\" gider kaydı eklendi.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Gider/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var gider = await _context.Giderler.FindAsync(id);
        if (gider == null)
            return NotFound();

        return View(gider);
    }

    // POST: /Gider/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Baslik,Kategori,Tutar,Tarih,Aciklama")] Gider formModel)
    {
        if (id != formModel.Id)
            return NotFound();

        if (!ModelState.IsValid)
            return View(formModel);

        var mevcut = await _context.Giderler.FindAsync(id);
        if (mevcut == null)
            return NotFound();

        mevcut.Baslik = formModel.Baslik;
        mevcut.Kategori = formModel.Kategori;
        mevcut.Tutar = formModel.Tutar;
        mevcut.Tarih = formModel.Tarih;
        mevcut.Aciklama = formModel.Aciklama;

        await _context.SaveChangesAsync();

        TempData["Basari"] = $"\"{mevcut.Baslik}\" gider kaydı güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Gider/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var gider = await _context.Giderler
            .AsNoTracking()
            .FirstOrDefaultAsync(g => g.Id == id);

        if (gider == null)
            return NotFound();

        return View(gider);
    }

    // POST: /Gider/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var gider = await _context.Giderler.FindAsync(id);
        if (gider == null)
        {
            TempData["Hata"] = "Silinmek istenen gider kaydı bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        _context.Giderler.Remove(gider);
        await _context.SaveChangesAsync();

        TempData["Basari"] = $"\"{gider.Baslik}\" gider kaydı silindi.";
        return RedirectToAction(nameof(Index));
    }
}