# Matematik Akademi — DevExpress WinForms Dönem Projesi

**Konu:** Matematiğin kullanım alanları ve kısa tarihi
**Teknoloji:** C# · .NET (WinForms) · DevExpress WinForms · Entity Framework Core · SQLite

Uygulama; matematiğin kısa tarihini ve kullanım alanlarını tanıtır, konu anlatımları ve testlerle öğrenmeyi destekler.
Kullanıcılar blog yazısı, teorem, hipotez ve çalışma paylaşabilir, birbirlerinin paylaşımlarını hakem usulü değerlendirebilir
ve isteyen kullanıcılar eğitim açabilir.

---

## 1. Kurulum

1. **Visual Studio 2022 (güncel sürüm) veya Visual Studio 2026** kurulu olmalı.
   Kurulumda **".NET masaüstü geliştirme"** iş yükü seçili olmalı.
2. **.NET 10 SDK** kurulu olmalı (VS 2026 ile birlikte gelir).
3. **DevExpress 30 günlük deneme sürümü:** devexpress.com → *Free 30-Day Trial* → *Unified Component Installer*
   indir ve kur. Kurulum, deneme lisans anahtarını bilgisayara otomatik olarak ekler.
4. `MatematikAkademi.sln` dosyasını Visual Studio ile aç.
5. NuGet paketleri otomatik yüklenir (DevExpress v26.1'den itibaren paketler nuget.org üzerinden gelir).
6. **F5** ile çalıştır.

**Deneme hesapları**

| Kullanıcı | Şifre | Rol |
|---|---|---|
| demo | Demo123! | Öğrenci |
| ayse | Ayse123! | Akademisyen |
| mehmet | Mehmet123! | Araştırmacı |

Kayıt ekranından yeni kullanıcı da oluşturabilirsin.

### Sık karşılaşılan sorunlar

* **DevExpress sürümü uyuşmuyor / paket bulunamadı:** `MatematikAkademi.csproj` içindeki
  `<DevExpressVersion>26.*</DevExpressVersion>` satırını kurduğun sürümle değiştir (ör. `26.1.6`).
  Kurulu sürümü *Başlat menüsü → DevExpress → Project Converter* veya *Visual Studio → Extensions → DevExpress → About* ile görebilirsin.
* **Bilgisayarında sadece .NET 8 var:** DevExpress v26.2 en az .NET 10 ister. .NET 8 kullanmak zorundaysan
  DevExpress v26.1 kur, csproj'da `net10.0-windows` → `net8.0-windows`, EF Core sürümünü `10.0.*` → `8.0.*` yap.
* **Lisans uyarısı çıkıyor:** DevExpress kurulumunu yaptığın kullanıcı hesabıyla Visual Studio'yu aç; deneme süresi bitmemiş olmalı.
* **Veritabanını sıfırlamak:** `bin\Debug\net10.0-windows\matematik_akademi.db` dosyasını sil; program açılınca örnek verilerle yeniden oluşur.

---

## 2. Geliştirme planı

| Gün | Tarih | Yapılacaklar | Durum |
|---|---|---|---|
| 1 | 12 Aralık | Proje iskeleti, veritabanı ve örnek veriler, giriş/kayıt, ana pencere, **Kısa Tarih** ve **Kullanım Alanları** | ✅ |
| 2 | 13 Aralık | Konu anlatımları (TreeList) ve testler | ✅ |
| 3 | 14 Aralık | Akademik paylaşımlar: blog, teorem, hipotez, çalışma | ✅ |
| 4 | 15 Aralık | Hakem usulü değerlendirme (RatingControl) | ✅ |
| 5 | 16 Aralık | Eğitimler: eğitim açma, kayıt, katılımcı listesi | ✅ |
| 6 | 17 Aralık | Ana sayfa paneli ve profil | ✅ |
| 7 | 18 Aralık | DevExpress ile derleme testi, hata düzeltme, son dokunuşlar | ✅ |

## 3. Test sonucu (7. gün)

Proje DevExpress v26.2.3 ve .NET 10 SDK ile derlendi: **0 hata**. Bütün ekranlar elle denendi: giriş, ana sayfa, kısa tarih,
kullanım alanları, konu anlatımı, test çözme ve sonuç kaydı, paylaşım okuma, değerlendirme, eğitime kayıt ve profil.

Derlemede görülen 2 uyarı (DX1000 / DX1001) DevExpress deneme lisansıyla ilgilidir ve derlemeyi engellemez.
Deneme süresi **1 Ocak 2027**'de biter.

7. günde yapılan düzeltmeler:

* `AppDbContext.cs`: eksik `using System.IO;` eklendi (tek derleme hatası buydu)
* Tarih sütunları artık saatle birlikte gösteriliyor (`dd.MM.yyyy HH:mm`)
* DevExpress'in kendi yazıları Türkçeleştirildi: Evet/Hayır/Tamam/İptal, arama paneli (`Helpers/TurkishLocalizer.cs`)
* Ana sayfa ve kullanım alanları kutucuklarında üst üste binen yazılar düzeltildi
* Kısa tarih tablosunda "Yıl" sütununun, konu ağacında konu adlarının kesilmesi giderildi
* Değerlendirme yorumları birden çok satırda gösteriliyor; kayıtlı olunan eğitim seçiliyken de yeşil görünüyor
