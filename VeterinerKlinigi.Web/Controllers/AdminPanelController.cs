using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Web.Data;
using VeterinerKlinigi.Web.Models.Entities;
using VeterinerKlinigi.Web.Models.ViewModels;

namespace VeterinerKlinigi.Web.Controllers;

[Authorize(Roles = Roller.Admin)]
public class AdminPanelController : Controller
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public AdminPanelController(AppDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // GET: /AdminPanel
    public async Task<IActionResult> Index()
    {
        var uyeler = await _userManager.GetUsersInRoleAsync(Roller.Uye);
        var hekimler = await _context.Veterinerler.AsNoTracking().ToListAsync();
        var hizmetler = await _context.Hizmetler.AsNoTracking().ToListAsync();
        var randevular = await _context.Randevular
            .Include(r => r.Hizmet)
            .AsNoTracking()
            .ToListAsync();

        var model = new AdminDashboardViewModel
        {
            ToplamMusteri = uyeler.Count,
            ToplamEvcilHayvan = await _context.EvcilHayvanlar.CountAsync(),
            AktifHekimSayisi = hekimler.Count(v => v.AktifMi),
            ToplamHekimSayisi = hekimler.Count,
            AktifHizmetSayisi = hizmetler.Count(h => h.AktifMi),
            ToplamRandevu = randevular.Count,
            BekleyenRandevu = randevular.Count(r => r.Durum == RandevuDurumu.Bekliyor),
            TamamlananRandevu = randevular.Count(r => r.Durum == RandevuDurumu.Tamamlandi),
            ToplamCiro = randevular
                .Where(r => r.Durum == RandevuDurumu.Tamamlandi)
                .Sum(r => r.Ucret),

            HizmetRaporu = hizmetler
                .Select(h =>
                {
                    var hRandevular = randevular.Where(r => r.HizmetId == h.Id).ToList();
                    return new HizmetCiroSatirViewModel
                    {
                        HizmetAdi = h.Ad,
                        ToplamRandevu = hRandevular.Count,
                        TamamlananRandevu = hRandevular.Count(r => r.Durum == RandevuDurumu.Tamamlandi),
                        ToplamCiro = hRandevular.Where(r => r.Durum == RandevuDurumu.Tamamlandi).Sum(r => r.Ucret)
                    };
                })
                .OrderByDescending(x => x.ToplamCiro)
                .ThenBy(x => x.HizmetAdi)
                .ToList(),

            HekimDurumlari = hekimler
                .Select(v =>
                {
                    var vRandevular = randevular.Where(r => r.VeterinerId == v.Id).ToList();
                    return new HekimDurumSatirViewModel
                    {
                        VeterinerId = v.Id,
                        AdSoyad = v.AdSoyad,
                        UzmanlikAlani = v.UzmanlikAlani,
                        AktifMi = v.AktifMi,
                        BekleyenSayisi = vRandevular.Count(r => r.Durum == RandevuDurumu.Bekliyor),
                        OnayliSayisi = vRandevular.Count(r => r.Durum == RandevuDurumu.Onaylandi),
                        TamamlananSayisi = vRandevular.Count(r => r.Durum == RandevuDurumu.Tamamlandi),
                        Kazanc = vRandevular.Where(r => r.Durum == RandevuDurumu.Tamamlandi).Sum(r => r.Ucret)
                    };
                })
                .OrderByDescending(x => x.Kazanc)
                .ThenBy(x => x.AdSoyad)
                .ToList()
        };

        return View(model);
    }
}
