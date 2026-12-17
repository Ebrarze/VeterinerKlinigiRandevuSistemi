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
            ),
            (
                "elif@patidost.com",
                "Dr. Elif Kaya",
                "Egzotik Hayvan & Dermatoloji",
                "0555 333 44 55",
                ["Genel Muayene", "Kontrol Muayenesi", "Aşı Uygulaması", "İç / Dış Parazit Uygulaması", "Tıraş ve Bakım"],
                [DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday]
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

        // 6. 1 yıllık gerçekçi müşteri, evcil hayvan, aşı ve randevu verileri (tek tek kontrol edilir)
        var ornekUyeler = new (string Email, string AdSoyad, string Telefon, (string Ad, string Tur, string Irk, int Yas, decimal Kilo)[] Hayvanlar)[]
        {
            ("uye@patidost.com", "Ayşe Demir", "0555 777 88 99", [
                ("Pamuk", "Kedi", "Tekir", 2, 4.2m),
                ("Karabaş", "Köpek", "Golden Retriever", 3, 26.5m)
            ]),
            ("mehmet@patidost.com", "Mehmet Kaya", "0555 222 33 44", [
                ("Tarçın", "Kedi", "British Shorthair", 4, 5.1m),
                ("Limon", "Kuş", "Muhabbet Kuşu", 1, 0.2m)
            ]),
            ("zeynep@patidost.com", "Zeynep Yılmaz", "0555 666 77 88", [
                ("Duman", "Kedi", "Scottish Fold", 3, 4.8m),
                ("Pati", "Köpek", "Poodle", 2, 7.4m)
            ]),
            ("emre@patidost.com", "Emre Aydın", "0555 888 99 00", [
                ("Boncuk", "Tavşan", "Hollanda Lop", 1, 1.8m),
                ("Rex", "Köpek", "Alman Kurdu", 5, 32.0m)
            ]),
            ("selin@patidost.com", "Selin Arslan", "0555 999 00 11", [
                ("Maviş", "Kedi", "Van Kedisi", 2, 3.9m)
            ])
        };

        var eklenenHayvanlar = new List<EvcilHayvan>();

        foreach (var u in ornekUyeler)
        {
            var uye = await userManager.FindByEmailAsync(u.Email);
            if (uye == null)
            {
                uye = new ApplicationUser
                {
                    UserName = u.Email,
                    Email = u.Email,
                    AdSoyad = u.AdSoyad,
                    PhoneNumber = u.Telefon,
                    EmailConfirmed = true
                };

                var uyeRes = await userManager.CreateAsync(uye, "sau");
                if (!uyeRes.Succeeded) continue;

                await userManager.AddToRoleAsync(uye, Roller.Uye);
            }

            if (!context.EvcilHayvanlar.Any(e => e.SahipId == uye.Id))
            {
                foreach (var h in u.Hayvanlar)
                {
                    var hayvan = new EvcilHayvan
                    {
                        SahipId = uye.Id,
                        Ad = h.Ad,
                        Tur = h.Tur,
                        Irk = h.Irk,
                        DogumTarihi = DateTime.Today.AddYears(-h.Yas),
                        Kilo = h.Kilo
                    };
                    context.EvcilHayvanlar.Add(hayvan);
                    eklenenHayvanlar.Add(hayvan);
                }
            }
        }

        if (eklenenHayvanlar.Any())
        {
            await context.SaveChangesAsync();

            // Aşı kayıtları ekle
            foreach (var hayvan in eklenenHayvanlar.Where(x => x.Tur is "Kedi" or "Köpek"))
            {
                context.AsiKayitlari.AddRange(
                    new AsiKaydi
                    {
                        EvcilHayvanId = hayvan.Id,
                        AsiAdi = "Kuduz Aşısı",
                        YapildigiTarih = DateTime.Today.AddMonths(-11),
                        SonrakiDozTarihi = DateTime.Today.AddMonths(1),
                        Notlar = "Yıllık rutin doz"
                    },
                    new AsiKaydi
                    {
                        EvcilHayvanId = hayvan.Id,
                        AsiAdi = hayvan.Tur == "Kedi" ? "Karma Aşı (Kedi)" : "Karma Aşı (Köpek)",
                        YapildigiTarih = DateTime.Today.AddMonths(-5),
                        SonrakiDozTarihi = DateTime.Today.AddMonths(7),
                        Notlar = "Genel durumu sağlıklı"
                    }
                );
            }

            var ahmetVet = context.Veterinerler.FirstOrDefault(v => v.AdSoyad == "Dr. Ahmet Turan");
            var cansuVet = context.Veterinerler.FirstOrDefault(v => v.AdSoyad == "Dr. Cansu Şaşmaz");
            var elifVet = context.Veterinerler.FirstOrDefault(v => v.AdSoyad == "Dr. Elif Kaya");

            var genelMuayene = tumHizmetler.FirstOrDefault(h => h.Ad == "Genel Muayene");
            var kontrolMuayene = tumHizmetler.FirstOrDefault(h => h.Ad == "Kontrol Muayenesi");
            var asiUygulama = tumHizmetler.FirstOrDefault(h => h.Ad == "Aşı Uygulaması");
            var parazit = tumHizmetler.FirstOrDefault(h => h.Ad == "İç / Dış Parazit Uygulaması");
            var disTemizligi = tumHizmetler.FirstOrDefault(h => h.Ad == "Diş Temizliği");
            var kisirlastirma = tumHizmetler.FirstOrDefault(h => h.Ad == "Kısırlaştırma");
            var tirasBakim = tumHizmetler.FirstOrDefault(h => h.Ad == "Tıraş ve Bakım");

            if (ahmetVet != null && cansuVet != null && elifVet != null &&
                genelMuayene != null && asiUygulama != null && disTemizligi != null && kisirlastirma != null && tirasBakim != null)
            {
                DateTime IsGunu(DateTime d) => d.DayOfWeek == DayOfWeek.Sunday ? d.AddDays(1) : d;

                void RandevuEkle(EvcilHayvan pet, Veteriner vet, Hizmet hiz, DateTime tarih, int saat, RandevuDurumu durum, string? not = null)
                {
                    var gun = IsGunu(tarih.Date);
                    var bas = new TimeSpan(saat, 0, 0);
                    context.Randevular.Add(new Randevu
                    {
                        EvcilHayvanId = pet.Id,
                        VeterinerId = vet.Id,
                        HizmetId = hiz.Id,
                        RandevuTarihi = gun,
                        BaslangicSaati = bas,
                        BitisSaati = bas.Add(TimeSpan.FromMinutes(hiz.SureDakika)),
                        SureDakika = hiz.SureDakika,
                        Ucret = hiz.Ucret,
                        Durum = durum,
                        MuayeneNotu = not,
                        OlusturulmaTarihi = gun.AddDays(-3)
                    });
                }

                // Son 1 yıla yayılmış tamamlanmış geçmiş randevular (ciro ve geçmiş takibi için)
                var p = eklenenHayvanlar;
                RandevuEkle(p[0], ahmetVet, genelMuayene, DateTime.Today.AddMonths(-11), 10, RandevuDurumu.Tamamlandi, "Genel fiziksel muayene normal, iştah ve ateş iyi.");
                RandevuEkle(p[1], cansuVet, kisirlastirma, DateTime.Today.AddMonths(-10), 11, RandevuDurumu.Tamamlandi, "Operasyon komplikasyonsuz tamamlandı.");
                RandevuEkle(p[2], elifVet, tirasBakim, DateTime.Today.AddMonths(-8), 14, RandevuDurumu.Tamamlandi, "Tüy bakımı ve tırnak kesimi yapıldı.");
                RandevuEkle(p[3], elifVet, genelMuayene, DateTime.Today.AddMonths(-7), 15, RandevuDurumu.Tamamlandi, "Kanat ve gaga kontrolü sağlıklı.");
                RandevuEkle(p[4], ahmetVet, asiUygulama, DateTime.Today.AddMonths(-5), 10, RandevuDurumu.Tamamlandi, "Karma aşı uygulandı.");
                RandevuEkle(p[5], cansuVet, disTemizligi, DateTime.Today.AddMonths(-4), 13, RandevuDurumu.Tamamlandi, "Ultrasonik diş taşı temizliği yapıldı.");
                RandevuEkle(p[6], elifVet, kontrolMuayene ?? genelMuayene, DateTime.Today.AddMonths(-3), 16, RandevuDurumu.Tamamlandi, "Diş ve kulak kontrolü normal.");
                RandevuEkle(p[7], cansuVet, disTemizligi, DateTime.Today.AddMonths(-2), 11, RandevuDurumu.Tamamlandi, "Tartar temizliği sonrası iyileşme iyi.");
                RandevuEkle(p[8 % p.Count], ahmetVet, parazit ?? asiUygulama, DateTime.Today.AddMonths(-1), 12, RandevuDurumu.Tamamlandi, "İç ve dış parazit uygulaması yapıldı.");
                RandevuEkle(p[0], ahmetVet, tirasBakim, DateTime.Today.AddDays(-12), 14, RandevuDurumu.Tamamlandi, "Tüy bakımı tamamlandı.");

                // İptal / Red örnekleri
                RandevuEkle(p[2], ahmetVet, genelMuayene, DateTime.Today.AddDays(-5), 16, RandevuDurumu.IptalEdildi);

                // Yaklaşan Onaylı ve Bekleyen randevular
                RandevuEkle(p[0], ahmetVet, genelMuayene, DateTime.Today.AddDays(1), 10, RandevuDurumu.Bekliyor);
                RandevuEkle(p[1], ahmetVet, asiUygulama, DateTime.Today.AddDays(1), 11, RandevuDurumu.Onaylandi);
                RandevuEkle(p[4], cansuVet, disTemizligi, DateTime.Today.AddDays(2), 13, RandevuDurumu.Bekliyor);
                RandevuEkle(p[6], elifVet, genelMuayene, DateTime.Today.AddDays(3), 15, RandevuDurumu.Onaylandi);
            }

            await context.SaveChangesAsync();
        }
    }
}
