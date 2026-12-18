using System.Globalization;
using System.Text;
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
    private static readonly CultureInfo TrCulture = new("tr-TR");
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public AdminPanelController(AppDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // GET: /AdminPanel
    public async Task<IActionResult> Index(
        string? donem = "son12ay",
        DateTime? baslangic = null,
        DateTime? bitis = null)
    {
        var bugun = DateTime.Today;
        var (seciliDonem, donemEtiketi, donemBas, donemBit) = DonemAraliginiHesapla(bugun, donem, baslangic, bitis);

        var uyeler = await _userManager.GetUsersInRoleAsync(Roller.Uye);
        var hekimler = await _context.Veterinerler.AsNoTracking().ToListAsync();
        var hizmetler = await _context.Hizmetler.AsNoTracking().ToListAsync();

        var tumRandevular = await _context.Randevular
            .Include(r => r.Hizmet)
            .Include(r => r.Veteriner)
            .Include(r => r.EvcilHayvan)
                .ThenInclude(e => e!.Sahip)
            .AsNoTracking()
            .ToListAsync();

        var tumGiderler = await _context.Giderler
            .AsNoTracking()
            .ToListAsync();

        var donemRandevular = tumRandevular
            .Where(r =>
                (!donemBas.HasValue || r.RandevuTarihi.Date >= donemBas.Value) &&
                (!donemBit.HasValue || r.RandevuTarihi.Date <= donemBit.Value))
            .ToList();

        var donemGiderler = tumGiderler
            .Where(g =>
                (!donemBas.HasValue || g.Tarih.Date >= donemBas.Value) &&
                (!donemBit.HasValue || g.Tarih.Date <= donemBit.Value))
            .ToList();

        // Canlı: Bugünkü randevular (seçili dönemden bağımsız)
        var bugunkuRandevular = tumRandevular
            .Where(r => r.RandevuTarihi.Date == bugun)
            .OrderBy(r => r.BaslangicSaati)
            .Select(r => new BugunkuRandevuSatirViewModel
            {
                RandevuId = r.Id,
                BaslangicSaati = r.BaslangicSaati,
                BitisSaati = r.BitisSaati,
                HayvanAdi = r.EvcilHayvan?.Ad ?? "-",
                SahipAdi = r.EvcilHayvan?.Sahip?.AdSoyad ?? r.EvcilHayvan?.Sahip?.Email ?? "-",
                HizmetAdi = r.Hizmet?.Ad ?? "-",
                HekimAdi = r.Veteriner?.AdSoyad ?? "-",
                Durum = r.Durum,
                Ucret = r.Ucret
            })
            .ToList();

        // Canlı: Yaklaşan (30 gün) ve gecikmiş aşı tekrarları
        var asiLimitTarihi = bugun.AddDays(30);
        var tumYaklasanAsilar = await _context.AsiKayitlari
            .Include(a => a.EvcilHayvan)
                .ThenInclude(e => e!.Sahip)
            .AsNoTracking()
            .Where(a => a.SonrakiDozTarihi.HasValue && a.SonrakiDozTarihi.Value.Date <= asiLimitTarihi)
            .OrderBy(a => a.SonrakiDozTarihi)
            .ToListAsync();

        var yaklasanAsiSatirlari = tumYaklasanAsilar
            .Take(15)
            .Select(a =>
            {
                var tarih = a.SonrakiDozTarihi!.Value.Date;
                var sahip = a.EvcilHayvan?.Sahip;
                var iletisim = !string.IsNullOrWhiteSpace(sahip?.PhoneNumber)
                    ? sahip.PhoneNumber!
                    : (sahip?.Email ?? "-");

                return new YaklasanAsiSatirViewModel
                {
                    HayvanAdi = a.EvcilHayvan?.Ad ?? "-",
                    HayvanTuru = a.EvcilHayvan?.Tur ?? "-",
                    SahipId = a.EvcilHayvan?.SahipId ?? string.Empty,
                    SahipAdi = sahip?.AdSoyad ?? sahip?.Email ?? "-",
                    SahipIletisim = iletisim,
                    AsiAdi = a.AsiAdi,
                    SonrakiDozTarihi = tarih,
                    KalanGun = (tarih - bugun).Days
                };
            })
            .ToList();

        var aylikOzet = AylikFinansHesapla(bugun, donemBas, donemBit, donemRandevular, donemGiderler);

        var model = new AdminDashboardViewModel
        {
            SeciliDonem = seciliDonem,
            DonemEtiketi = donemEtiketi,
            BaslangicTarihi = donemBas,
            BitisTarihi = donemBit,

            ToplamMusteri = uyeler.Count,
            ToplamEvcilHayvan = await _context.EvcilHayvanlar.CountAsync(),
            AktifHekimSayisi = hekimler.Count(v => v.AktifMi),
            ToplamHekimSayisi = hekimler.Count,
            AktifHizmetSayisi = hizmetler.Count(h => h.AktifMi),
            ToplamHizmetSayisi = hizmetler.Count,

            ToplamRandevu = donemRandevular.Count,
            BekleyenRandevu = donemRandevular.Count(r => r.Durum == RandevuDurumu.Bekliyor),
            OnayliRandevu = donemRandevular.Count(r => r.Durum == RandevuDurumu.Onaylandi),
            TamamlananRandevu = donemRandevular.Count(r => r.Durum == RandevuDurumu.Tamamlandi),
            ReddedilenRandevu = donemRandevular.Count(r => r.Durum == RandevuDurumu.Reddedildi),
            IptalRandevu = donemRandevular.Count(r => r.Durum == RandevuDurumu.IptalEdildi),

            ToplamCiro = donemRandevular
                .Where(r => r.Durum == RandevuDurumu.Tamamlandi)
                .Sum(r => r.Ucret),
            BeklenenCiro = donemRandevular
                .Where(r => r.Durum == RandevuDurumu.Bekliyor || r.Durum == RandevuDurumu.Onaylandi)
                .Sum(r => r.Ucret),
            ToplamGider = donemGiderler.Sum(g => g.Tutar),

            ToplamYaklasanAsiSayisi = tumYaklasanAsilar.Count,
            GecikmisAsiSayisi = tumYaklasanAsilar.Count(a => a.SonrakiDozTarihi!.Value.Date < bugun),
            BugunkuRandevular = bugunkuRandevular,
            YaklasanAsilar = yaklasanAsiSatirlari,

            AylikOzet = aylikOzet,
            GiderKategorileri = donemGiderler
                .GroupBy(g => g.Kategori)
                .Select(grp => new GiderKategoriOzetViewModel
                {
                    Kategori = grp.Key,
                    Adet = grp.Count(),
                    ToplamTutar = grp.Sum(g => g.Tutar)
                })
                .OrderByDescending(x => x.ToplamTutar)
                .ToList(),

            HizmetRaporu = hizmetler
                .Select(h =>
                {
                    var hRandevular = donemRandevular.Where(r => r.HizmetId == h.Id).ToList();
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
                    var vRandevular = donemRandevular.Where(r => r.VeterinerId == v.Id).ToList();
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

    // GET: /AdminPanel/CsvIndir
    public async Task<IActionResult> CsvIndir(
        string? donem = "son12ay",
        DateTime? baslangic = null,
        DateTime? bitis = null)
    {
        var bugun = DateTime.Today;
        var (_, donemEtiketi, donemBas, donemBit) = DonemAraliginiHesapla(bugun, donem, baslangic, bitis);

        var randevular = await _context.Randevular
            .Include(r => r.Hizmet)
            .Include(r => r.Veteriner)
            .Include(r => r.EvcilHayvan)
            .AsNoTracking()
            .Where(r => r.Durum == RandevuDurumu.Tamamlandi)
            .ToListAsync();

        var giderler = await _context.Giderler
            .AsNoTracking()
            .ToListAsync();

        var seciliGelirler = randevular
            .Where(r =>
                (!donemBas.HasValue || r.RandevuTarihi.Date >= donemBas.Value) &&
                (!donemBit.HasValue || r.RandevuTarihi.Date <= donemBit.Value))
            .OrderBy(r => r.RandevuTarihi)
            .ThenBy(r => r.BaslangicSaati)
            .ToList();

        var seciliGiderler = giderler
            .Where(g =>
                (!donemBas.HasValue || g.Tarih.Date >= donemBas.Value) &&
                (!donemBit.HasValue || g.Tarih.Date <= donemBit.Value))
            .OrderBy(g => g.Tarih)
            .ToList();

        var toplamGelir = seciliGelirler.Sum(r => r.Ucret);
        var toplamGider = seciliGiderler.Sum(g => g.Tutar);
        var netDurum = toplamGelir - toplamGider;

        var aylikOzet = AylikFinansHesapla(bugun, donemBas, donemBit, seciliGelirler, seciliGiderler);

        var sb = new StringBuilder();
        sb.AppendLine($"\"Anka Veteriner Kliniği - Finans Raporu\";{CsvMetin(donemEtiketi)}");
        sb.AppendLine($"\"Oluşturulma Tarihi\";{DateTime.Now.ToString("dd.MM.yyyy HH:mm", TrCulture)}");
        sb.AppendLine($"\"Toplam Gelir (TL)\";{toplamGelir.ToString("F2", TrCulture)}");
        sb.AppendLine($"\"Toplam Gider (TL)\";{toplamGider.ToString("F2", TrCulture)}");
        sb.AppendLine($"\"Net Kâr / Zarar (TL)\";{netDurum.ToString("F2", TrCulture)}");
        sb.AppendLine();

        sb.AppendLine("\"AYLIK ÖZET\"");
        sb.AppendLine("\"Ay\";\"Gelir (TL)\";\"Gider (TL)\";\"Net (TL)\"");
        foreach (var ay in aylikOzet)
        {
            sb.AppendLine($"{CsvMetin(ay.Etiket)};{ay.Gelir.ToString("F2", TrCulture)};{ay.Gider.ToString("F2", TrCulture)};{ay.Net.ToString("F2", TrCulture)}");
        }
        sb.AppendLine();

        sb.AppendLine("\"HAREKET DETAYLARI\"");
        sb.AppendLine("\"Tür\";\"Tarih\";\"Kategori / Hizmet\";\"Başlık / Detay\";\"Tutar (TL)\"");

        foreach (var r in seciliGelirler)
        {
            var detay = $"{r.EvcilHayvan?.Ad ?? "-"} / {r.Veteriner?.AdSoyad ?? "-"}";
            sb.AppendLine($"\"Gelir\";{r.RandevuTarihi.ToString("dd.MM.yyyy", TrCulture)};{CsvMetin(r.Hizmet?.Ad)};{CsvMetin(detay)};{r.Ucret.ToString("F2", TrCulture)}");
        }

        foreach (var g in seciliGiderler)
        {
            var detay = string.IsNullOrWhiteSpace(g.Aciklama) ? g.Baslik : $"{g.Baslik} - {g.Aciklama}";
            sb.AppendLine($"\"Gider\";{g.Tarih.ToString("dd.MM.yyyy", TrCulture)};{CsvMetin(g.Kategori.GorunenAd())};{CsvMetin(detay)};{(-g.Tutar).ToString("F2", TrCulture)}");
        }

        var bytes = new UTF8Encoding(true).GetBytes(sb.ToString());
        var dosyaAdi = $"ankaveteriner-finans-raporu-{DateTime.Today:yyyy-MM-dd}.csv";
        return File(bytes, "text/csv; charset=utf-8", dosyaAdi);
    }

    private static (string SeciliDonem, string Etiket, DateTime? Baslangic, DateTime? Bitis) DonemAraliginiHesapla(
        DateTime bugun,
        string? donem,
        DateTime? baslangic,
        DateTime? bitis)
    {
        if (baslangic.HasValue || bitis.HasValue)
        {
            var b = baslangic?.Date;
            var s = bitis?.Date;
            if (b.HasValue && s.HasValue && b > s)
                (b, s) = (s, b);

            var etiket = $"{(b?.ToString("dd.MM.yyyy", TrCulture) ?? "Başlangıç")} - {(s?.ToString("dd.MM.yyyy", TrCulture) ?? "Bugün")}";
            return ("ozel", etiket, b, s);
        }

        var kod = string.IsNullOrWhiteSpace(donem) ? "son12ay" : donem.Trim().ToLowerInvariant();
        return kod switch
        {
            "buay" => ("buay", bugun.ToString("MMMM yyyy", TrCulture),
                new DateTime(bugun.Year, bugun.Month, 1),
                new DateTime(bugun.Year, bugun.Month, DateTime.DaysInMonth(bugun.Year, bugun.Month))),
            "son3ay" => ("son3ay", "Son 3 Ay",
                new DateTime(bugun.Year, bugun.Month, 1).AddMonths(-2),
                new DateTime(bugun.Year, bugun.Month, DateTime.DaysInMonth(bugun.Year, bugun.Month))),
            "buyil" => ("buyil", $"{bugun.Year} Yılı",
                new DateTime(bugun.Year, 1, 1),
                new DateTime(bugun.Year, 12, 31)),
            "tumu" => ("tumu", "Tüm Zamanlar", null, null),
            _ => ("son12ay", "Son 12 Ay",
                new DateTime(bugun.Year, bugun.Month, 1).AddMonths(-11),
                new DateTime(bugun.Year, bugun.Month, DateTime.DaysInMonth(bugun.Year, bugun.Month)))
        };
    }

    private static List<AylikFinansSatirViewModel> AylikFinansHesapla(
        DateTime bugun,
        DateTime? donemBas,
        DateTime? donemBit,
        List<Randevu> randevular,
        List<Gider> giderler)
    {
        var gelirGruplari = randevular
            .Where(r => r.Durum == RandevuDurumu.Tamamlandi)
            .GroupBy(r => (r.RandevuTarihi.Year, r.RandevuTarihi.Month))
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Ucret));

        var giderGruplari = giderler
            .GroupBy(g => (g.Tarih.Year, g.Tarih.Month))
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Tutar));

        DateTime basAy;
        DateTime bitAy;

        if (donemBas.HasValue && donemBit.HasValue)
        {
            basAy = new DateTime(donemBas.Value.Year, donemBas.Value.Month, 1);
            bitAy = new DateTime(donemBit.Value.Year, donemBit.Value.Month, 1);
        }
        else
        {
            var tumAylar = gelirGruplari.Keys.Concat(giderGruplari.Keys).ToList();
            if (tumAylar.Count > 0)
            {
                var ilk = tumAylar.OrderBy(k => k.Year).ThenBy(k => k.Month).First();
                var son = tumAylar.OrderByDescending(k => k.Year).ThenByDescending(k => k.Month).First();
                basAy = donemBas.HasValue
                    ? new DateTime(donemBas.Value.Year, donemBas.Value.Month, 1)
                    : new DateTime(ilk.Year, ilk.Month, 1);
                bitAy = donemBit.HasValue
                    ? new DateTime(donemBit.Value.Year, donemBit.Value.Month, 1)
                    : new DateTime(son.Year, son.Month, 1);
            }
            else
            {
                basAy = new DateTime(bugun.Year, bugun.Month, 1).AddMonths(-5);
                bitAy = new DateTime(bugun.Year, bugun.Month, 1);
            }
        }

        var liste = new List<AylikFinansSatirViewModel>();
        var cursor = basAy;
        while (cursor <= bitAy && liste.Count < 36)
        {
            var anahtar = (cursor.Year, cursor.Month);
            gelirGruplari.TryGetValue(anahtar, out var gelir);
            giderGruplari.TryGetValue(anahtar, out var gider);

            liste.Add(new AylikFinansSatirViewModel
            {
                Yil = cursor.Year,
                Ay = cursor.Month,
                Etiket = cursor.ToString("MMM yyyy", TrCulture),
                Gelir = gelir,
                Gider = gider
            });
            cursor = cursor.AddMonths(1);
        }

        return liste;
    }

    private static string CsvMetin(string? deger)
    {
        var metin = deger ?? string.Empty;
        if (metin.Length > 0 && (metin[0] == '=' || metin[0] == '+' || metin[0] == '-' || metin[0] == '@'))
            metin = "'" + metin;
        return "\"" + metin.Replace("\"", "\"\"") + "\"";
    }
}