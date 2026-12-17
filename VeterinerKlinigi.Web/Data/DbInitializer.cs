using Microsoft.AspNetCore.Identity;
using VeterinerKlinigi.Web.Models.Entities;

namespace VeterinerKlinigi.Web.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var context = serviceProvider.GetRequiredService<AppDbContext>();

        // 1. Rolleri oluştur (Admin, Veteriner, Uye)
        string[] roller = [Roller.Admin, Roller.Veteriner, Roller.Uye];
        foreach (var rol in roller)
        {
            if (!await roleManager.RoleExistsAsync(rol))
            {
                await roleManager.CreateAsync(new IdentityRole(rol));
            }
        }

        // 2. Zorunlu Admin hesapları (ogrencinumarasi@sakarya.edu.tr / Şifre: sau)
        var adminler = new (string Email, string AdSoyad)[]
        {
            ("b241200043@sakarya.edu.tr", "Zehra Ebrar ERBAĞ"),
            ("b251200351@sakarya.edu.tr", "Mevlüde Nur SOĞUKOĞLU")
        };

        foreach (var (adminEmail, adSoyad) in adminler)
        {
            if (await userManager.FindByEmailAsync(adminEmail) != null) continue;

            var adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                AdSoyad = adSoyad,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(adminUser, "sau");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, Roller.Admin);
            }
        }

        // 3. Varsayılan klinik bilgisi
        if (!context.KlinikBilgileri.Any())
        {
            context.KlinikBilgileri.Add(new KlinikBilgi
            {
                KlinikAdi = "PatiDost Veteriner Kliniği",
                Adres = "Serdivan, Sakarya",
                Telefon = "0264 000 00 00",
                CalismaGunleri = "Pazartesi - Cumartesi",
                AcilisSaati = new TimeSpan(9, 0, 0),
                KapanisSaati = new TimeSpan(18, 0, 0)
            });
            await context.SaveChangesAsync();
        }

        // 4. Örnek temel hizmetler (2026 güncel tarife aralıklarına uygun)
        if (!context.Hizmetler.Any())
        {
            context.Hizmetler.AddRange(
                new Hizmet { Ad = "Genel Muayene", Aciklama = "Kapsamlı fiziksel kontrol ve muayene", SureDakika = 30, Ucret = 1500m },
                new Hizmet { Ad = "Kontrol Muayenesi", Aciklama = "İlk muayene sonrası takip ve değerlendirme", SureDakika = 20, Ucret = 900m },
                new Hizmet { Ad = "Aşı Uygulaması", Aciklama = "Kuduz, karma ve rutin koruyucu aşılar", SureDakika = 20, Ucret = 1450m },
                new Hizmet { Ad = "İç / Dış Parazit Uygulaması", Aciklama = "Kilo ve türe uygun koruyucu parazit tedavisi", SureDakika = 15, Ucret = 750m },
                new Hizmet { Ad = "Diş Temizliği", Aciklama = "Anestezi altında ultrasonik diş taşı temizliği", SureDakika = 45, Ucret = 5200m },
                new Hizmet { Ad = "Kısırlaştırma", Aciklama = "Cerrahi kısırlaştırma operasyonu ve ön kontrol", SureDakika = 90, Ucret = 6500m },
                new Hizmet { Ad = "Tıraş ve Bakım", Aciklama = "Tüy kesimi, tırnak ve kulak bakımı", SureDakika = 60, Ucret = 1500m }
            );
            await context.SaveChangesAsync();
        }

        // 5. Örnek veteriner hekimler, hizmet eşleşmeleri ve çalışma saatleri
        if (!context.Veterinerler.Any())
        {
            var tumHizmetler = context.Hizmetler.ToList();

            var ornekHekimler = new (string Email, string AdSoyad, string Uzmanlik, string Telefon, string[] HizmetAdlari, DayOfWeek[] Gunler)[]
            {
                (
                    "ahmet@patidost.com",
                    "Dr. Ahmet Turan",
                    "Küçük Hayvan & İç Hastalıkları",
                    "0555 111 22 33",
                    ["Genel Muayene", "Kontrol Muayenesi", "Aşı Uygulaması", "İç / Dış Parazit Uygulaması", "Tıraş ve Bakım"],
                    [DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday]
                ),
                (
                    "cansu@patidost.com",
                    "Dr. Cansu Şaşmaz",
                    "Cerrahi & Ağız Sağlığı",
                    "0555 444 55 66",
                    ["Genel Muayene", "Diş Temizliği", "Kısırlaştırma"],
                    [DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday]
                )
            };

            foreach (var h in ornekHekimler)
            {
                var vetUser = await userManager.FindByEmailAsync(h.Email);
                if (vetUser == null)
                {
                    vetUser = new ApplicationUser
                    {
                        UserName = h.Email,
                        Email = h.Email,
                        AdSoyad = h.AdSoyad,
                        PhoneNumber = h.Telefon,
                        EmailConfirmed = true
                    };

                    var res = await userManager.CreateAsync(vetUser, "sau");
                    if (!res.Succeeded) continue;

                    await userManager.AddToRoleAsync(vetUser, Roller.Veteriner);
                }

                var veteriner = new Veteriner
                {
                    ApplicationUserId = vetUser.Id,
                    AdSoyad = h.AdSoyad,
                    UzmanlikAlani = h.Uzmanlik,
                    Telefon = h.Telefon,
                    AktifMi = true
                };

                foreach (var hizmetAd in h.HizmetAdlari)
                {
                    var hizmet = tumHizmetler.FirstOrDefault(x => x.Ad == hizmetAd);
                    if (hizmet != null)
                    {
                        veteriner.VeterinerHizmetler.Add(new VeterinerHizmet { HizmetId = hizmet.Id });
                    }
                }

                foreach (var gun in h.Gunler)
                {
                    veteriner.CalismaSaatleri.Add(new CalismaSaati
                    {
                        Gun = gun,
                        BaslangicSaati = new TimeSpan(9, 0, 0),
                        BitisSaati = new TimeSpan(18, 0, 0),
                        MusaitMi = true
                    });
                }

                context.Veterinerler.Add(veteriner);
            }

            await context.SaveChangesAsync();
        }
    }
}
