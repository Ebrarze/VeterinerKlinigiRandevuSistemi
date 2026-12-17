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

        // 5. Örnek veteriner hekimler, hizmet eşleşmeleri ve çalışma saatleri (tek tek kontrol edilir)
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

            if (context.Veterinerler.Any(v => v.ApplicationUserId == vetUser.Id))
                continue;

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

        // 6. Örnek üye, evcil hayvanlar, aşı kayıtları ve randevular (tek tek kontrol edilir)
        const string ornekUyeEmail = "uye@patidost.com";
        var ornekUye = await userManager.FindByEmailAsync(ornekUyeEmail);
        if (ornekUye == null)
        {
            ornekUye = new ApplicationUser
            {
                UserName = ornekUyeEmail,
                Email = ornekUyeEmail,
                AdSoyad = "Ayşe Demir",
                PhoneNumber = "0555 777 88 99",
                EmailConfirmed = true
            };

            var uyeRes = await userManager.CreateAsync(ornekUye, "sau");
            if (uyeRes.Succeeded)
            {
                await userManager.AddToRoleAsync(ornekUye, Roller.Uye);
            }
        }

        if (ornekUye != null && !context.EvcilHayvanlar.Any(e => e.SahipId == ornekUye.Id))
        {
            var pamuk = new EvcilHayvan
            {
                SahipId = ornekUye.Id,
                Ad = "Pamuk",
                Tur = "Kedi",
                Irk = "Tekir",
                DogumTarihi = DateTime.Today.AddYears(-2),
                Kilo = 4.2m
            };
            var karabas = new EvcilHayvan
            {
                SahipId = ornekUye.Id,
                Ad = "Karabaş",
                Tur = "Köpek",
                Irk = "Golden Retriever",
                DogumTarihi = DateTime.Today.AddYears(-3),
                Kilo = 26.5m
            };

            context.EvcilHayvanlar.AddRange(pamuk, karabas);
            await context.SaveChangesAsync();

            context.AsiKayitlari.AddRange(
                new AsiKaydi
                {
                    EvcilHayvanId = pamuk.Id,
                    AsiAdi = "Kuduz Aşısı",
                    YapildigiTarih = DateTime.Today.AddMonths(-11),
                    SonrakiDozTarihi = DateTime.Today.AddMonths(1),
                    Notlar = "Yıllık rutin doz"
                },
                new AsiKaydi
                {
                    EvcilHayvanId = pamuk.Id,
                    AsiAdi = "Karma Aşı",
                    YapildigiTarih = DateTime.Today.AddMonths(-6),
                    SonrakiDozTarihi = DateTime.Today.AddMonths(6),
                    Notlar = "Sorunsuz uygulandı"
                },
                new AsiKaydi
                {
                    EvcilHayvanId = karabas.Id,
                    AsiAdi = "Karma Aşı (Köpek)",
                    YapildigiTarih = DateTime.Today.AddMonths(-10),
                    SonrakiDozTarihi = DateTime.Today.AddMonths(2),
                    Notlar = "Genel durumu iyi"
                }
            );

            var ahmetVet = context.Veterinerler.FirstOrDefault(v => v.AdSoyad == "Dr. Ahmet Turan");
            var muayeneHizmet = tumHizmetler.FirstOrDefault(h => h.Ad == "Genel Muayene");
            var asiHizmet = tumHizmetler.FirstOrDefault(h => h.Ad == "Aşı Uygulaması");

            if (ahmetVet != null && muayeneHizmet != null && asiHizmet != null)
            {
                var yarin = DateTime.Today.AddDays(1);
                if (yarin.DayOfWeek == DayOfWeek.Sunday) yarin = yarin.AddDays(1);

                context.Randevular.AddRange(
                    new Randevu
                    {
                        EvcilHayvanId = pamuk.Id,
                        VeterinerId = ahmetVet.Id,
                        HizmetId = muayeneHizmet.Id,
                        RandevuTarihi = yarin,
                        BaslangicSaati = new TimeSpan(10, 0, 0),
                        BitisSaati = new TimeSpan(10, 0, 0).Add(TimeSpan.FromMinutes(muayeneHizmet.SureDakika)),
                        SureDakika = muayeneHizmet.SureDakika,
                        Ucret = muayeneHizmet.Ucret,
                        Durum = RandevuDurumu.Bekliyor
                    },
                    new Randevu
                    {
                        EvcilHayvanId = karabas.Id,
                        VeterinerId = ahmetVet.Id,
                        HizmetId = asiHizmet.Id,
                        RandevuTarihi = yarin,
                        BaslangicSaati = new TimeSpan(11, 0, 0),
                        BitisSaati = new TimeSpan(11, 0, 0).Add(TimeSpan.FromMinutes(asiHizmet.SureDakika)),
                        SureDakika = asiHizmet.SureDakika,
                        Ucret = asiHizmet.Ucret,
                        Durum = RandevuDurumu.Onaylandi
                    }
                );
            }

            await context.SaveChangesAsync();
        }
    }
}
