# 🎮 SteamDB — Dijital Oyun Satış & Kütüphane Otomasyonu

Bu proje, **MS SQL Server** ve **C# Windows Forms** teknolojileri kullanılarak geliştirilmiş, Steam benzeri ilişkisel veritabanı mimarisine sahip tam kapsamlı bir **dijital oyun satış, sipariş ve kütüphane yönetim otomasyonu**dur.

Veri Tabanı Yönetim Sistemleri (VTYS) dersi kapsamında geliştirilen bu projede; ilişkisel tablo tasarımı, veri bütünlüğü kuralları, otomatik çalışan **Trigger** mekanizmaları, **Stored Procedure** yapıları ve kullanıcı dostu masaüstü arayüzü tek bir çatı altında birleştirilmiştir.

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
  - [Formlar ve İşlevleri](#formlar-ve-işlevleri)
- [Proje Klasör Yapısı](#-proje-klasör-yapısı)
- [Kurulum ve Çalıştırma](#-kurulum-ve-çalıştırma)
- [Trigger Test Senaryoları (Canlı Demo)](#-trigger-test-senaryoları-canlı-demo)

---

## ✨ Proje Özellikleri
- **İlişkisel Veritabanı Tasarımı:** Primary Key ve Foreign Key bağlantılarıyla yapılandırılmış 12 adet tablo.
- **Otomatik Stok Yönetimi:** Sipariş silindiğinde ilgili oyunun anahtar (key) stoğunu otomatik geri iade eden `AFTER DELETE` trigger'ı.
- **Veri Bütünlüğü Koruması:** Satışı gerçekleşmiş oyunların sistemden yanlışlıkla silinmesini engelleyen `INSTEAD OF DELETE` trigger'ı.
- **Çoklu Ekran Desteği:** Kullanıcı, oyun, sipariş ve kütüphane/yorum süreçlerini ayrı formlarda yöneten düzenli masaüstü arayüzü.
- **Taşınabilir Kurulum:** `SteamDB.sql` dosyası tek seferde çalıştırılarak tüm şema, prosedürler, trigger'lar ve örnek veriler eksiksiz ayağa kaldırılabilir.

---

## 🛠 Kullanılan Teknolojiler
- **Veritabanı:** Microsoft SQL Server (SSMS - SQL Server Management Studio)
- **Backend / Masaüstü Arayüz:** C# (.NET Framework, Windows Forms)
- **Veri Erişimi:** ADO.NET (`SqlConnection`, `SqlCommand`, `SqlDataAdapter`)
- **Versiyon Kontrol:** Git & GitHub

---

## 🗄 Veritabanı Mimarisi (MS SQL Server)

Veritabanı script'i (`SteamDB.sql`), tüm tabloları, ilişkileri, indeksleri, trigger'ları, saklı yordamları (stored procedures) ve örnek kayıtları (`Schema and data`) içerecek şekilde dışa aktarılmıştır.

### Tablolar ve Görevleri

| Tablo Adı | Açıklama |
| :--- | :--- |
| `Table_Admin` | Sistem yöneticisi giriş ve yetki bilgilerini tutar. |
| `Table_User` | Platforma kayıtlı son kullanıcı bilgilerini saklar. |
| `Table_Game` | Oyun adı, fiyat, stok adedi (`stock_key_count`) ve ilişkili kategori/geliştirici bilgilerini barındırır. |
| `Table_Category` | Oyun türlerini/kategorilerini (Aksiyon, RPG, Strateji vb.) tutar. |
| `Table_Developer` | Oyunları geliştiren stüdyo bilgilerini içerir. |
| `Table_Publisher` | Oyunların yayıncı firma bilgilerini saklar. |
| `Table_Platform` | Oyunların desteklediği platformları (PC, Mac vb.) tanımlar. |
| `Table_Country` | Kullanıcı ve firma ülke tanımlarını tutar. |
| `Table_Orders` | Satın alma işlemlerini, sipariş edilen oyun (`game_id`) ve adet (`quantity`) bilgilerini kaydeder. |
| `Table_Library` | Kullanıcıların satın aldığı ve kütüphanesinde bulunan oyunları listeler. |
| `Table_Review` | Kullanıcıların oyunlara yaptığı inceleme ve yorumları tutar. |
| `Table_Wishlist` | Kullanıcıların istek listesine eklediği oyunları takip eder. |

### Veritabanı Diyagramı
Veritabanındaki tüm tablolar arası `1-N` ve ilişkisel bağlantıları gösteren diyagram görseli repo ana dizininde yer almaktadır:

![SteamDB Veritabanı Diyagramı](diyagram.png)

### Trigger'lar (Tetikleyiciler)
Veritabanında iş kurallarını ve veri tutarlılığını korumak için **2 farklı türde** trigger aktif olarak çalışmaktadır. Trigger'lar doğrudan SQL Server üzerinde tetiklendiği için C# tarafında ek bir kod müdahalesine gerek kalmadan otomatik devreye girerler.

#### 1. `trg_Order_Delete_RestoreStock` (`AFTER DELETE` — `Table_Orders`)
`Table_Orders` tablosundan tekli veya toplu sipariş silindiğinde (`DELETE`), silinen satırlardaki oyun adetlerini (`quantity`) `SUM` ve `GROUP BY` kullanarak hesaplar ve `Table_Game` tablosundaki `stock_key_count` sütununa otomatik geri ekler.

```sql
CREATE TRIGGER [dbo].[trg_Order_Delete_RestoreStock]
ON [dbo].[Table_Orders]
AFTER DELETE
AS
BEGIN
    UPDATE g
    SET g.stock_key_count = g.stock_key_count + d.TotalQty
    FROM Table_Game g
    INNER JOIN (
        SELECT game_id, SUM(quantity) AS TotalQty
        FROM deleted
        GROUP BY game_id
    ) d ON g.game_id = d.game_id;
END;


