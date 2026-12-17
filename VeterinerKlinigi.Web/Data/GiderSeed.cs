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
                    KaydedenEmail = "sistem@patidost.local",
                    OlusturulmaTarihi = tarih.AddHours(10)
                });
            }

            var ayAdi = ay.ToString("MMMM yyyy", new System.Globalization.CultureInfo("tr-TR"));

            Ekle(3, $"Kira ve Ortak Gider ({ayAdi})", GiderKategorisi.KiraVeFatura, 320m, "Aylık örnek klinik kira payı (demo ölçekli)");
            Ekle(8, $"Aşı ve İlaç Tedariği ({ayAdi})", GiderKategorisi.AsiVeIlac, 160m + ((11 - i) % 3) * 40m, "Karma, kuduz aşı ve antiparaziter stok alımı (demo ölçekli)");
            Ekle(12, $"Tıbbi Sarf Malzeme ({ayAdi})", GiderKategorisi.SarfMalzeme, 60m + (i % 4) * 20m, "Enjektör, eldiven, antiseptik ve sargı malzemeleri (demo ölçekli)");
            Ekle(15, $"Elektrik / Su / İnternet ({ayAdi})", GiderKategorisi.KiraVeFatura, 90m + (i % 3) * 20m, "Aylık abonelik faturaları (demo ölçekli)");

            if (i % 3 == 0)
            {
                Ekle(20, $"Cihaz Kalibrasyon ve Bakım ({ayAdi})", GiderKategorisi.CihazVeBakim, 180m, "Otoklav ve muayene ekipmanı periyodik kontrolü (demo ölçekli)");
            }
        }

        if (kayitlar.Count > 0)
        {
            context.Giderler.AddRange(kayitlar);
            await context.SaveChangesAsync();
        }
    }
}