# Anka Veteriner Kliniği — Randevu ve Hasta Takip Sistemi

## Öğrenci Bilgileri
- **Ders Grubu:** A Grubu
- **1. Öğrenci:** B241200043 - Zehra Ebrar ERBAĞ
- **2. Öğrenci:** B251200351 - Mevlüde Nur SOĞUKOĞLU
- **GitHub Deposu:** https://github.com/Ebrarze/VeterinerKlinigiRandevuSistemi

---

## Proje Hakkında
Bu proje, Sakarya Üniversitesi Web Programlama dersi kapsamında **ASP.NET Core MVC (.NET 10)** kullanılarak geliştirilen bir **Veteriner Kliniği Randevu ve Hasta Takip Sistemi**dir.

**Anka Veteriner Kliniği**, kedi ve köpeklerin yanı sıra egzotik türlere de (`Kuş`, `Kirpi`, `Sürüngen`, `Tavşan`) hizmet veren çok uzmanlıklı bir klinik senaryosunu modeller. Sistem; hizmet ve veteriner hekim yönetimini, uzmanlık bazlı hizmet eşleştirmesini, öğle arası ve yarım gün destekli bölünmüş mesai saatlerini, çakışma kontrollü randevu oluşturmayı, hasta kartı ve aşı takvimini, gelir–gider ve finans raporlamasını, çerez onayı ve Türkçe gizlilik/hata sayfalarını içerir. Ayrıca **REST API** uç noktaları (`Controllers/Api/RandevuApiController.cs`) ve yapay zekâ istemcilerinin kimlik doğrulamalı araçlarla sisteme erişmesini sağlayan bir **MCP (Model Context Protocol)** sunucusu (`Mcp/VeterinerMcpTools.cs`) sunar.

---

## Kullanılan Teknolojiler
- **Backend:** ASP.NET Core MVC (.NET 10), C#
- **Veritabanı & ORM:** Entity Framework Core 10 (Code First, Migrations), LINQ, SQL Server LocalDB
- **Kimlik Doğrulama & Yetkilendirme:** ASP.NET Core Identity (Roller: `Admin`, `Veteriner`, `Uye`)
- **REST API & JSON:** ASP.NET Core Web API (`[ApiController]`), `System.Text.Json`
- **MCP Entegrasyonu:** `ModelContextProtocol.AspNetCore` (Streamable HTTP, `text/event-stream`)
- **Arayüz & Görselleştirme:** Bootstrap 5, jQuery, jQuery Validation, Chart.js, özel pastel tema CSS (`wwwroot/css/site.css`), `@media print` yazdırma stilleri

---

## Proje Yapısı (`VeterinerKlinigi.Web`)
- `Controllers/` — MVC controller'ları (`Account`, `AdminPanel`, `AsiTakvimi`, `EvcilHayvan`, `Gider`, `HekimPanel`, `Hizmet`, `Home`, `Klinik`, `Musteri`, `Randevu`, `Veteriner`) ve `Controllers/Api/RandevuApiController.cs`
- `Data/` — `AppDbContext.cs`, `DbInitializer.cs`, `GiderSeed.cs`, `Roller.cs` ve `Migrations/`
- `Mcp/` — `VeterinerMcpTools.cs` (MCP araç tanımları ve doğrulama mantığı)
- `Models/` — `Entities/`, `DTOs/` (`HizmetRaporDto.cs` vb.) ve `ViewModels/`
- `Services/` — `RandevuService.cs`, `AsiService.cs`
- `Views/` — Role özel Razor görünümleri, `_Layout.cshtml`, `_CookieConsentPartial.cshtml`, Türkçe `Home/Privacy.cshtml` ve `Shared/Error.cshtml`
- `wwwroot/` — Statik varlıklar (`css/site.css`, `js/site.js`, `lib/`, `uploads/pets/`)

---

## Rol Bazlı Özellikler

### Üye (`Uye`)
- `EvcilHayvanController`, `AsiTakvimiController` ve `RandevuController` (`[Authorize(Roles = Roller.Uye)]`).
- **Evcil Hayvanlarım:** Kedi, köpek ve egzotik türler (`Kuş (Egzotik)`, `Kirpi (Egzotik)`, `Sürüngen (Egzotik)`, `Tavşan (Egzotik)`) için kayıt ekleme, düzenleme, silme ve fotoğraf yükleme.
- **Aşı Takvimim:** Hekimler tarafından kaydedilen geçmiş ve yaklaşan aşı dozlarını dijital karne düzeninde görüntüleme ve hayvan adına göre filtreleme.
- **Randevularım:** Hizmet, tarih ve uzmanlık/mesai saatlerine göre yalnızca uygun slotları listeleyerek çakışma kontrollü randevu oluşturma ve iptal etme.

