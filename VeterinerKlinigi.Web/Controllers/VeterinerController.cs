using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Web.Data;
using VeterinerKlinigi.Web.Models.Entities;
using VeterinerKlinigi.Web.Models.ViewModels;

namespace VeterinerKlinigi.Web.Controllers;

[Authorize(Roles = Roller.Admin)]
public class VeterinerController : Controller
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public VeterinerController(AppDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // GET: /Veteriner
    public async Task<IActionResult> Index()
    {
        var veterinerler = await _context.Veterinerler
            .Include(v => v.ApplicationUser)
            .Include(v => v.VeterinerHizmetler)
                .ThenInclude(vh => vh.Hizmet)
            .Include(v => v.CalismaSaatleri)
            .OrderBy(v => v.AdSoyad)
            .ToListAsync();

        return View(veterinerler);
    }

    // GET: /Veteriner/Create
    public async Task<IActionResult> Create()
    {
        var model = new VeterinerFormViewModel
        {
            TumHizmetler = await _context.Hizmetler.Where(h => h.AktifMi).OrderBy(h => h.Ad).ToListAsync(),
            CalismaGunleri = VeterinerFormViewModel.VarsayilanGunler()
        };

        return View(model);
    }

    // POST: /Veteriner/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(VeterinerFormViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Email))
            ModelState.AddModelError(nameof(model.Email), "Hekim girişi için e-posta adresi zorunludur.");

        if (string.IsNullOrWhiteSpace(model.Sifre))
            ModelState.AddModelError(nameof(model.Sifre), "Hekim girişi için şifre zorunludur.");

        CalismaSaatleriniDogrula(model);

        if (!ModelState.IsValid)
        {
            model.TumHizmetler = await _context.Hizmetler.Where(h => h.AktifMi).OrderBy(h => h.Ad).ToListAsync();
            return View(model);
        }

        var email = model.Email!.Trim();
        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            AdSoyad = model.AdSoyad.Trim(),
            PhoneNumber = model.Telefon?.Trim(),
            EmailConfirmed = true
        };

        var userResult = await _userManager.CreateAsync(user, model.Sifre!);
        if (!userResult.Succeeded)
        {
            foreach (var error in userResult.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            model.TumHizmetler = await _context.Hizmetler.Where(h => h.AktifMi).OrderBy(h => h.Ad).ToListAsync();
            return View(model);
        }

        await _userManager.AddToRoleAsync(user, Roller.Veteriner);

        var veteriner = new Veteriner
        {
            ApplicationUserId = user.Id,
            AdSoyad = model.AdSoyad.Trim(),
            UzmanlikAlani = model.UzmanlikAlani.Trim(),
            Telefon = model.Telefon?.Trim(),
            Biyografi = model.Biyografi?.Trim(),
            AktifMi = model.AktifMi
        };

        foreach (var hizmetId in model.SeciliHizmetIdleri.Distinct())
        {
            veteriner.VeterinerHizmetler.Add(new VeterinerHizmet { HizmetId = hizmetId });
        }

        foreach (var gun in model.CalismaGunleri.Where(g => g.CalisiyorMu))
        {
            veteriner.CalismaSaatleri.Add(new CalismaSaati
            {
                Gun = gun.Gun,
                BaslangicSaati = gun.BaslangicSaati,
                BitisSaati = gun.BitisSaati,
                MusaitMi = true
            });
        }

        _context.Veterinerler.Add(veteriner);
        await _context.SaveChangesAsync();

        TempData["Basari"] = $"{veteriner.AdSoyad} sisteme veteriner hekim olarak eklendi.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Veteriner/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var veteriner = await _context.Veterinerler
            .Include(v => v.ApplicationUser)
            .Include(v => v.VeterinerHizmetler)
            .Include(v => v.CalismaSaatleri)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (veteriner == null)
            return NotFound();

        var gunler = VeterinerFormViewModel.VarsayilanGunler();
        foreach (var g in gunler)
        {
            var kayitli = veteriner.CalismaSaatleri.FirstOrDefault(cs => cs.Gun == g.Gun && cs.MusaitMi);
            if (kayitli != null)
            {
                g.CalisiyorMu = true;
                g.BaslangicSaati = kayitli.BaslangicSaati;
                g.BitisSaati = kayitli.BitisSaati;
            }
            else
            {
                g.CalisiyorMu = false;
            }
        }

        var model = new VeterinerFormViewModel
        {
            Id = veteriner.Id,
            AdSoyad = veteriner.AdSoyad,
            UzmanlikAlani = veteriner.UzmanlikAlani,
            Telefon = veteriner.Telefon,
            Biyografi = veteriner.Biyografi,
            AktifMi = veteriner.AktifMi,
            Email = veteriner.ApplicationUser?.Email,
            SeciliHizmetIdleri = veteriner.VeterinerHizmetler.Select(vh => vh.HizmetId).ToList(),
            TumHizmetler = await _context.Hizmetler.Where(h => h.AktifMi).OrderBy(h => h.Ad).ToListAsync(),
            CalismaGunleri = gunler
        };

        return View(model);
    }

    // POST: /Veteriner/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, VeterinerFormViewModel model)
    {
        if (id != model.Id)
            return NotFound();

        CalismaSaatleriniDogrula(model);

        if (!ModelState.IsValid)
        {
            model.TumHizmetler = await _context.Hizmetler.Where(h => h.AktifMi).OrderBy(h => h.Ad).ToListAsync();
            return View(model);
        }

        var veteriner = await _context.Veterinerler
            .Include(v => v.VeterinerHizmetler)
            .Include(v => v.CalismaSaatleri)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (veteriner == null)
            return NotFound();

        veteriner.AdSoyad = model.AdSoyad.Trim();
        veteriner.UzmanlikAlani = model.UzmanlikAlani.Trim();
        veteriner.Telefon = model.Telefon?.Trim();
        veteriner.Biyografi = model.Biyografi?.Trim();
        veteriner.AktifMi = model.AktifMi;

        // Hizmet eşleşmelerini güncelle
        _context.VeterinerHizmetler.RemoveRange(veteriner.VeterinerHizmetler);
        foreach (var hizmetId in model.SeciliHizmetIdleri.Distinct())
        {
            veteriner.VeterinerHizmetler.Add(new VeterinerHizmet
            {
                VeterinerId = veteriner.Id,
                HizmetId = hizmetId
            });
        }

        // Çalışma saatlerini güncelle
        _context.CalismaSaatleri.RemoveRange(veteriner.CalismaSaatleri);
        foreach (var gun in model.CalismaGunleri.Where(g => g.CalisiyorMu))
        {
            veteriner.CalismaSaatleri.Add(new CalismaSaati
            {
                VeterinerId = veteriner.Id,
                Gun = gun.Gun,
                BaslangicSaati = gun.BaslangicSaati,
                BitisSaati = gun.BitisSaati,
                MusaitMi = true
            });
        }

        await _context.SaveChangesAsync();

        TempData["Basari"] = $"{veteriner.AdSoyad} bilgileri güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Veteriner/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var veteriner = await _context.Veterinerler
            .Include(v => v.ApplicationUser)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (veteriner == null)
            return NotFound();

        return View(veteriner);
    }

    // POST: /Veteriner/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var veteriner = await _context.Veterinerler
            .Include(v => v.VeterinerHizmetler)
            .Include(v => v.CalismaSaatleri)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (veteriner == null)
            return NotFound();

        bool randevusuVarMi = await _context.Randevular.AnyAsync(r => r.VeterinerId == id);
        if (randevusuVarMi)
        {
            TempData["Hata"] = $"{veteriner.AdSoyad} adına kayıtlı randevu bulunduğu için silinemez. Düzenle ekranından pasife alabilirsiniz.";
            return RedirectToAction(nameof(Index));
        }

        _context.VeterinerHizmetler.RemoveRange(veteriner.VeterinerHizmetler);
        _context.CalismaSaatleri.RemoveRange(veteriner.CalismaSaatleri);
        _context.Veterinerler.Remove(veteriner);
        await _context.SaveChangesAsync();

        TempData["Basari"] = $"{veteriner.AdSoyad} kaydı silindi.";
        return RedirectToAction(nameof(Index));
    }

    private void CalismaSaatleriniDogrula(VeterinerFormViewModel model)
    {
        foreach (var gun in model.CalismaGunleri.Where(g => g.CalisiyorMu))
        {
            if (gun.BaslangicSaati >= gun.BitisSaati)
            {
                ModelState.AddModelError(string.Empty, $"{gun.GunAdi} için başlangıç saati bitiş saatinden küçük olmalıdır.");
            }
        }
    }
}
