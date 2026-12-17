using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Web.Data;
using VeterinerKlinigi.Web.Models.Entities;
using VeterinerKlinigi.Web.Models.ViewModels;

namespace VeterinerKlinigi.Web.Controllers;

[Authorize(Roles = Roller.Admin)]
public class MusteriController : Controller
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public MusteriController(AppDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // GET: /Musteri
    public async Task<IActionResult> Index(string? arama = null)
    {
        var uyeler = await _userManager.GetUsersInRoleAsync(Roller.Uye);
        var uyeIds = uyeler.Select(u => u.Id).ToList();

        var hayvanlar = await _context.EvcilHayvanlar
            .AsNoTracking()
            .Where(e => uyeIds.Contains(e.SahipId))
            .ToListAsync();

        var randevular = await _context.Randevular
            .Include(r => r.EvcilHayvan)
            .AsNoTracking()
            .Where(r => r.EvcilHayvan != null && uyeIds.Contains(r.EvcilHayvan.SahipId))
            .ToListAsync();

        var satirlar = uyeler.Select(u =>
        {
            var uHayvanlar = hayvanlar.Where(h => h.SahipId == u.Id).ToList();
            var uRandevular = randevular.Where(r => r.EvcilHayvan?.SahipId == u.Id).ToList();

            return new MusteriSatirViewModel
            {
                UserId = u.Id,
                AdSoyad = u.AdSoyad,
                Email = u.Email ?? "-",
                Telefon = u.PhoneNumber,
                HayvanSayisi = uHayvanlar.Count,
                HayvanAdlari = uHayvanlar.Select(h => $"{h.Ad} ({h.Tur})").ToList(),
                ToplamRandevu = uRandevular.Count,
                TamamlananRandevu = uRandevular.Count(r => r.Durum == RandevuDurumu.Tamamlandi),
                ToplamHarcama = uRandevular
                    .Where(r => r.Durum == RandevuDurumu.Tamamlandi)
                    .Sum(r => r.Ucret),
                SonZiyaretTarihi = uRandevular
                    .OrderByDescending(r => r.RandevuTarihi)
                    .Select(r => (DateTime?)r.RandevuTarihi)
                    .FirstOrDefault()
            };
        });

        var aramaTemiz = arama?.Trim();
        if (!string.IsNullOrEmpty(aramaTemiz))
        {
            satirlar = satirlar.Where(s =>
                s.AdSoyad.Contains(aramaTemiz, StringComparison.OrdinalIgnoreCase) ||
                s.Email.Contains(aramaTemiz, StringComparison.OrdinalIgnoreCase) ||
                (s.Telefon != null && s.Telefon.Contains(aramaTemiz, StringComparison.OrdinalIgnoreCase)) ||
                s.HayvanAdlari.Any(h => h.Contains(aramaTemiz, StringComparison.OrdinalIgnoreCase)));
        }

        var liste = satirlar
            .OrderByDescending(s => s.ToplamHarcama)
            .ThenBy(s => s.AdSoyad)
            .ToList();

        return View(new MusteriIndexViewModel
        {
            Arama = aramaTemiz,
            Musteriler = liste,
            ToplamHayvan = liste.Sum(x => x.HayvanSayisi),
            ToplamHarcama = liste.Sum(x => x.ToplamHarcama)
        });
    }

    // GET: /Musteri/Detay/{id}
    public async Task<IActionResult> Detay(string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return NotFound();

        var musteri = await _userManager.FindByIdAsync(id);
        if (musteri == null)
            return NotFound();

        var hayvanlar = await _context.EvcilHayvanlar
            .AsNoTracking()
            .Where(e => e.SahipId == id)
            .OrderBy(e => e.Ad)
            .ToListAsync();

        var hayvanIds = hayvanlar.Select(h => h.Id).ToList();

        var asilar = await _context.AsiKayitlari
            .Include(a => a.EvcilHayvan)
            .AsNoTracking()
            .Where(a => hayvanIds.Contains(a.EvcilHayvanId))
            .OrderByDescending(a => a.YapildigiTarih)
            .ToListAsync();

        var randevular = await _context.Randevular
            .Include(r => r.EvcilHayvan)
            .Include(r => r.Hizmet)
            .Include(r => r.Veteriner)
            .AsNoTracking()
            .Where(r => hayvanIds.Contains(r.EvcilHayvanId))
            .OrderByDescending(r => r.RandevuTarihi)
            .ThenByDescending(r => r.BaslangicSaati)
            .ToListAsync();

        return View(new MusteriDetayViewModel
        {
            Musteri = musteri,
            Hayvanlar = hayvanlar,
            AsiKayitlari = asilar,
            Randevular = randevular,
            ToplamHarcama = randevular
                .Where(r => r.Durum == RandevuDurumu.Tamamlandi)
                .Sum(r => r.Ucret)
        });
    }
}