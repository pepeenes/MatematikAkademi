# Matematik Akademi — DevExpress WinForms Dönem Projesi

**Konu:** Matematiğin kullanım alanları ve kısa tarihi
**Teknoloji:** C# · .NET 10 (WinForms) · DevExpress WinForms v26.2.3 · Entity Framework Core 10 · SQLite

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

## 2. Özellikler

| Bölüm | Açıklama |
|---|---|
| Giriş / Kayıt | Kullanıcı kaydı, şifreler PBKDF2 (SHA-256) + tuz ile saklanır |
| Ana Sayfa | Karşılama bandı, günün matematikçisi, simgeli hızlı erişim kartları, son paylaşımlar, yaklaşan eğitimler |
| Matematiğin Kısa Tarihi | Babil'den Perelman'a 29 olay; dönemlere göre gruplanmış tablo + ayrıntı |
| Kullanım Alanları | 10 alan (fizik, yapay zekâ, kriptografi, tıp, finans...) renkli kutucuklarla |
| Ünlü Matematikçiler | 13 matematikçinin (Arşimet'ten Mirzakhani'ye) hayat hikâyesi ve katkıları; profil kartı |
| Çözülemeyen Problemler | Riemann Hipotezi, P–NP, Goldbach, Collatz... 9 bölümlük belgesel anlatım |
| Konu Anlatımları | 7 ana başlık, 15 alt konu; ağaç yapısında konu anlatımı |
| Testler | 45 soru; karışık sıra, ilerleme çubuğu, sonuçta doğru cevap + açıklama, sonuç kaydı |
| Olimpiyat Soruları | IMO ve klasik yarışma problemlerinden 10 soru; konuya göre filtre, ipucu ve adım adım çözüm |
| Paylaşımlar | Blog / Teorem / Hipotez / Çalışma ekleme, düzenleme, silme, filtreleme, arama |
| Değerlendirme | Doğruluk, Özgünlük, Açıklık (1-5 yıldız) + yorum; kendi paylaşımını puanlayamaz, kişi başı 1 değerlendirme |
| Eğitimler | Eğitim açma, kontenjanlı kayıt, kayıt iptali, katılımcı listesi ve Excel'e aktarma |
| Profil | Kullanıcı bilgileri, paylaşımlar, test sonuçları, verilen/katılınan eğitimler, profil ve şifre güncelleme |

### Kullanılan DevExpress bileşenleri