### Veteriner Hekim (`Veteriner`)
- `HekimPanelController` (`[Authorize(Roles = "Veteriner,Admin")]`).
- **Hekim Panelim:** Tek tablolu randevu listesi, sayaçlı sekme filtreleri (`Tümü`, `Bugün`, `Bekleyen`, `Onaylı`, `Tamamlanan`, `Reddedilen`, `İptal`), metin/tarih araması, onay/red işlemleri ve 30 gün içi / gecikmiş aşı hatırlatma alanı.
- **Hastalarım & Hasta Kartı:** İlgili hekimden randevusu bulunan hastalar, yaş/kilo/sahip bilgileri, aşı karnesi, önceki muayene zaman çizelgesi ve **Hasta Karnesini Yazdır** desteği.
- **Muayene & Aşı Girişi (`TibbiKayitYetkiliMi`):** Muayene notu kaydetme, isteğe bağlı yeni aşı ekleme, aşı düzenleme ve silme işlemleri yalnızca randevuya atanmış veteriner hekim tarafından yapılabilir (`Onaylandı` randevularda `Muayene & Aşı`, `Tamamlandı` randevularda `Not & Aşı`).
- **Çalışma Bilgilerim:** Haftalık bölünmüş mesai saatleri ve atanmış hizmetleri görüntüleme, telefon ve biyografi güncelleme.

### Yönetici (`Admin`)
- **Yönetim Özeti & Finans Raporu (`AdminPanelController`):** Dönem filtreleri (`Bu Ay`, `Son 3 Ay`, `Son 12 Ay`, `Bu Yıl`, `Tümü` ve özel tarih aralığı); Kesinleşmiş Gelir, Toplam Gider, Net Kâr/Zarar ve Beklenen Ciro kartları; aylık Gelir–Gider–Net ve kategori bazlı gider grafikleri (Chart.js); bugünkü randevular; 30 gün içi ve gecikmiş aşı hatırlatmaları; Türkçe Excel uyumlu CSV indirme ve Yazdır/PDF.
- **Gider ve Masraf Yönetimi (`GiderController`):** `Aşı ve İlaç Alımı`, `Tıbbi Sarf Malzeme`, `Personel / Maaş`, `Kira ve Faturalar`, `Cihaz ve Bakım` ve `Diğer` kategorilerinde tarih/metin filtreli tam CRUD.
- **Müşteri Dizini (`MusteriController`):** Aranabilir üye listesi, evcil hayvan sayısı, toplam harcama, son ziyaret tarihi ve üye detay ekranı.
- **Klinik & Randevu Yönetimi:** `HizmetController`, `VeterinerController`, `KlinikController` ve tüm randevular üzerinde idari onay/red (`HekimPanel`). Admin tıbbi kayıtları (`Muayene`, `AsiDuzenle`, `AsiSil`) değiştiremez; `Hasta Kartı` üzerinden salt okunur inceler.

### Güvenlik ve Arayüz Detayları
- Standart ASP.NET Core **Çerez Onayı (`_CookieConsentPartial.cshtml`)** bandı, Türkçe **Gizlilik (`Home/Privacy`)** ve **Hata (`Shared/Error`)** sayfaları.
- Veritabanı bağlantı parolası veya harici API anahtarı kaynak koda eklenmemiştir (`appsettings*.json` yalnızca yerel LocalDB bağlantısını kullanır).

---

## Veritabanı Modeli (ER Diyagramı)

Uygulama Code First yaklaşımıyla iki migration üzerinden oluşturulur:
1. `20261212202006_IlkKurulum` — Identity tabloları ve temel klinik şeması
2. `20261217213956_GiderTablosu` — `Giderler` tablosu ve `IX_Giderler_Tarih` indeksi

