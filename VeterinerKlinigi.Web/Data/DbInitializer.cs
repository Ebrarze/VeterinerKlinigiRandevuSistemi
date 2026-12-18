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
                KlinikAdi = "Anka Veteriner Kliniği",
                Adres = "Serdivan, Sakarya",
                Telefon = "0264 000 00 00",
                CalismaGunleri = "Pazartesi - Cumartesi",
                AcilisSaati = new TimeSpan(9, 0, 0),
                KapanisSaati = new TimeSpan(17, 30, 0)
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

        // 5. Örnek veteriner hekimler: klinik alan adlı e-posta, uzmanlığa özel hizmetler ve bölünmüş mesai saatleri
        var tumHizmetler = context.Hizmetler.ToList();

        var ornekHekimler = new (
            string Email,
            string AdSoyad,
            string Uzmanlik,
            string Telefon,
            string[] HizmetAdlari,
            (DayOfWeek Gun, TimeSpan Baslangic, TimeSpan Bitis)[] Saatler)[]
        {
            (
                "ahmet.turan@ankaveteriner.com",
                "Dr. Ahmet Turan",
                "Küçük Hayvan & İç Hastalıkları",
                "0555 111 22 33",
                ["Genel Muayene", "Kontrol Muayenesi", "Aşı Uygulaması", "İç / Dış Parazit Uygulaması"],
                [
                    (DayOfWeek.Monday, new TimeSpan(9, 0, 0), new TimeSpan(12, 30, 0)),
                    (DayOfWeek.Monday, new TimeSpan(13, 30, 0), new TimeSpan(17, 30, 0)),
                    (DayOfWeek.Tuesday, new TimeSpan(9, 0, 0), new TimeSpan(12, 30, 0)),
                    (DayOfWeek.Wednesday, new TimeSpan(9, 0, 0), new TimeSpan(12, 30, 0)),
                    (DayOfWeek.Wednesday, new TimeSpan(13, 30, 0), new TimeSpan(17, 30, 0)),
                    (DayOfWeek.Thursday, new TimeSpan(13, 30, 0), new TimeSpan(17, 30, 0)),
                    (DayOfWeek.Friday, new TimeSpan(9, 0, 0), new TimeSpan(12, 30, 0)),
                    (DayOfWeek.Saturday, new TimeSpan(10, 0, 0), new TimeSpan(14, 0, 0))
                ]
            ),
            (
                "cansu.sasmaz@ankaveteriner.com",
                "Dr. Cansu Şaşmaz",
                "Cerrahi & Ağız Sağlığı",
                "0555 444 55 66",
                ["Kısırlaştırma", "Diş Temizliği", "Kontrol Muayenesi"],
                [
                    (DayOfWeek.Monday, new TimeSpan(9, 0, 0), new TimeSpan(13, 0, 0)),
                    (DayOfWeek.Tuesday, new TimeSpan(13, 30, 0), new TimeSpan(17, 30, 0)),
                    (DayOfWeek.Wednesday, new TimeSpan(9, 0, 0), new TimeSpan(13, 0, 0)),
                    (DayOfWeek.Thursday, new TimeSpan(9, 0, 0), new TimeSpan(12, 30, 0)),
                    (DayOfWeek.Thursday, new TimeSpan(13, 30, 0), new TimeSpan(17, 30, 0)),
                    (DayOfWeek.Friday, new TimeSpan(13, 30, 0), new TimeSpan(17, 0, 0))
                ]
            ),
            (
                "elif.kaya@ankaveteriner.com",
                "Dr. Elif Kaya",
                "Egzotik Hayvan & Dermatoloji",
                "0555 333 44 55",
                ["Genel Muayene", "İç / Dış Parazit Uygulaması", "Tıraş ve Bakım"],
                [
                    (DayOfWeek.Tuesday, new TimeSpan(9, 0, 0), new TimeSpan(12, 30, 0)),
                    (DayOfWeek.Tuesday, new TimeSpan(13, 30, 0), new TimeSpan(17, 30, 0)),
                    (DayOfWeek.Wednesday, new TimeSpan(13, 30, 0), new TimeSpan(17, 30, 0)),
                    (DayOfWeek.Thursday, new TimeSpan(9, 0, 0), new TimeSpan(12, 30, 0)),
                    (DayOfWeek.Friday, new TimeSpan(9, 0, 0), new TimeSpan(12, 30, 0)),
                    (DayOfWeek.Friday, new TimeSpan(13, 30, 0), new TimeSpan(17, 30, 0)),
                    (DayOfWeek.Saturday, new TimeSpan(10, 0, 0), new TimeSpan(15, 0, 0))
                ]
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

            foreach (var s in h.Saatler)
            {
                veteriner.CalismaSaatleri.Add(new CalismaSaati
                {
                    Gun = s.Gun,
                    BaslangicSaati = s.Baslangic,
                    BitisSaati = s.Bitis,
                    MusaitMi = true
                });
            }

            context.Veterinerler.Add(veteriner);
        }

        await context.SaveChangesAsync();

        // 6. 1 yıllık gerçekçi müşteri, özel/egzotik evcil hayvan, aşı ve dengeli randevu verileri
        var ornekUyeler = new (string Email, string AdSoyad, string Telefon, (string Ad, string Tur, string Irk, int Yas, decimal Kilo)[] Hayvanlar)[]
        {
            ("ayse.demir@gmail.com", "Ayşe Demir", "0555 777 88 99", [
                ("Mochi", "Kedi", "Scottish Fold", 2, 4.1m),
                ("Atlas", "Köpek", "Golden Retriever", 3, 27.5m)
            ]),
            ("mehmet.kaya@gmail.com", "Mehmet Kaya", "0555 222 33 44", [
                ("Kaju", "Kuş (Egzotik)", "Sultan Papağanı", 2, 0.1m),
                ("Tarçın", "Kedi", "British Shorthair", 4, 5.2m)
            ]),
            ("zeynep.yilmaz@gmail.com", "Zeynep Yılmaz", "0555 666 77 88", [
                ("Zeytin", "Kirpi (Egzotik)", "Afrika Cüce Kirpisi", 1, 0.4m),
                ("Badem", "Köpek", "Toy Poodle", 2, 4.6m)
            ]),
            ("emre.aydin@gmail.com", "Emre Aydın", "0555 888 99 00", [
                ("Piko", "Sürüngen (Egzotik)", "Leopar Geko", 2, 0.1m),
                ("Pars", "Köpek", "Belçika Malinois", 4, 29.0m)
            ]),
            ("selin.arslan@gmail.com", "Selin Arslan", "0555 999 00 11", [
                ("Nori", "Tavşan (Egzotik)", "Hollanda Lop", 1, 1.7m),
                ("Maya", "Kedi", "Siyam", 3, 3.8m)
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

            var gunOffsetleri = new[] { 5, 12, 18, 24, -3, 15, 9 };
            var asiIdx = 0;
            foreach (var hayvan in eklenenHayvanlar.Where(x => x.Tur is "Kedi" or "Köpek" or "Tavşan (Egzotik)"))
            {
                var sonrakiGun = gunOffsetleri[asiIdx % gunOffsetleri.Length];
                asiIdx++;

                context.AsiKayitlari.AddRange(
                    new AsiKaydi
                    {
                        EvcilHayvanId = hayvan.Id,
                        AsiAdi = hayvan.Tur.Contains("Tavşan") ? "RHDV Karma Aşı" : "Kuduz Aşısı",
                        YapildigiTarih = DateTime.Today.AddMonths(-11),
                        SonrakiDozTarihi = DateTime.Today.AddDays(sonrakiGun),
                        Notlar = "Yıllık rutin doz"
                    },
                    new AsiKaydi
                    {
                        EvcilHayvanId = hayvan.Id,
                        AsiAdi = hayvan.Tur == "Kedi" ? "Karma Aşı (Kedi)" : (hayvan.Tur == "Köpek" ? "Karma Aşı (Köpek)" : "Miksomatöz Aşısı"),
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
                genelMuayene != null && kontrolMuayene != null && asiUygulama != null &&
                parazit != null && disTemizligi != null && kisirlastirma != null && tirasBakim != null)
            {
                DateTime IsGunu(DateTime d) => d.DayOfWeek == DayOfWeek.Sunday ? d.AddDays(1) : d;

                void RandevuEkle(EvcilHayvan pet, Veteriner vet, Hizmet hiz, DateTime tarih, int saat, int dakika, RandevuDurumu durum, string? not = null)
                {
                    var gun = IsGunu(tarih.Date);
                    var bas = new TimeSpan(saat, dakika, 0);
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
                        OlusturulmaTarihi = gun.AddDays(-2)
                    });
                }

                // Her ay ve her hizmet/hekim için dengeli 1 yıllık tamamlanmış randevular (~55.000 TL ciro vs ~41.000 TL gider)
                var p = eklenenHayvanlar;
                RandevuEkle(p[0], ahmetVet, genelMuayene, DateTime.Today.AddMonths(-11), 9, 30, RandevuDurumu.Tamamlandi, "Genel muayene normal.");
                RandevuEkle(p[1], cansuVet, kisirlastirma, DateTime.Today.AddMonths(-10), 9, 30, RandevuDurumu.Tamamlandi, "Operasyon sorunsuz tamamlandı.");
                RandevuEkle(p[2], elifVet, genelMuayene, DateTime.Today.AddMonths(-9), 10, 0, RandevuDurumu.Tamamlandi, "Tüy ve gaga kontrolü sağlıklı.");
                RandevuEkle(p[3], ahmetVet, asiUygulama, DateTime.Today.AddMonths(-8), 10, 30, RandevuDurumu.Tamamlandi, "Karma aşı uygulandı.");
                RandevuEkle(p[4], elifVet, parazit, DateTime.Today.AddMonths(-8), 14, 0, RandevuDurumu.Tamamlandi, "Egzotik parazit koruması yapıldı.");
                RandevuEkle(p[5], cansuVet, disTemizligi, DateTime.Today.AddMonths(-7), 10, 0, RandevuDurumu.Tamamlandi, "Diş taşı temizliği yapıldı.");
                RandevuEkle(p[6], elifVet, genelMuayene, DateTime.Today.AddMonths(-6), 11, 0, RandevuDurumu.Tamamlandi, "Deri değişimi ve beslenme normal.");
                RandevuEkle(p[7], ahmetVet, asiUygulama, DateTime.Today.AddMonths(-5), 9, 30, RandevuDurumu.Tamamlandi, "Kuduz aşısı uygulandı.");
                RandevuEkle(p[8], elifVet, tirasBakim, DateTime.Today.AddMonths(-4), 14, 0, RandevuDurumu.Tamamlandi, "Tırnak ve tüy bakımı yapıldı.");
                RandevuEkle(p[9], cansuVet, kontrolMuayene, DateTime.Today.AddMonths(-4), 15, 0, RandevuDurumu.Tamamlandi, "Kontrol muayenesi olumlu.");
                RandevuEkle(p[1], cansuVet, disTemizligi, DateTime.Today.AddMonths(-3), 10, 0, RandevuDurumu.Tamamlandi, "Tartar temizliği tamamlandı.");
                RandevuEkle(p[3], ahmetVet, parazit, DateTime.Today.AddMonths(-2), 11, 0, RandevuDurumu.Tamamlandi, "İç-dış parazit damlası uygulandı.");
                RandevuEkle(p[0], elifVet, tirasBakim, DateTime.Today.AddMonths(-2), 15, 0, RandevuDurumu.Tamamlandi, "Kedi tüy bakımı yapıldı.");
                RandevuEkle(p[5], ahmetVet, asiUygulama, DateTime.Today.AddMonths(-1), 10, 0, RandevuDurumu.Tamamlandi, "Yıllık aşı tamamlandı.");
                RandevuEkle(p[7], cansuVet, kisirlastirma, DateTime.Today.AddMonths(-1), 9, 30, RandevuDurumu.Tamamlandi, "Operasyon sonrası toparlanma iyi.");

                // Bu ay tamamlananlar (Bu Ay filtresinde de ciro dengeli ve 0'sız görünsün)
                RandevuEkle(p[2], elifVet, genelMuayene, DateTime.Today.AddDays(-10), 14, 0, RandevuDurumu.Tamamlandi, "Solunum ve kilo kontrolü normal.");
                RandevuEkle(p[4], elifVet, parazit, DateTime.Today.AddDays(-7), 10, 30, RandevuDurumu.Tamamlandi, "Parazit koruma uygulandı.");
                RandevuEkle(p[8], ahmetVet, kontrolMuayene, DateTime.Today.AddDays(-4), 11, 0, RandevuDurumu.Tamamlandi, "Takip muayenesi sağlıklı.");
                RandevuEkle(p[9], cansuVet, disTemizligi, DateTime.Today.AddDays(-2), 14, 0, RandevuDurumu.Tamamlandi, "Diş temizliği tamamlandı.");

                // Ek yıllık tamamlanan randevular (gelir-gider dengesi ve kârlılık için)
                RandevuEkle(p[3], cansuVet, kisirlastirma, DateTime.Today.AddMonths(-6), 9, 30, RandevuDurumu.Tamamlandi, "Operasyon başarıyla tamamlandı.");
                RandevuEkle(p[6], cansuVet, disTemizligi, DateTime.Today.AddMonths(-5), 14, 0, RandevuDurumu.Tamamlandi, "Dental bakım tamamlandı.");
                RandevuEkle(p[7], ahmetVet, genelMuayene, DateTime.Today.AddMonths(-3), 10, 0, RandevuDurumu.Tamamlandi, "Yıllık check-up normal.");
                RandevuEkle(p[2], elifVet, tirasBakim, DateTime.Today.AddMonths(-3), 15, 0, RandevuDurumu.Tamamlandi, "Gaga ve tırnak bakımı yapıldı.");
                RandevuEkle(p[5], ahmetVet, genelMuayene, DateTime.Today.AddMonths(-2), 9, 30, RandevuDurumu.Tamamlandi, "Genel kontrol sağlıklı.");
                RandevuEkle(p[1], ahmetVet, asiUygulama, DateTime.Today.AddMonths(-1), 14, 0, RandevuDurumu.Tamamlandi, "Rutin aşı yapıldı.");
                RandevuEkle(p[8], elifVet, tirasBakim, DateTime.Today.AddMonths(-1), 10, 30, RandevuDurumu.Tamamlandi, "Tüy bakımı tamamlandı.");
                RandevuEkle(p[0], ahmetVet, asiUygulama, DateTime.Today.AddDays(-6), 9, 30, RandevuDurumu.Tamamlandi, "Koruyucu aşı uygulandı.");

                // İptal örneği
                RandevuEkle(p[6], elifVet, genelMuayene, DateTime.Today.AddDays(-3), 16, 0, RandevuDurumu.IptalEdildi);

                // Bugün ve yaklaşan Onaylı / Bekleyen randevular
                RandevuEkle(p[0], ahmetVet, asiUygulama, DateTime.Today, 15, 30, RandevuDurumu.Onaylandi);
                RandevuEkle(p[4], elifVet, genelMuayene, DateTime.Today, 16, 30, RandevuDurumu.Bekliyor);
                RandevuEkle(p[1], ahmetVet, genelMuayene, DateTime.Today.AddDays(1), 10, 0, RandevuDurumu.Bekliyor);
                RandevuEkle(p[5], cansuVet, disTemizligi, DateTime.Today.AddDays(2), 14, 0, RandevuDurumu.Onaylandi);
                RandevuEkle(p[2], elifVet, tirasBakim, DateTime.Today.AddDays(3), 10, 0, RandevuDurumu.Bekliyor);
            }

            await context.SaveChangesAsync();
        }
    }
}
