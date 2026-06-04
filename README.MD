# 🚌 Karasu Akıllı Ulaşım ve Otobüs Takip Sistemi (Full-Stack)

Bu proje; belediye şehir içi ulaşım ağını dijitalleştirmek, otobüs hatlarını, durak konumlarını, sefer saatlerini ve ücret tarifelerini ilişkisel bir veritabanı mimarisiyle dinamik olarak yönetmek amacıyla geliştirilmiş tam donanımlı bir **Full-Stack ASP.NET Core MVC** uygulamasıdır. 

Güçlü bir C# backend mimarisine, SQLite tabanlı ilişkisel veritabanına ve tüm sistemin canlı olarak manipüle edilebildiği gelişmiş bir **Yönetim (Admin) Paneline** sahiptir.

---

## 🛠️ Öne Çıkan Özellikler & Fonksiyonel Yapı

### 💻 Kullanıcı Arayüzü (Frontend)
*   **Dinamik Hatlar & Duraklar:** Veritabanından anlık çekilen gerçek zamanlı hat numaraları, durak listeleri ve güzergah bilgileri.
*   **Dinamik Sefer Saatleri:** Yönetim panelinden girilen hafta içi ve hafta sonu kalkış saatlerinin kullanıcılara anlık, güncel tablolarla listelenmesi.
*   **Kurumsal İletişim & Haberler:** Belediye düzeyinde anlık ulaşım duyuruları, haber akışları ve güncel Kart54 ücret tarifesi modülleri.
*   **Gelişmiş Sayfa Yapısı:** Tamamen responsive (mobil uyumlu) tasarıma sahip harita, durak ve güzergah bulma arayüzleri.

### ⚙️ Yönetim Paneli (Backend & Admin Panel)
*   **Tam CRUD Operasyonları:** Admin yetkisine sahip kullanıcılar için hat ekleme/çıkarma, durakları güncelleme ve sefer saatlerini tek tıkla yönetme altyapısı.
*   **Haber & Duyuru Yönetimi:** Web sitesinin ana sayfasında ve duyurular kısmında listelenen kurumsal içeriklerin panel üzerinden anlık yönetimi.
*   **Güvenli Yetkilendirme:** Sistem güvenliğini sağlamak amacıyla rol tabanlı Admin giriş ve oturum yönetimi (Account Controller altyapısı).

---

## 🏗️ Kullanılan Teknolojiler & Mimari

*   **Backend:** ASP.NET Core MVC (C#)
*   **Veritabanı & ORM:** SQLite & Entity Framework Core (Code-First yaklaşımı, ilişkisel tablolar ve Migrations yönetimi)
*   **Frontend:** HTML5, CSS3 (Custom responsive stiller), JavaScript
*   **Veri Yönetimi:** JSON tabanlı veri yapıları ve harita entegrasyonu hazırlıkları için optimize edilmiş veri modelleri

---

## 📂 Kurulum ve Çalıştırma

Projenin Full-Stack halini yerel bilgisayarınızda çalıştırmak için:

1.  **Örnek Ayarları Kopyalayın:** `appsettings.Example.json` dosyasını referans alarak kendi yerel ortamınız için bir `appsettings.json` dosyası oluşturun.
2.  **Veritabanını Hazırlayın:** Terminali açıp veritabanı şablonunu ve tablolarını oluşturmak için migration'ları yerelde uygulayın:
```bash
    dotnet ef database update
    ```
3.  **Projeyi Başlatın:** Projeyi yerel sunucuda ayağa kaldırmak için şu komutu çalıştırın:
```bash
    dotnet run
    ```
4.  Tarayıcınızdan `http://localhost:5030` (veya terminalde görünen yerel port) üzerinden akıllı ulaşım sistemini deneyimleyebilirsiniz.