```mermaid
erDiagram
    AspNetUsers {
        string Id PK
        string AdSoyad
        string UserName
        string Email
        string PhoneNumber
    }

    Veterinerler {
        int Id PK
        string ApplicationUserId FK "UNIQUE, nullable"
        string AdSoyad
        string UzmanlikAlani
        string Telefon
        string Biyografi
        bit AktifMi
    }

    EvcilHayvanlar {
        int Id PK
        string SahipId FK
        string Ad
        string Tur
        string Irk
        datetime DogumTarihi
        decimal Kilo
        string FotografYolu
    }

    AsiKayitlari {
        int Id PK
        int EvcilHayvanId FK
        string AsiAdi
        datetime YapildigiTarih
        datetime SonrakiDozTarihi "nullable"
        string Notlar
    }

    Hizmetler {
        int Id PK
        string Ad
        string Aciklama
        int SureDakika
        decimal Ucret
        bit AktifMi
    }

    VeterinerHizmetler {
        int VeterinerId PK, FK
        int HizmetId PK, FK
    }

    CalismaSaatleri {
        int Id PK
        int VeterinerId FK
        int Gun "DayOfWeek"
        timespan BaslangicSaati
        timespan BitisSaati
        bit MusaitMi
    }

    Randevular {
        int Id PK
        int EvcilHayvanId FK
        int VeterinerId FK
        int HizmetId FK
        datetime RandevuTarihi
        timespan BaslangicSaati
        timespan BitisSaati
        int SureDakika
        decimal Ucret
        int Durum "RandevuDurumu"
        string MuayeneNotu
        datetime OlusturulmaTarihi
    }

    KlinikBilgileri {
        int Id PK
        string KlinikAdi
        string Adres
        string Telefon
        string CalismaGunleri
        timespan AcilisSaati
        timespan KapanisSaati
    }

    Giderler {
        int Id PK
        string Baslik
        int Kategori "GiderKategorisi"
        decimal Tutar
        datetime Tarih "IX_Giderler_Tarih"
        string Aciklama
        string KaydedenEmail
        datetime OlusturulmaTarihi
    }

    AspNetUsers ||--o| Veterinerler : "profil (Restrict)"
    AspNetUsers ||--o{ EvcilHayvanlar : "sahip (Cascade)"
    EvcilHayvanlar ||--o{ AsiKayitlari : "asi (Cascade)"
    EvcilHayvanlar ||--o{ Randevular : "randevu (Restrict)"
    Veterinerler ||--o{ VeterinerHizmetler : "hizmet (Cascade)"
    Hizmetler ||--o{ VeterinerHizmetler : "uzman (Cascade)"
    Veterinerler ||--o{ CalismaSaatleri : "mesai (Cascade)"
    Veterinerler ||--o{ Randevular : "bakar (Restrict)"
    Hizmetler ||--o{ Randevular : "sunulur (Restrict)"
```

- **Enum Değerleri**
  - `RandevuDurumu`: `0 = Bekliyor`, `1 = Onaylandi`, `2 = Reddedildi`, `3 = Tamamlandi`, `4 = IptalEdildi`
  - `GiderKategorisi`: `0 = AsiVeIlac`, `1 = SarfMalzeme`, `2 = Personel`, `3 = KiraVeFatura`, `4 = CihazVeBakim`, `5 = Diger`
- Standart ASP.NET Core Identity yardımcı tabloları (`AspNetRoles`, `AspNetUserRoles`, `AspNetUserClaims`, `AspNetRoleClaims`, `AspNetUserLogins`, `AspNetUserTokens`) migration kapsamında oluşturulur.
- `CalismaSaatleri` tablosunda `(VeterinerId, Gun)` üzerinde tekil kısıt bulunmadığı için aynı güne sabah ve öğleden sonra olmak üzere birden fazla vardiya satırı tanımlanabilir (`12:30–13:30` öğle arası kapalıdır).

---

## REST API Uç Noktaları (`Controllers/Api/RandevuApiController.cs`)

Tüm uç noktalar `/api/randevu` kökü altında `application/json` (camelCase) döner:

