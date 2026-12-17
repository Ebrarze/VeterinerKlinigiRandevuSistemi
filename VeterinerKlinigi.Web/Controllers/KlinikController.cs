using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Web.Data;
using VeterinerKlinigi.Web.Models.Entities;

namespace VeterinerKlinigi.Web.Controllers;

[Authorize(Roles = Roller.Admin)]
public class KlinikController : Controller
{
    private readonly AppDbContext _context;

    public KlinikController(AppDbContext context)
    {
        _context = context;
    }

    // GET: /Klinik
    public async Task<IActionResult> Index()
    {
        var klinik = await _context.KlinikBilgileri.FirstOrDefaultAsync();
        if (klinik == null)
        {
            klinik = new KlinikBilgi
            {
                KlinikAdi = "PatiDost Veteriner Kliniği",
                Adres = "Serdivan, Sakarya",
                Telefon = "0264 000 00 00",
                CalismaGunleri = "Pazartesi - Cumartesi",
                AcilisSaati = new TimeSpan(9, 0, 0),
                KapanisSaati = new TimeSpan(18, 0, 0)
            };
        }

        return View(klinik);
    }

    // POST: /Klinik
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index([Bind("Id,KlinikAdi,Adres,Telefon,CalismaGunleri,AcilisSaati,KapanisSaati")] KlinikBilgi formModel)
    {
        if (formModel.AcilisSaati >= formModel.KapanisSaati)
        {
            ModelState.AddModelError(string.Empty, "Açılış saati kapanış saatinden önce olmalıdır.");
        }

        if (!ModelState.IsValid)
            return View(formModel);

        var mevcut = await _context.KlinikBilgileri.FirstOrDefaultAsync();
        if (mevcut == null)
        {
            _context.KlinikBilgileri.Add(formModel);
        }
        else
        {
            mevcut.KlinikAdi = formModel.KlinikAdi.Trim();
            mevcut.Adres = formModel.Adres.Trim();
            mevcut.Telefon = formModel.Telefon.Trim();
            mevcut.CalismaGunleri = formModel.CalismaGunleri.Trim();
            mevcut.AcilisSaati = formModel.AcilisSaati;
            mevcut.KapanisSaati = formModel.KapanisSaati;
        }

        await _context.SaveChangesAsync();

        TempData["Basari"] = "Klinik bilgileri başarıyla güncellendi.";
        return RedirectToAction(nameof(Index));
    }
}
