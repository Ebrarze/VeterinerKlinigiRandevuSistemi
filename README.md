# Veteriner Kliniği Randevu ve Hasta Takip Sistemi (PatiDost)

## Öğrenci Bilgileri
- **1. Öğrenci:** B241200043 - Zehra Ebrar ERBAĞ
- **2. Öğrenci:** B251200351 - Mevlüde Nur SOĞUKOĞLU
- **GitHub Bağlantısı:** https://github.com/Ebrarze/VeterinerKlinigiRandevuSistemi

---

## Proje Hakkında Kısa Açıklama
Bu proje, Sakarya Üniversitesi Web Programlama dersi kapsamında **ASP.NET Core MVC (.NET 10 LTS)** kullanılarak geliştirilen bir **Veteriner Kliniği Randevu ve Hasta Takip Sistemi**dir.

Sistem; klinik hizmetlerinin ve veteriner hekimlerin yönetimini, evcil hayvanların muayene ve aşı takibini, çakışma kontrollü randevu süreçlerini, gelir–gider ve finans raporlamasını içerir. Ayrıca **REST API** desteği (`Controllers/Api`) ve yapay zekâ asistanlarının yetkilendirilmiş araçlarla sistemle etkileşime geçmesini sağlayan bir **MCP (Model Context Protocol)** sunucusu (`Mcp`, `McpTools`) barındırır.

## Kullanılan Teknolojiler
- **Backend:** ASP.NET Core MVC (.NET 10), C#
- **Veritabanı & ORM:** Entity Framework Core (Code First, Migration), LINQ, SQL Server (LocalDB)
- **Kimlik Doğrulama & Yetkilendirme:** ASP.NET Core Identity (Roller: `Admin`, `Veteriner`, `Uye`)
- **MCP Entegrasyonu:** `ModelContextProtocol.AspNetCore` (MCP C# SDK)
- **Arayüz & Görselleştirme:** Bootstrap 5, jQuery, Chart.js, özel pastel tema CSS (`site.css`) ve `@media print` yazdırma stilleri

## Proje Yapısı (`VeterinerKlinigi.Web`)
- `Controllers/` — MVC controller'ları (`Account`, `AdminPanel`, `AsiTakvimi`, `EvcilHayvan`, `Gider`, `HekimPanel`, `Hizmet`, `Home`, `Klinik`, `Musteri`, `Randevu`, `Veteriner`) ve `Controllers/Api/` altında REST API uç noktaları
- `Data/` — `AppDbContext`, `DbInitializer`, `GiderSeed` ve `Migrations/` (`20261217213956_GiderTablosu` dahil)
- `Mcp/` & `McpTools/` — MCP sunucu yapılandırması ve yetkilendirmeli araçlar
- `Models/` — `Entities/` ve `ViewModels/`
- `Services/` — İş mantığı ve yardımcı servisler
- `Views/` & `wwwroot/` — Role özel Razor görünümleri ve statik varlıklar (`site.css`, görseller)

## Rol Bazlı Özellikler

### Üye (`Uye`)
- `EvcilHayvanController`, `AsiTakvimiController` ve `RandevuController` (`[Authorize(Roles = Roller.Uye)]` ile sınırlandırılmıştır).
- Evcil hayvan kaydı oluşturma/düzenleme/silme (tür, ırk, doğum tarihi, kilo, fotoğraf), kişisel aşı takvimi takibi ve çakışma kontrollü randevu yönetimi.

### Veteriner Hekim (`Veteriner`)
- `HekimPanelController` (`[Authorize(Roles = "Veteriner,Admin")]`).
- **Hekim Panelim:** Tek tablolu sade randevu listesi, sayaçlı sekme filtreleri (`Tümü`, `Bugün`, `Bekleyen`, `Onaylı`, `Tamamlanan`, `Reddedilen`, `İptal`), tarih/metin araması, onay/red işlemleri ve kayıt varsa açılır aşı hatırlatması.
- **Hastalarım & Hasta Kartı:** Randevusu bulunan hastaların listesi, yaş/kilo/sahip bilgileri, aşı karnesi, önceki muayene zaman çizelgesi ve **Hasta Karnesini Yazdır** özelliği.
- **Muayene & Aşı Girişi:** Hasta bağlamı ve önceki muayene notlarıyla birlikte muayene notu kaydetme, isteğe bağlı yeni aşı ekleme, aşı düzenleme ve silme.
- **Çalışma Bilgilerim:** Haftalık çalışma saatleri ve verilen hizmetlerin görüntülenmesi, telefon ve biyografi güncelleme.

### Yönetici (`Admin`)
- **Yönetim Özeti & Finans Raporu (`AdminPanelController`):** Dönem filtreleri (`Bu Ay`, `Son 3 Ay`, `Son 12 Ay`, `Bu Yıl`, `Tümü` ve özel tarih aralığı); Kesinleşmiş Gelir, Toplam Gider, Net Kâr/Zarar ve Beklenen Ciro kartları; aylık Gelir–Gider–Net ve gider kategori dağılımı grafikleri (Chart.js); bugünkü randevular; yaklaşan ve gecikmiş aşı tekrarları (30 gün); Türkçe Excel uyumlu CSV indirme ve Yazdır/PDF desteği.
- **Gider ve Masraf Yönetimi (`GiderController`):** Kategori (`Kira ve Faturalar`, `Aşı ve İlaç Alımı`, `Tıbbi Sarf Malzeme`, `Personel`, `Cihaz ve Bakım`), tarih aralığı ve arama filtreleriyle tam CRUD.
- **Müşteri Dizini (`MusteriController`):** Aranabilir üye listesi, evcil hayvan sayıları, toplam harcama, son ziyaret tarihi ve üye bazlı detay ekranı.
- **Klinik Yönetimi:** `HizmetController`, `VeterinerController`, `KlinikController` ve tüm randevuların yönetimi (`HekimPanel`).
- Üst menüde bekleyen randevu rozeti, aktif sekme vurgusu ve `Finans` / `Klinik` açılır menüleri.

## Kurulum ve Veritabanı Notları
1. Depoyu klonlayın ve `VeterinerKlinigiRandevuSistemi.slnx` dosyasını açın.
2. Uygulamayı çalıştırın:
   ```powershell
   dotnet run --project VeterinerKlinigi.Web
   ```
   Veritabanı ve migration'lar (`20261217213956_GiderTablosu` dahil) ilk açılışta otomatik uygulanır.
3. Örnek gider verisi (`Data/GiderSeed.cs`), `Giderler` tablosu boşsa son 12 aya ait demo randevu hacmine göre ölçeklenmiş 51 kayıt (`9.180,00 TL`) ekler.
4. Proje varsayılan olarak **SQL Server LocalDB** kullandığından her bilgisayarda kendi yerel veritabanı oluşur; elle eklenen kayıtlar ortamdan ortama farklılık gösterebilir.

## Giriş Bilgileri (Demo)
- **Admin:** `b241200043@sakarya.edu.tr` veya `b251200351@sakarya.edu.tr`
- **Şifre:** `sau`