| Metot | Uç Nokta | Parametreler | Açıklama |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/randevu/hizmetler` | — | Aktif hizmetleri ad sırasına göre listeler (`HizmetOzetDto`). |
| `GET` | `/api/randevu/uygun-saatler` | `hizmetId` (zorunlu, `> 0`), `tarih` (`yyyy-MM-dd`) | İlgili hizmeti veren hekimlerin bölünmüş mesai ve mevcut randevu çakışmalarına göre müsait saatlerini döner (`UygunSaatDto`). |
| `GET` | `/api/randevu/hizmet-raporu` | `baslangic?`, `bitis?`, `hizmetId?` | Seçilen tarih/hizmet filtresine uyan tüm randevu kayıtlarını hizmet bazında gruplayıp sayı, bekleyen adet, toplam tutar ve ortalama süreyi döner (`HizmetRaporDto`). |

> **Not:** `AdminPanel` finans kartları gerçekleşmiş geliri yalnızca `Tamamlandi` randevular üzerinden hesaplarken, `/api/randevu/hizmet-raporu` ucu filtrelenen tüm randevu kayıtlarını özetler.

### Örnek JSON Çıktıları

**1. `GET /api/randevu/hizmetler`** *(örnek kayıtlar)*
```json
[
  { "id": 3, "ad": "Aşı Uygulaması", "sureDakika": 20, "ucret": 1450.00 },
  { "id": 5, "ad": "Diş Temizliği", "sureDakika": 45, "ucret": 5200.00 },
  { "id": 1, "ad": "Genel Muayene", "sureDakika": 30, "ucret": 1500.00 }
]
```

**2. `GET /api/randevu/uygun-saatler?hizmetId=1&tarih=2026-12-21`** *(örnek kayıt)*
```json
[
  {
    "veterinerId": 1,
    "veterinerAdSoyad": "Dr. Ahmet Turan",
    "uzmanlikAlani": "Küçük Hayvan & İç Hastalıkları",
    "tarih": "2026-12-21T00:00:00",
    "baslangicSaati": "09:00:00",
    "bitisSaati": "09:30:00"
  }
]
```

**3. `GET /api/randevu/hizmet-raporu?baslangic=2026-12-01&bitis=2026-12-31`** *(örnek şema)*
```json
[
  {
    "hizmetId": 5,
    "hizmetAdi": "Diş Temizliği",
    "toplamRandevuSayisi": 2,
    "bekleyenRandevuSayisi": 0,
    "toplamCiro": 10400.00,
    "ortalamaSureDakika": 45.0
  }
]
```

---

## MCP (Model Context Protocol) Entegrasyonu

Uygulama `ModelContextProtocol.AspNetCore` paketini kullanarak **`http://localhost:5251/mcp`** adresinde Streamable HTTP (`Content-Type: text/event-stream`) tabanlı bir MCP sunucusu sunar.

- **Kimlik Doğrulama:** Uç nokta ASP.NET Core Identity oturum çerezi (`.AspNetCore.Identity.Application`) ile korunur; oturum açılmadan gönderilen istekler **`401 Unauthorized`** döner.
- **Sunucu Bilgisi:** `VeterinerKlinigi.Web` (`1.0.0.0`), `protocolVersion: "2025-03-26"`, `capabilities: { logging, tools }`.

| MCP Aracı | Zorunlu Parametreler | İşlev |
| :--- | :--- | :--- |
| `asi_takvimi` | `hayvanAdi` (`string`) | Oturum açmış hayvan sahibinin belirtilen evcil hayvanına ait aşı takvimini getirir (başka üyelerin verisi filtrelenir). |
| `uygun_saatler` | `hizmetId` (`integer`), `tarih` (`yyyy-MM-dd`) | Seçilen hizmet ve tarih için uygun veteriner randevu saatlerini listeler; geçersiz tarih formatında doğrulama uyarısı döner. |
| `randevu_olustur` | `evcilHayvanId`, `veterinerId`, `hizmetId`, `randevuTarihi`, `baslangicSaati` (`HH:mm`) | Oturum açmış hayvan sahibi adına yeni bir randevu kaydı oluşturur. |

**Doğrulama Özeti (PowerShell / `curl.exe`):**
- `initialize` → `200 OK`, `tools/list` → `200 OK` (3 araç ve şemaları).
- `tools/call` (`uygun_saatler`) → geçerli `yyyy-MM-dd` tarih ile `basarili: true`; `dd-MM-yyyy` gibi hatalı formatta `basarili: false` ve format uyarısı.
- `tools/call` (`asi_takvimi`) → oturum açmış kullanıcının kendi evcil hayvanı için aşı kayıtlarını döndürür.

---

## Kurulum ve Çalıştırma
1. Depoyu klonlayın ve **`VeterinerKlinigiRandevuSistemi.slnx`** çözümünü açın (gereksinim: .NET 10 SDK ve SQL Server LocalDB).
2. Uygulamayı başlatın:
   ```powershell
   dotnet run --project VeterinerKlinigi.Web
   ```
   Migration'lar ve örnek veriler ilk açılışta otomatik uygulanır.
3. Yerel veritabanını sıfırdan kurmak isterseniz:
   ```powershell
   dotnet ef database drop --force --project VeterinerKlinigi.Web
   dotnet ef database update --project VeterinerKlinigi.Web
   dotnet run --project VeterinerKlinigi.Web
   ```
