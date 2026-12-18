using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Web.Models.Entities;

namespace VeterinerKlinigi.Web.Data;

public static class GiderSeed
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (await context.Giderler.AnyAsync())
            return;

        var bugun = DateTime.Today;
        var kayitlar = new List<Gider>();

        for (int i = 11; i >= 0; i--)
        {
            var ay = new DateTime(bugun.Year, bugun.Month, 1).AddMonths(-i);

            DateTime Tarih(int gun) => new(ay.Year, ay.Month, Math.Min(gun, DateTime.DaysInMonth(ay.Year, ay.Month)));

            void Ekle(int gun, string baslik, GiderKategorisi kategori, decimal tutar, string aciklama)
            {
                var tarih = Tarih(gun);
                if (tarih > bugun)
                    return;

                kayitlar.Add(new Gider
                {
                    Baslik = baslik,
                    Kategori = kategori,
                    Tutar = tutar,
                    Tarih = tarih,
                    Aciklama = aciklama,
                    KaydedenEmail = "sistem@ankaveteriner.local",
                    OlusturulmaTarihi = tarih.AddHours(10)
                });
            }

            var ayAdi = ay.ToString("MMMM yyyy", new System.Globalization.CultureInfo("tr-TR"));

            Ekle(3, $"Kira ve Ortak Gider ({ayAdi})", GiderKategorisi.KiraVeFatura, 1650m, "Aylık klinik kira payı");
            Ekle(8, $"Aşı ve İlaç Tedariği ({ayAdi})", GiderKategorisi.AsiVeIlac, 950m + ((11 - i) % 3) * 150m, "Karma, kuduz aşı ve antiparaziter stok alımı");
            Ekle(12, $"Tıbbi Sarf Malzeme ({ayAdi})", GiderKategorisi.SarfMalzeme, 420m + (i % 4) * 60m, "Enjektör, eldiven, antiseptik ve sargı malzemeleri");
            Ekle(15, $"Elektrik / Su / İnternet ({ayAdi})", GiderKategorisi.KiraVeFatura, 480m + (i % 3) * 50m, "Aylık abonelik faturaları");

            if (i % 3 == 0)
            {
                Ekle(20, $"Cihaz Kalibrasyon ve Bakım ({ayAdi})", GiderKategorisi.CihazVeBakim, 650m, "Otoklav ve muayene ekipmanı periyodik kontrolü");
            }
        }

        if (kayitlar.Count > 0)
        {
            context.Giderler.AddRange(kayitlar);
            await context.SaveChangesAsync();
        }
    }
}
