# 🎮 SteamDB — Dijital Oyun Satış & Kütüphane Otomasyonu

![MS SQL Server](https://img.shields.io/badge/Database-MS%20SQL%20Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![C#](https://img.shields.io/badge/Backend-C%23%20Windows%20Forms-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/Framework-.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)

Bu proje, **MS SQL Server** ve **C# Windows Forms** teknolojileri kullanılarak geliştirilmiş, Steam benzeri ilişkisel veritabanı mimarisine sahip tam kapsamlı bir **dijital oyun satış, sipariş, raporlama ve kütüphane yönetim otomasyonu**dur.

Veri Tabanı Yönetim Sistemleri (VTYS) dersi kapsamında geliştirilen bu projede; ilişkisel tablo tasarımı, veri bütünlüğü kuralları, otomatik çalışan **Trigger** mekanizmaları, **Stored Procedure** yapıları (C# tarafında ham SQL sorgusu yazılmadan `CommandType.StoredProcedure` ile çağrılan), **View**, **Index** ve kullanıcı dostu koyu temalı masaüstü arayüzü tek çatı altında birleştirilmiştir.

---

## 📋 İçindekiler
- [Proje Özellikleri](#-proje-özellikleri)
- [Kullanılan Teknolojiler](#-kullanılan-teknolojiler)
- [Veritabanı Mimarisi (MS SQL Server)](#-veritabanı-mimarisi-ms-sql-server)
  - [Tablolar ve Görevleri](#tablolar-ve-görevleri)
  - [Veritabanı Diyagramı](#veritabanı-diyagramı)
  - [Trigger'lar (Tetikleyiciler)](#triggerlar-tetikleyiciler)
  - [Stored Procedure, View ve Index Yapıları](#stored-procedure-view-ve-index-yapıları)
- [C# Windows Forms Uygulaması](#-c-windows-forms-uygulaması)
- [Kurulum ve Çalıştırma](#-kurulum-ve-çalıştırma)

---

## ✨ Proje Özellikleri
- **İlişkisel Veritabanı Tasarımı:** Primary Key ve Foreign Key bağlantılarıyla yapılandırılmış **12 adet tablo**.
- **%100 Stored Procedure Mimarisi:** C# tarafında hiçbir ham `SELECT / INSERT / UPDATE / DELETE` metni (string query) kullanılmaz; tüm işlemler `CommandType.StoredProcedure` ile çalışır.
- **Özel Raporlama Modülü:** En pahalı oyun, en çok satan oyun ve en çok oyun satın alan kullanıcı analizlerini tek tıkla sunan `Form_Raporlar` ekranı.
- **Otomatik Stok Yönetimi:** Sipariş silindiğinde ilgili oyunun anahtar (`key`) stoğunu otomatik geri iade eden `AFTER DELETE` trigger'ı.
- **Veri Bütünlüğü Koruması:** Satışı gerçekleşmiş oyunların yanlışlıkla silinmesini engelleyen `INSTEAD OF DELETE` trigger'ı.
- **Taşınabilir Kurulum:** `SteamDB.sql` script'i tek seferde çalıştırılarak tüm şema, prosedürler, view'lar, index'ler, trigger'lar ve örnek veriler eksiksiz kurulur.

---

## 🛠 Kullanılan Teknolojiler
- **Veritabanı:** Microsoft SQL Server (SSMS - SQL Server Management Studio)
- **Masaüstü Arayüz:** C# (.NET Framework, Windows Forms)
- **Veri Erişimi:** ADO.NET (`SqlConnection`, `SqlCommand`, `SqlDataAdapter`, `CommandType.StoredProcedure`)
- **Versiyon Kontrol:** Git & GitHub

---

## 🗄 Veritabanı Mimarisi (MS SQL Server)

Veritabanı script'i (`SteamDB.sql`), tüm tabloları, ilişkileri, indeksleri, trigger'ları, view'ları, saklı yordamları ve örnek kayıtları (`Schema and data`) içerecek şekilde dışa aktarılmıştır.

### Tablolar ve Görevleri

| Tablo Adı | Açıklama |
| :--- | :--- |
| `Table_Admin` | Sistem yöneticisi giriş ve yetki bilgilerini tutar. |
| `Table_User` | Platforma kayıtlı son kullanıcı bilgilerini ve cüzdan bakiyesini saklar. |
| `Table_Game` | Oyun adı, fiyat, stok adedi (`stock_key_count`) ve ilişkili kategori/geliştirici bilgilerini barındırır. |
| `Table_Category` | Oyun türlerini/kategorilerini (Aksiyon, RPG, FPS, Strateji vb.) tutar. |
| `Table_Developer` | Oyunları geliştiren stüdyo bilgilerini içerir. |
| `Table_Publisher` | Oyunların yayıncı firma bilgilerini saklar. |
| `Table_Platform` | Oyunların desteklediği platformları (Windows, macOS, Linux vb.) tanımlar. |
| `Table_Country` | Kullanıcı ülke ve para birimi tanımlarını tutar. |
| `Table_Orders` | Satın alma işlemlerini, sipariş edilen oyun (`game_id`), adet (`quantity`) ve toplam tutar bilgilerini kaydeder. |
| `Table_Library` | Kullanıcıların satın aldığı oyunları ve oynama sürelerini listeler. |
| `Table_Review` | Kullanıcıların oyunlara yaptığı puanlama ve incelemeleri tutar. |
| `Table_Wishlist` | Kullanıcıların istek listesine eklediği oyunları takip eder. |

### Veritabanı Diyagramı
Veritabanındaki tüm tablolar arası `1-N` ilişkisel bağlantıları gösteren diyagram görseli:

![SteamDB Veritabanı Diyagramı](diyagram.png)

### Trigger'lar (Tetikleyiciler)

#### 1. `trg_Order_Delete_RestoreStock` (`AFTER DELETE` — `Table_Orders`)
`Table_Orders` tablosundan tekli veya toplu sipariş silindiğinde (`DELETE`), silinen satırlardaki oyun adetlerini (`quantity`) `SUM` ve `GROUP BY` kullanarak hesaplar ve `Table_Game` tablosundaki `stock_key_count` sütununa otomatik geri ekler.

#### 2. `trg_Game_InsteadOfDelete` (`INSTEAD OF DELETE` — `Table_Game`)
Bir oyuna ait kayıtlı sipariş varsa, o oyunun sistemden silinmesini engeller ve kullanıcıya uyarı mesajı (`RAISERROR`) döndürerek veri bütünlüğünü korur.

### Stored Procedure, View ve Index Yapıları

#### Özel Raporlama Prosedürleri (C# `Form_Raporlar` & SSMS)
* `sp_Ozel_EnPahaliOyun` — Veritabanındaki en yüksek fiyatlı oyunu getirir.
* `sp_Ozel_EnCokSatanOyun` — Toplam satış adedine göre en çok satan oyunu listeler.
* `sp_Ozel_EnCokSatinAlanKullanici` — Toplamda en çok oyun satın alan kullanıcıyı listeler.
* `sp_Dashboard_Stats` — Ana menüdeki toplam kullanıcı, oyun, sipariş ve ciro istatistiklerini hesaplar.

#### View'lar (Sanal Tablolar)
* `vw_GameDetails` — Oyunların kategori, geliştirici, yayıncı ve platform adlarıyla birleştirilmiş detay görünümü.
* `vw_UserLibraryDetails` — Kullanıcı kütüphanesindeki oyun ve oynama süresi detayları.
* `vw_OrderSummary` — Kullanıcı ve oyun adlarıyla zenginleştirilmiş sipariş özeti.

#### Index'ler (Performans)
* `IX_Game_Title` (`Table_Game.title`)
* `IX_Orders_UserDate` (`Table_Orders.user_id`, `order_date`)
* `IX_User_Username` (`Table_User.username`)

---

## 💻 C# Windows Forms Uygulaması

Tüm formlar koyu Steam temasında tasarlanmış olup veritabanı bağlantısı `App.config` (`SteamBaglanti`) üzerinden yönetilir.

| Form Adı | İşlevi |
| :--- | :--- |
| `Form1` | Yönetici giriş ekranı (`sp_Admin_Login`). |
| `Form_AnaMenu` | Canlı istatistikleri (`sp_Dashboard_Stats`) gösteren ve tüm modüllere geçiş sağlayan ana kontrol paneli. |
| `Form_Oyunlar` | Oyun ekleme, listeleme, güncelleme ve silme işlemleri. |
| `Form_Kullanicilar` | Kullanıcı yönetimi, bakiye ve ülke bilgileri düzenleme. |
| `Form_Siparisler` | Sipariş oluşturma (stok ve bakiye otomatik güncellenir) ve sipariş iptali (trigger ile stok iadesi). |
| `Form_KutuphaneYorum` | Kullanıcı kütüphanesi oynama süresi güncelleme ve oyun inceleme/puanlama ekranı. |
| `Form_Raporlar` | Özel rapor prosedürlerini (`CommandType.StoredProcedure`) tek tıkla çalıştırıp `DataGridView` üzerinde listeleyen raporlama ekranı. |

---

## 🚀 Kurulum ve Çalıştırma
1. `SteamDB.sql` dosyasını **SQL Server Management Studio (SSMS)** üzerinde açıp `F5` ile çalıştırın.
2. Visual Studio'da `SteamOtomasyonu` projesini açın.
3. `App.config` dosyasındaki `SteamBaglanti` satırında `Data Source` bilgisini kendi SQL Server instance adınıza göre güncelleyin.
4. `F5` ile projeyi başlatın (Varsayılan giriş: **`admin` / `admin`**).
