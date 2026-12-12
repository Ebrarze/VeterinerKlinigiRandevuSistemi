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

        // 4. Örnek temel hizmetler
        if (!context.Hizmetler.Any())
        {
            context.Hizmetler.AddRange(
                new Hizmet { Ad = "Genel Muayene", Aciklama = "Kapsamlı fiziksel kontrol ve muayene", SureDakika = 30, Ucret = 500m },
                new Hizmet { Ad = "Aşı Uygulaması", Aciklama = "Rutin koruyucu aşı uygulaması", SureDakika = 20, Ucret = 400m },
                new Hizmet { Ad = "Diş Temizliği", Aciklama = "Ultrasonik diş taşı temizliği", SureDakika = 45, Ucret = 1200m },
                new Hizmet { Ad = "Kısırlaştırma", Aciklama = "Cerrahi kısırlaştırma operasyonu", SureDakika = 90, Ucret = 3500m },
                new Hizmet { Ad = "Tıraş ve Bakım", Aciklama = "Tüy kesimi, tırnak ve kulak bakımı", SureDakika = 60, Ucret = 800m }
            );
            await context.SaveChangesAsync();
        }
    }
}
