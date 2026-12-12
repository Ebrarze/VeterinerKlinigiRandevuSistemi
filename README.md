# Veteriner Kliniği Randevu ve Hasta Takip Sistemi

## Öğrenci Bilgileri
* **1. Öğrenci:** B241200043 - Zehra Ebrar ERBAĞ
* **2. Öğrenci:** B251200351 - Mevlüde Nur SOĞUKOĞLU
* **Ders Grubu:** [Ders grubunuzu yazın]
* **GitHub Bağlantısı:** https://github.com/Ebrarze/VeterinerKlinigiRandevuSistemi

---

## Proje Hakkında Kısa Açıklama
Bu proje, Sakarya Üniversitesi Web Programlama dersi kapsamında **ASP.NET Core MVC (.NET 10 LTS)** kullanılarak geliştirilen bir **Veteriner Kliniği Randevu ve Hasta Takip Sistemi**dir.

Sistem; klinik hizmetlerinin ve veteriner hekimlerin yönetimini, evcil hayvanların muayene ve aşı takibini, çakışma kontrollü randevu süreçlerini içerir. Ayrıca **REST API** desteği ve yapay zekâ asistanlarının doğrudan sistemle etkileşime geçebilmesini sağlayan bir **MCP (Model Context Protocol)** sunucusu barındırır.

## Kullanılan Teknolojiler
* ASP.NET Core MVC (.NET 10), C#
* Entity Framework Core (Code First, Migration), LINQ
* SQL Server (LocalDB)
* ASP.NET Core Identity (Roller: Admin, Veteriner, Uye)
* ModelContextProtocol.AspNetCore (MCP C# SDK)
* Bootstrap 5, jQuery

## Kurulum
1. Depoyu klonlayın ve `VeterinerKlinigiRandevuSistemi.slnx` dosyasını açın.
2. Uygulamayı çalıştırın (`dotnet run --project VeterinerKlinigi.Web`). Veritabanı ve migration'lar ilk açılışta otomatik uygulanır.
3. Admin girişi: `b241200043@sakarya.edu.tr` veya `b251200351@sakarya.edu.tr` / Şifre: `sau`
