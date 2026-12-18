using System.Globalization;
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
    private static readonly CultureInfo TrCulture = new("tr-TR");
    private readonly AppDbContext _context;

    public HekimPanelController(AppDbContext context)
    {
        _context = context;
    }

    private string? MevcutKullaniciId() => User.FindFirstValue(ClaimTypes.NameIdentifier);

    private bool AdminMi() => User.IsInRole(Roller.Admin);

    private bool YetkiliMi(Randevu randevu)
    {
        if (AdminMi())
            return true;

        var userId = MevcutKullaniciId();
        return !string.IsNullOrEmpty(userId) && randevu.Veteriner?.ApplicationUserId == userId;
    }

    private bool TibbiKayitYetkiliMi(Randevu randevu)
    {
        var userId = MevcutKullaniciId();
        return !string.IsNullOrEmpty(userId) && randevu.Veteriner?.ApplicationUserId == userId;
    }

    private static bool TrIcerir(string? kaynak, string aranan) =>
        !string.IsNullOrEmpty(kaynak) &&
        TrCulture.CompareInfo.IndexOf(kaynak, aranan, CompareOptions.IgnoreCase) >= 0;

    private IActionResult DonusYonlendir(string? returnUrl)
    {
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);

        return RedirectToAction(nameof(Index));
    }

    private async Task<Veteriner?> MevcutHekimProfiliGetirAsync()
    {
        var userId = MevcutKullaniciId();
        if (string.IsNullOrEmpty(userId))
            return null;

        return await _context.Veterinerler
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.ApplicationUserId == userId);
    }

    // GET: /HekimPanel
    public async Task<IActionResult> Index(
        RandevuDurumu? durum = null,
        DateTime? baslangic = null,
        DateTime? bitis = null,
        string? arama = null,
        bool sadeceBugun = false)
    {
        var adminMi = AdminMi();
        var userId = MevcutKullaniciId();
        var bugun = DateTime.Today;
        var hekimProfil = adminMi ? null : await MevcutHekimProfiliGetirAsync();

        var sorgu = _context.Randevular
            .Include(r => r.EvcilHayvan)
                .ThenInclude(e => e!.Sahip)
            .Include(r => r.Veteriner)
            .Include(r => r.Hizmet)
            .AsNoTracking()
            .AsQueryable();

        if (!adminMi)
        {
            sorgu = sorgu.Where(r => r.Veteriner != null && r.Veteriner.ApplicationUserId == userId);
        }

        var tumKapsamRandevular = await sorgu
            .OrderByDescending(r => r.RandevuTarihi)
            .ThenBy(r => r.BaslangicSaati)
            .ToListAsync();

        // Canlı bugünkü ajanda
        var bugunkuRandevular = tumKapsamRandevular
            .Where(r => r.RandevuTarihi.Date == bugun)
            .OrderBy(r => r.BaslangicSaati)
            .Select(r => new HekimAjandaSatirViewModel
            {
                RandevuId = r.Id,
                EvcilHayvanId = r.EvcilHayvanId,
                BaslangicSaati = r.BaslangicSaati,
                BitisSaati = r.BitisSaati,
                HayvanAdi = r.EvcilHayvan?.Ad ?? "-",
                HayvanTuru = r.EvcilHayvan?.Tur ?? "-",
                SahipAdi = r.EvcilHayvan?.Sahip?.AdSoyad ?? r.EvcilHayvan?.Sahip?.Email ?? "-",
                HizmetAdi = r.Hizmet?.Ad ?? "-",
                HekimAdi = r.Veteriner?.AdSoyad ?? "-",
                Durum = r.Durum,
                Ucret = r.Ucret
            })
            .ToList();

        // Kendi hastalarının (Admin için tüm hastaların) yaklaşan / gecikmiş aşı tekrarları
        var asiLimit = bugun.AddDays(30);
        List<AsiKaydi> tumYaklasanAsilar;

        if (adminMi)
        {
            tumYaklasanAsilar = await _context.AsiKayitlari
                .Include(a => a.EvcilHayvan)
                    .ThenInclude(e => e!.Sahip)
                .AsNoTracking()
                .Where(a => a.SonrakiDozTarihi.HasValue && a.SonrakiDozTarihi.Value.Date <= asiLimit)
                .OrderBy(a => a.SonrakiDozTarihi)
                .ToListAsync();
        }
        else
        {
            var hastaIds = tumKapsamRandevular.Select(r => r.EvcilHayvanId).Distinct().ToList();
            tumYaklasanAsilar = hastaIds.Count == 0
                ? new List<AsiKaydi>()
                : await _context.AsiKayitlari
                    .Include(a => a.EvcilHayvan)
                        .ThenInclude(e => e!.Sahip)
                    .AsNoTracking()
                    .Where(a => hastaIds.Contains(a.EvcilHayvanId) &&
                                a.SonrakiDozTarihi.HasValue &&
                                a.SonrakiDozTarihi.Value.Date <= asiLimit)
                    .OrderBy(a => a.SonrakiDozTarihi)
                    .ToListAsync();
        }

        var yaklasanAsiSatirlari = tumYaklasanAsilar
            .Take(10)
            .Select(a =>
            {
                var tarih = a.SonrakiDozTarihi!.Value.Date;
                var sahip = a.EvcilHayvan?.Sahip;
                var iletisim = !string.IsNullOrWhiteSpace(sahip?.PhoneNumber)
                    ? sahip.PhoneNumber!
                    : (sahip?.Email ?? "-");

                return new HekimYaklasanAsiViewModel
                {
                    EvcilHayvanId = a.EvcilHayvanId,
                    HayvanAdi = a.EvcilHayvan?.Ad ?? "-",
                    HayvanTuru = a.EvcilHayvan?.Tur ?? "-",
                    SahipAdi = sahip?.AdSoyad ?? sahip?.Email ?? "-",
                    SahipIletisim = iletisim,
                    AsiAdi = a.AsiAdi,
                    SonrakiDozTarihi = tarih,
                    KalanGun = (tarih - bugun).Days
                };
            })
            .ToList();

        // Tablo filtreleri
        IEnumerable<Randevu> filtrelenen = tumKapsamRandevular;

        if (sadeceBugun)
            filtrelenen = filtrelenen.Where(r => r.RandevuTarihi.Date == bugun);

        if (durum.HasValue)
            filtrelenen = filtrelenen.Where(r => r.Durum == durum.Value);

        if (baslangic.HasValue)
            filtrelenen = filtrelenen.Where(r => r.RandevuTarihi.Date >= baslangic.Value.Date);

        if (bitis.HasValue)
            filtrelenen = filtrelenen.Where(r => r.RandevuTarihi.Date <= bitis.Value.Date);

        var aramaTemiz = arama?.Trim();
        if (!string.IsNullOrEmpty(aramaTemiz))
        {
            filtrelenen = filtrelenen.Where(r =>
                TrIcerir(r.EvcilHayvan?.Ad, aramaTemiz) ||
                TrIcerir(r.EvcilHayvan?.Tur, aramaTemiz) ||
                TrIcerir(r.EvcilHayvan?.Irk, aramaTemiz) ||
                TrIcerir(r.EvcilHayvan?.Sahip?.AdSoyad, aramaTemiz) ||
                TrIcerir(r.EvcilHayvan?.Sahip?.Email, aramaTemiz) ||
                TrIcerir(r.Hizmet?.Ad, aramaTemiz) ||
                TrIcerir(r.Veteriner?.AdSoyad, aramaTemiz));
        }

        var model = new HekimPanelIndexViewModel
        {
            AdminMi = adminMi,
            HekimProfiliVarMi = adminMi || hekimProfil != null,
            HekimAdi = hekimProfil?.AdSoyad ?? string.Empty,
            UzmanlikAlani = hekimProfil?.UzmanlikAlani ?? string.Empty,

            SeciliDurum = durum,
            SadeceBugun = sadeceBugun,
            Baslangic = baslangic,
            Bitis = bitis,
            Arama = aramaTemiz,

            BugunkuRandevuSayisi = bugunkuRandevular.Count,
            BekleyenSayisi = tumKapsamRandevular.Count(r => r.Durum == RandevuDurumu.Bekliyor),
            OnayliSayisi = tumKapsamRandevular.Count(r => r.Durum == RandevuDurumu.Onaylandi),
            TamamlananSayisi = tumKapsamRandevular.Count(r => r.Durum == RandevuDurumu.Tamamlandi),
            ToplamYaklasanAsiSayisi = tumYaklasanAsilar.Count,
            GecikmisAsiSayisi = tumYaklasanAsilar.Count(a => a.SonrakiDozTarihi!.Value.Date < bugun),

            BugunkuRandevular = bugunkuRandevular,
            YaklasanAsilar = yaklasanAsiSatirlari,
            Randevular = filtrelenen.ToList()
        };

        return View(model);
    }

    // POST: /HekimPanel/Onayla/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Onayla(int id, string? returnUrl = null)
    {
        var randevu = await _context.Randevular
            .Include(r => r.Veteriner)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (randevu == null || !YetkiliMi(randevu))
            return NotFound();

        if (randevu.Durum != RandevuDurumu.Bekliyor)
        {
            TempData["Hata"] = "Yalnızca 'Bekliyor' durumundaki randevular onaylanabilir.";
            return DonusYonlendir(returnUrl);
        }

        randevu.Durum = RandevuDurumu.Onaylandi;
        await _context.SaveChangesAsync();

        TempData["Basari"] = "Randevu onaylandı.";
        return DonusYonlendir(returnUrl);
    }

    // POST: /HekimPanel/Reddet/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reddet(int id, string? returnUrl = null)
    {
        var randevu = await _context.Randevular
            .Include(r => r.Veteriner)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (randevu == null || !YetkiliMi(randevu))
            return NotFound();

        if (randevu.Durum != RandevuDurumu.Bekliyor)
        {
            TempData["Hata"] = "Yalnızca 'Bekliyor' durumundaki randevular reddedilebilir.";
            return DonusYonlendir(returnUrl);
        }

        randevu.Durum = RandevuDurumu.Reddedildi;
        await _context.SaveChangesAsync();

        TempData["Basari"] = "Randevu reddedildi.";
        return DonusYonlendir(returnUrl);
    }

    // GET: /HekimPanel/Hastalarim
    public async Task<IActionResult> Hastalarim(string? arama = null)
    {
        var adminMi = AdminMi();
        var userId = MevcutKullaniciId();
        var hekimProfil = adminMi ? null : await MevcutHekimProfiliGetirAsync();
        var bugun = DateTime.Today;

        var sorgu = _context.Randevular
            .Include(r => r.EvcilHayvan)
                .ThenInclude(e => e!.Sahip)
            .Include(r => r.EvcilHayvan)
                .ThenInclude(e => e!.AsiKayitlari)
            .Include(r => r.Veteriner)
            .AsNoTracking()
            .AsQueryable();

        if (!adminMi)
        {
            sorgu = sorgu.Where(r => r.Veteriner != null && r.Veteriner.ApplicationUserId == userId);
        }

        var randevular = await sorgu.ToListAsync();

        var satirlar = randevular
            .Where(r => r.EvcilHayvan != null)
            .GroupBy(r => r.EvcilHayvanId)
            .Select(grp =>
            {
                var hayvan = grp.First().EvcilHayvan!;
                var sahip = hayvan.Sahip;
                var sonrakiDozlar = hayvan.AsiKayitlari
                    .Where(a => a.SonrakiDozTarihi.HasValue)
                    .Select(a => a.SonrakiDozTarihi!.Value.Date)
                    .OrderBy(d => d)
                    .ToList();

                var enYakinAsi = sonrakiDozlar.FirstOrDefault(d => d < bugun);
                if (enYakinAsi == default)
                    enYakinAsi = sonrakiDozlar.FirstOrDefault(d => d >= bugun);

                return new HekimHastaSatirViewModel
                {
                    EvcilHayvanId = hayvan.Id,
                    Ad = hayvan.Ad,
                    Tur = hayvan.Tur,
                    Irk = hayvan.Irk,
                    DogumTarihi = hayvan.DogumTarihi,
                    Kilo = hayvan.Kilo,
                    SahipAdi = sahip?.AdSoyad ?? sahip?.Email ?? "-",
                    SahipIletisim = !string.IsNullOrWhiteSpace(sahip?.PhoneNumber)
                        ? sahip.PhoneNumber!
                        : (sahip?.Email ?? "-"),
                    RandevuSayisi = grp.Count(),
                    SonZiyaretTarihi = grp.Max(r => r.RandevuTarihi),
                    AsiSayisi = hayvan.AsiKayitlari.Count,
                    EnYakinAsiTarihi = enYakinAsi == default ? null : enYakinAsi,
                    GecikmisAsiVarMi = sonrakiDozlar.Any(d => d < bugun)
                };
            });

        var aramaTemiz = arama?.Trim();
        if (!string.IsNullOrEmpty(aramaTemiz))
        {
            satirlar = satirlar.Where(s =>
                TrIcerir(s.Ad, aramaTemiz) ||
                TrIcerir(s.Tur, aramaTemiz) ||
                TrIcerir(s.Irk, aramaTemiz) ||
                TrIcerir(s.SahipAdi, aramaTemiz) ||
                TrIcerir(s.SahipIletisim, aramaTemiz));
        }

        return View(new HekimHastalarimViewModel
        {
            AdminMi = adminMi,
            HekimProfiliVarMi = adminMi || hekimProfil != null,
            Arama = aramaTemiz,
            Hastalar = satirlar
                .OrderByDescending(s => s.GecikmisAsiVarMi)
                .ThenByDescending(s => s.SonZiyaretTarihi)
                .ThenBy(s => s.Ad)
                .ToList()
        });
    }

    // GET: /HekimPanel/HastaKarti/5
    public async Task<IActionResult> HastaKarti(int? id)
    {
        if (id == null)
            return NotFound();

        var adminMi = AdminMi();
        var userId = MevcutKullaniciId();

        if (!adminMi)
        {
            var yetkiVar = await _context.Randevular.AnyAsync(r =>
                r.EvcilHayvanId == id.Value &&
                r.Veteriner != null &&
                r.Veteriner.ApplicationUserId == userId);

            if (!yetkiVar)
                return NotFound();
        }

        var hayvan = await _context.EvcilHayvanlar
            .Include(e => e.Sahip)
            .Include(e => e.AsiKayitlari)
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id.Value);

        if (hayvan == null)
            return NotFound();

        var randevular = await _context.Randevular
            .Include(r => r.Hizmet)
            .Include(r => r.Veteriner)
            .AsNoTracking()
            .Where(r => r.EvcilHayvanId == id.Value)
            .OrderByDescending(r => r.RandevuTarihi)
            .ThenByDescending(r => r.BaslangicSaati)
            .ToListAsync();

        var satirlar = randevular
            .Select(r => new HekimHastaRandevuSatirViewModel
            {
                Randevu = r,
                MuayeneDuzenleyebilirMi = !string.IsNullOrEmpty(userId) && r.Veteriner?.ApplicationUserId == userId
            })
            .ToList();

        var sonDuzenlenebilir = satirlar
            .FirstOrDefault(s => s.MuayeneDuzenleyebilirMi &&
                (s.Randevu.Durum == RandevuDurumu.Onaylandi || s.Randevu.Durum == RandevuDurumu.Tamamlandi))
            ?.Randevu.Id;

        return View(new HekimHastaKartiViewModel
        {
            AdminMi = adminMi,
            Hayvan = hayvan,
            AsiKayitlari = hayvan.AsiKayitlari
                .OrderByDescending(a => a.YapildigiTarih)
                .ToList(),
            Randevular = satirlar,
            DuzenlenebilirSonRandevuId = sonDuzenlenebilir
        });
    }

    // GET: /HekimPanel/CalismaBilgilerim
    public async Task<IActionResult> CalismaBilgilerim()
    {
        var model = await CalismaBilgileriModeliniYukleAsync();
        return View(model);
    }

    // POST: /HekimPanel/ProfilGuncelle
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ProfilGuncelle([Bind("Telefon,Biyografi")] HekimCalismaProfilFormViewModel formModel)
    {
        var userId = MevcutKullaniciId();
        var mevcut = await _context.Veterinerler
            .FirstOrDefaultAsync(v => v.ApplicationUserId == userId);

        if (mevcut == null)
        {
            TempData["Hata"] = "Hesabınıza bağlı bir veteriner hekim profili bulunamadı.";
            return RedirectToAction(nameof(CalismaBilgilerim));
        }

        if (!ModelState.IsValid)
        {
            var viewModel = await CalismaBilgileriModeliniYukleAsync();
            viewModel.ProfilForm = formModel;
            return View(nameof(CalismaBilgilerim), viewModel);
        }

        mevcut.Telefon = string.IsNullOrWhiteSpace(formModel.Telefon) ? null : formModel.Telefon.Trim();
        mevcut.Biyografi = string.IsNullOrWhiteSpace(formModel.Biyografi) ? null : formModel.Biyografi.Trim();

        await _context.SaveChangesAsync();

        TempData["Basari"] = "İletişim ve biyografi bilgileriniz güncellendi.";
        return RedirectToAction(nameof(CalismaBilgilerim));
    }

    private async Task<HekimCalismaBilgilerimViewModel> CalismaBilgileriModeliniYukleAsync()
    {
        var adminMi = AdminMi();
        var userId = MevcutKullaniciId();

        var hekim = string.IsNullOrEmpty(userId)
            ? null
            : await _context.Veterinerler
                .Include(v => v.CalismaSaatleri)
                .Include(v => v.VeterinerHizmetler)
                    .ThenInclude(vh => vh.Hizmet)
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.ApplicationUserId == userId);

        if (hekim == null)
        {
            return new HekimCalismaBilgilerimViewModel { AdminMi = adminMi };
        }

        return new HekimCalismaBilgilerimViewModel
        {
            AdminMi = adminMi,
            Hekim = hekim,
            CalismaSaatleri = hekim.CalismaSaatleri
                .OrderBy(c => HekimGunHelper.GunSirasi(c.Gun))
                .ThenBy(c => c.BaslangicSaati)
                .ToList(),
            VerilenHizmetler = hekim.VeterinerHizmetler
                .Where(vh => vh.Hizmet != null)
                .Select(vh => vh.Hizmet!)
                .OrderBy(h => h.Ad)
                .ToList(),
            ProfilForm = new HekimCalismaProfilFormViewModel
            {
                Telefon = hekim.Telefon,
                Biyografi = hekim.Biyografi
            }
        };
    }

    private async Task MuayeneBaglaminiDoldurAsync(MuayeneViewModel model, Randevu randevu)
    {
        model.EvcilHayvanAdi = randevu.EvcilHayvan?.Ad ?? "-";
        model.EvcilHayvanTurIrk = $"{randevu.EvcilHayvan?.Tur} / {randevu.EvcilHayvan?.Irk}";
        model.DogumTarihi = randevu.EvcilHayvan?.DogumTarihi;
        model.Kilo = randevu.EvcilHayvan?.Kilo;
        model.FotografYolu = randevu.EvcilHayvan?.FotografYolu;
        model.SahipAdSoyad = randevu.EvcilHayvan?.Sahip?.AdSoyad ?? "-";
        model.SahipTelefon = randevu.EvcilHayvan?.Sahip?.PhoneNumber;
        model.SahipEmail = randevu.EvcilHayvan?.Sahip?.Email;
        model.HizmetAdi = randevu.Hizmet?.Ad ?? "-";
        model.VeterinerAdi = randevu.Veteriner?.AdSoyad ?? "-";
        model.RandevuTarihi = randevu.RandevuTarihi;
        model.BaslangicSaati = randevu.BaslangicSaati;
        model.Durum = randevu.Durum;
        model.MevcutAsilar = randevu.EvcilHayvan?.AsiKayitlari
            .OrderByDescending(a => a.YapildigiTarih)
            .ToList() ?? new List<AsiKaydi>();
        model.OncekiRandevular = await _context.Randevular
            .Include(r => r.Hizmet)
            .Include(r => r.Veteriner)
            .AsNoTracking()
            .Where(r => r.EvcilHayvanId == randevu.EvcilHayvanId &&
                        r.Id != randevu.Id &&
                        !string.IsNullOrWhiteSpace(r.MuayeneNotu))
            .OrderByDescending(r => r.RandevuTarihi)
            .ThenByDescending(r => r.BaslangicSaati)
            .Take(6)
            .ToListAsync();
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

        if (randevu == null)
            return NotFound();

        if (!TibbiKayitYetkiliMi(randevu))
        {
            if (AdminMi())
            {
                TempData["Hata"] = "Muayene notu ve aşı kayıtları yalnızca ilgili veteriner hekim tarafından düzenlenebilir.";
                return RedirectToAction(nameof(HastaKarti), new { id = randevu.EvcilHayvanId });
            }
            return NotFound();
        }

        var model = new MuayeneViewModel
        {
            RandevuId = randevu.Id,
            EvcilHayvanId = randevu.EvcilHayvanId,
            MuayeneNotu = randevu.MuayeneNotu ?? string.Empty
        };

        await MuayeneBaglaminiDoldurAsync(model, randevu);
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

        if (randevu == null)
            return NotFound();

        if (!TibbiKayitYetkiliMi(randevu))
            return AdminMi() ? Forbid() : NotFound();

        if (!ModelState.IsValid)
        {
            await MuayeneBaglaminiDoldurAsync(model, randevu);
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

        if (randevu == null || asi == null || asi.EvcilHayvanId != randevu.EvcilHayvanId)
            return NotFound();

        if (!TibbiKayitYetkiliMi(randevu))
            return AdminMi() ? Forbid() : NotFound();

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

        if (randevu == null || mevcut == null || mevcut.EvcilHayvanId != randevu.EvcilHayvanId)
            return NotFound();

        if (!TibbiKayitYetkiliMi(randevu))
            return AdminMi() ? Forbid() : NotFound();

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

        if (randevu == null || asi == null || asi.EvcilHayvanId != randevu.EvcilHayvanId)
            return NotFound();

        if (!TibbiKayitYetkiliMi(randevu))
            return AdminMi() ? Forbid() : NotFound();

        _context.AsiKayitlari.Remove(asi);
        await _context.SaveChangesAsync();

        TempData["Basari"] = "Aşı kaydı silindi.";
        return RedirectToAction(nameof(Muayene), new { id = randevuId });
    }
}