4. **Varsayılan Örnek Veriler (`DbInitializer.cs` ve `GiderSeed.cs`):**
   - 7 hizmet, 3 veteriner hekim (uzmanlığa özel hizmet ve bölünmüş mesai saatleri), 5 üye, 10 evcil hayvan (4 egzotik tür dahil).
   - 14 aşı kaydı (6 yaklaşan 30 gün içi, 1 gecikmiş tekrar doz).
   - Son 12 aya dengeli dağıtılmış 27 tamamlanmış (`~66.600 TL`), 1 iptal ve 5 aktif (onaylı/bekleyen) randevu — toplam 33 kayıt.
   - `Giderler` tablosu boşsa son 12 aya ait 51 gider kaydı (`~47.430,00 TL`, 18 Aralık 2026 itibarıyla; ayın 20'si ve sonrasında 52 kayıt).

---

## Demo Giriş Bilgileri (Yerel Test Verileri)
Tüm yerel demo hesapları `DbInitializer.cs` tarafından oluşturulur ve varsayılan test şifresi **`sau`**'dur *(gerçek kullanıcı parolası veya canlı ortam kimlik bilgisi değildir)*.

### Yönetici (`Admin`)
| Ad Soyad | E-posta | Şifre |
| :--- | :--- | :--- |
| Zehra Ebrar ERBAĞ | `b241200043@sakarya.edu.tr` | `sau` |
| Mevlüde Nur SOĞUKOĞLU | `b251200351@sakarya.edu.tr` | `sau` |

### Veteriner Hekimler (`Veteriner`)
| Hekim | Uzmanlık | E-posta | Şifre |
| :--- | :--- | :--- | :--- |
| Dr. Ahmet Turan | Küçük Hayvan & İç Hastalıkları | `ahmet.turan@ankaveteriner.com` | `sau` |
| Dr. Cansu Şaşmaz | Cerrahi & Ağız Sağlığı | `cansu.sasmaz@ankaveteriner.com` | `sau` |
| Dr. Elif Kaya | Egzotik Hayvan & Dermatoloji | `elif.kaya@ankaveteriner.com` | `sau` |

### Üyeler ve Evcil Hayvanları (`Uye`)
| Üye | E-posta | Evcil Hayvanlar | Şifre |
| :--- | :--- | :--- | :--- |
| Ayşe Demir | `ayse.demir@gmail.com` | Mochi (Kedi / Scottish Fold), Atlas (Köpek / Golden Retriever) | `sau` |
| Mehmet Kaya | `mehmet.kaya@gmail.com` | Kaju (Kuş / Sultan Papağanı), Tarçın (Kedi / British Shorthair) | `sau` |
| Zeynep Yılmaz | `zeynep.yilmaz@gmail.com` | Zeytin (Kirpi / Afrika Cüce Kirpisi), Badem (Köpek / Toy Poodle) | `sau` |
| Emre Aydın | `emre.aydin@gmail.com` | Piko (Sürüngen / Leopar Geko), Pars (Köpek / Belçika Malinois) | `sau` |
| Selin Arslan | `selin.arslan@gmail.com` | Nori (Tavşan / Hollanda Lop), Maya (Kedi / Siyam) | `sau` |

---

## Ekran Görüntüleri

### Ana Sayfa (Anka Veteriner Kliniği)
![Ana Sayfa (Anka Veteriner Kliniği)](docs/screenshots/anasayfa.png)

### Üye Paneli — Aşı Takvimim
![Üye Paneli — Aşı Takvimim](docs/screenshots/asi-takvimim.png)

### Veteriner Hekim Paneli
![Veteriner Hekim Paneli](docs/screenshots/hekim-panel.png)

### Yönetim Özeti ve Finans Raporu (Kartlar ve Grafikler)
![Yönetim Özeti ve Finans Raporu (Kartlar ve Grafikler)](docs/screenshots/admin-panel1.png)

### Yönetim Özeti (Bugünkü Randevular, Aşı Tekrarları ve Ciro)
![Yönetim Özeti (Bugünkü Randevular, Aşı Tekrarları ve Ciro)](docs/screenshots/admin-panel2.png)

### Aylık Gelir – Gider – Net Özeti Tablosu
![Aylık Gelir – Gider – Net Özeti Tablosu](docs/screenshots/admin-panel3.png)

### REST API — Uygun Saatler JSON Çıktısı
![REST API — Uygun Saatler JSON Çıktısı](docs/screenshots/rest-api-uygun-saatler.png)

### MCP İstemcisi (MCP Inspector) — `asi_takvimi` Araç Çağrısı
![MCP İstemcisi — asi_takvimi Araç Çağrısı](docs/screenshots/mcp-inspector.png)