`XtraForm`, `XtraUserControl`, `AccordionControl` (menü), `LayoutControl` (form düzeni), `GridControl` / `GridView`
(gruplama, sıralama, arama paneli, satır renklendirme, Excel'e aktarma), `TreeList` (konu ağacı), `TileControl`
(kutucuklar), `RatingControl` (yıldızlı puanlama), `XtraTabControl`, `SplitContainerControl`, `GroupControl`,
`PanelControl`, `TextEdit`, `MemoEdit`, `ComboBoxEdit`, `LookUpEdit`, `DateEdit`, `SpinEdit`, `CheckEdit`, `RadioGroup`,
`ProgressBarControl`, `SimpleButton`, `LabelControl`, `XtraMessageBox`, `RepositoryItemHypertextLabel` (biçimli liste satırları), WXI teması (`UserLookAndFeel`),
Türkçe arayüz için `Localizer` ve `GridLocalizer`.

---

## 3. Proje yapısı

```
MatematikAkademi/
├─ Program.cs                 Başlangıç: tema, veritabanı oluşturma, giriş döngüsü
├─ Data/
│  ├─ Entities.cs             Tablolar (User, Topic, Post, Review, Question, TestResult, Course, Enrollment, HistoryEvent, UsageArea)
│  ├─ AppDbContext.cs         EF Core + SQLite bağlantısı, ilişkiler ve benzersiz indeksler
│  ├─ SeedData.cs             Örnek veriler (tarih, kullanım alanları, konular, sorular, kullanıcılar...)
│  └─ SeedContent.cs          Olimpiyat soruları, çözülemeyen problemler, ünlü matematikçiler
├─ Services/AuthService.cs    Giriş, kayıt, şifre özetleme, oturum (Session)
├─ Models/Rows.cs             Grid'lerde gösterilen satır sınıfları
├─ Helpers/
│  ├─ Ui.cs                   Ortak DevExpress kontrol oluşturma metotları
│  ├─ TurkishLocalizer.cs     DevExpress yazılarının Türkçeleştirilmesi (Evet/Hayır, Ara)
│  └─ Theme.cs                Kurum renkleri, menü simgeleri, sayfa başlıkları
├─ Forms/                     Login, Register, Main, PostEdit, PostDetail, Quiz, CourseEdit, ProfileEdit, GridForm
└─ Modules/                   Menüdeki 11 sayfa (Home, History, UsageAreas, Mathematicians, Unsolved, Lessons, Tests, Olympiad, Posts, Courses, Profile)
```

**Veritabanı ilişkileri (özet)**

* User 1–N Post, User 1–N Review, User 1–N Course (eğitmen), User N–N Course (Enrollment üzerinden)
* Post 1–N Review — (PostId, ReviewerId) benzersiz
* Topic kendi kendine ilişkili (ParentId) — ana konu / alt konu; Topic 1–N Question
* User 1–N TestResult

Arayüz, Visual Studio tasarımcısı yerine kodla oluşturulmuştur (her formun kurucu metodunda). Bu sayede tüm
yapı tek bakışta okunabilir. Yeni form eklerken istersen tasarımcıyı da kullanabilirsin.

---

## 4. Kullanılan teknolojiler

| Teknoloji | Sürüm | Görevi |
|---|---|---|
| C# | 14 | Uygulamanın tüm kodu |
| .NET | 10.0 (SDK 10.0.401 ile test edildi) | Çalışma ortamı |
| Windows Forms | .NET 10 | Masaüstü uygulama altyapısı |
| DevExpress WinForms | 26.2.3 (30 günlük deneme) | Arayüz bileşenleri, tema, Excel'e aktarma |
| Entity Framework Core | 10.0 | ORM, Code First veritabanı |
| SQLite | EF Core sağlayıcısı | Kurulum gerektirmeyen tek dosyalık veritabanı |
| PBKDF2 (SHA-256) | .NET kriptografi | Şifrelerin güvenli saklanması |
| Git / GitHub | — | Sürüm kontrolü |

## 5. Geliştirme planı

| Gün | Tarih | Yapılacaklar | Durum |
|---|---|---|---|
| 1 | 12 Aralık | Proje iskeleti, veritabanı ve örnek veriler, giriş/kayıt, ana pencere, **Kısa Tarih** ve **Kullanım Alanları** | ✅ |
| 2 | 13 Aralık | Konu anlatımları (TreeList) ve testler | ✅ |
| 3 | 14 Aralık | Akademik paylaşımlar: blog, teorem, hipotez, çalışma | ✅ |
| 4 | 15 Aralık | Hakem usulü değerlendirme (RatingControl) | ✅ |
| 5 | 16 Aralık | Eğitimler: eğitim açma, kayıt, katılımcı listesi | ✅ |
| 6 | 17 Aralık | Ana sayfa paneli ve profil | ✅ |
| 7 | 18 Aralık | DevExpress ile derleme testi, hata düzeltme, son dokunuşlar | ✅ |

## 6. Test sonucu (7. gün)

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

### Arayüz

Arayüz resmî bir kurum sitesi görünümünde tasarlandı: lacivert üst bant ve altın çizgi, simgeli menü (Windows'un Segoe MDL2
simge yazı tipi), her sayfada başlık + altın çizgi + açıklama, alt bilgi şeridi ve ağırbaşlı bir renk paleti.

Daha eski bir sürümle oluşturulmuş veritabanı varsa uygulama açılırken eksik tabloları verileri silmeden ekler
(`AppDbContext.EnsureDatabase`).

## 7. Geliştirme fikirleri

* `ChartControl` ile test başarı grafiği (profil sayfasına)
* `XtraReport` ile test sonucu veya katılım belgesi PDF çıktısı
* Yöneticinin konu ve soru ekleyebildiği bir yönetim paneli
* Paylaşımlara yorum yanıtlama, kategori bazlı en yüksek puanlı paylaşımlar listesi
* Formülleri daha güzel göstermek için `RichEditControl`
