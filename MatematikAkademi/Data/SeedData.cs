using MatematikAkademi.Services;

namespace MatematikAkademi.Data
{
    /// <summary>
    /// Veritabanı ilk kez oluşturulduğunda örnek verileri ekler:
    /// tarih olayları, kullanım alanları, konu anlatımları, test soruları,
    /// örnek kullanıcılar, paylaşımlar, değerlendirmeler ve eğitimler.
    /// </summary>
    public static class SeedData
    {
        public static void Initialize(AppDbContext db)
        {
            if (db.Users.Any()) return; // daha önce doldurulmuş

            db.HistoryEvents.AddRange(GetHistory());
            db.UsageAreas.AddRange(GetUsageAreas());

            var topics = GetTopics();
            db.Topics.AddRange(topics);

            // ---- Örnek kullanıcılar ----
            var demo = CreateUser("demo", "Demo123!", "Deniz Demir", "demo@ornek.com", "Öğrenci",
                "Bilgisayar mühendisliği öğrencisiyim, matematiğe meraklıyım.");
            var ayse = CreateUser("ayse", "Ayse123!", "Dr. Ayşe Yılmaz", "ayse@ornek.com", "Akademisyen",
                "Analiz ve matematik eğitimi alanlarında çalışıyorum.");
            var mehmet = CreateUser("mehmet", "Mehmet123!", "Mehmet Kaya", "mehmet@ornek.com", "Araştırmacı",
                "Sayılar teorisi ve kombinatorik ile ilgileniyorum.");
            db.Users.AddRange(demo, ayse, mehmet);

            Topic T(string name) => topics.SelectMany(t => t.Children).First(t => t.Name == name);

            // ---- Örnek paylaşımlar ----
            var p1 = new Post
            {
                Author = ayse, Topic = T("Asal Sayılar"), Type = PostType.Teorem,
                Title = "Asal sayıların sonsuzluğu (Öklid'in kanıtı)",
                Abstract = "Asal sayıların sonsuz çoklukta olduğunu gösteren, MÖ 300 civarına dayanan klasik bir olmayana ergi kanıtı.",
                Content =
                    "TEOREM: Sonsuz sayıda asal sayı vardır.\r\n\r\n" +
                    "KANIT (Olmayana ergi): Asal sayıların sonlu olduğunu varsayalım ve hepsi p1, p2, ..., pn olsun.\r\n" +
                    "N = p1 · p2 · ... · pn + 1 sayısını düşünelim.\r\n" +
                    "N sayısı p1, p2, ..., pn asallarının hiçbirine tam bölünmez; çünkü her birine bölümünden kalan 1'dir.\r\n" +
                    "Her doğal sayı (1'den büyük) en az bir asal böleni olduğundan, N'nin listede olmayan bir asal böleni vardır.\r\n" +
                    "Bu, tüm asalları listelediğimiz varsayımıyla çelişir. O halde asal sayılar sonsuzdur. ∎\r\n\r\n" +
                    "NOT: N'nin kendisinin asal olması gerekmez. Örneğin 2·3·5·7·11·13 + 1 = 30031 = 59 · 509.",
                Keywords = "asal sayılar, Öklid, olmayana ergi",
                CreatedAt = DateTime.Now.AddDays(-12)
            };
            var p2 = new Post
            {
                Author = mehmet, Topic = T("Asal Sayılar"), Type = PostType.Hipotez,
                Title = "Goldbach Sanısı üzerine küçük sayısal gözlemler",
                Abstract = "2'den büyük her çift sayının iki asalın toplamı olduğunu söyleyen açık problem ve küçük sayılar için yapılan denemeler.",
                Content =
                    "HİPOTEZ (Goldbach, 1742): 2'den büyük her çift doğal sayı iki asal sayının toplamı olarak yazılabilir.\r\n\r\n" +
                    "Bu ifade bugün hâlâ kanıtlanmamış bir sanıdır; bilgisayarlarla çok büyük sayılara kadar doğrulanmıştır.\r\n\r\n" +
                    "Gözlemler:\r\n" +
                    "4 = 2 + 2\r\n6 = 3 + 3\r\n8 = 3 + 5\r\n10 = 3 + 7 = 5 + 5\r\n100 = 3 + 97 = 11 + 89 = 17 + 83 = ...\r\n\r\n" +
                    "Soru: Bir çift sayının kaç farklı şekilde iki asalın toplamı olarak yazılabildiği (Goldbach bölüşüm sayısı) " +
                    "sayı büyüdükçe genel olarak artıyor gibi görünüyor. Bu artışın hızı hakkında yorumlarınızı bekliyorum.",
                Keywords = "Goldbach, asal sayılar, açık problem",
                CreatedAt = DateTime.Now.AddDays(-8)
            };
            var p3 = new Post
            {
                Author = demo, Topic = null, Type = PostType.Blog,
                Title = "Bir yazılımcı adayı olarak matematiği nerede kullanıyorum?",
                Abstract = "Algoritmalardan oyun geliştirmeye, günlük kodlama işlerinde karşıma çıkan matematik.",
                Content =
                    "Programlamaya başladığımda matematiğe pek ihtiyacım olmayacağını düşünüyordum. Yanılmışım.\r\n\r\n" +
                    "• Algoritma analizi: Bir döngünün kaç kez çalıştığını hesaplamak doğrudan toplam sembolü (Σ) bilgisi istiyor.\r\n" +
                    "• Oyun geliştirme: Karakterin hareketi vektörler, dönüşler ise trigonometri demek.\r\n" +
                    "• Veritabanları: İlişkisel model, kümeler teorisine dayanıyor.\r\n" +
                    "• Şifreleme: HTTPS'in arkasında modüler aritmetik ve asal sayılar var.\r\n\r\n" +
                    "Sizce yazılımcılar için en önemli matematik konusu hangisi?",
                Keywords = "yazılım, algoritma, günlük hayat",
                CreatedAt = DateTime.Now.AddDays(-5)
            };
            var p4 = new Post
            {
                Author = ayse, Topic = T("Türev"), Type = PostType.Calisma,
                Title = "Türev kavramının dinamik geometri yazılımlarıyla öğretimi: Bir çalışma önerisi",
                Abstract = "Lise öğrencilerinde türevin 'teğet eğimi' anlamını kavratmak için görsel etkinliklere dayalı bir ders tasarımı önerisi.",
                Content =
                    "AMAÇ: Öğrencilerin türevi yalnızca kural ezberi olarak değil, değişim oranı ve teğet eğimi olarak anlamalarını sağlamak.\r\n\r\n" +
                    "YÖNTEM (önerilen):\r\n" +
                    "1. Ön test ile öğrencilerin türev kavramına dair düşünceleri belirlenir.\r\n" +
                    "2. Dinamik geometri yazılımında kesen doğrunun, iki nokta birbirine yaklaştıkça teğete dönüştüğü gösterilir.\r\n" +
                    "3. Öğrenciler farklı fonksiyonlar için eğimi tahmin edip kurallarla karşılaştırır.\r\n" +
                    "4. Son test ve görüşmelerle kavramsal değişim incelenir.\r\n\r\n" +
                    "BEKLENEN KATKI: Görselleştirmenin limit ve türev arasındaki bağı kurmayı kolaylaştırması.\r\n\r\n" +
                    "Bu bir çalışma önerisidir; yöntem hakkındaki eleştirilere açığım.",
                Keywords = "matematik eğitimi, türev, görselleştirme",
                CreatedAt = DateTime.Now.AddDays(-3)
            };
            var p5 = new Post
            {
                Author = mehmet, Topic = T("Üçgenler ve Pisagor Teoremi"), Type = PostType.Teorem,
                Title = "Pisagor teoreminin alan yöntemiyle kanıtı",
                Abstract = "Kenarı (a+b) olan bir kare içine yerleştirilen dört eş dik üçgen ile yapılan klasik kanıt.",
                Content =
                    "TEOREM: Dik kenarları a, b ve hipotenüsü c olan dik üçgende a² + b² = c².\r\n\r\n" +
                    "KANIT: Kenar uzunluğu (a + b) olan bir kare çizelim. İçine, dik kenarları a ve b olan dört eş dik üçgeni,\r\n" +
                    "hipotenüsleri içeride bir kare oluşturacak biçimde yerleştirelim. İçteki şeklin kenarı c olan bir kare olduğu gösterilebilir.\r\n\r\n" +
                    "Büyük karenin alanı iki şekilde hesaplanır:\r\n" +
                    "(a + b)² = 4 · (a·b / 2) + c²\r\n" +
                    "a² + 2ab + b² = 2ab + c²\r\n" +
                    "a² + b² = c²  ∎",
                Keywords = "Pisagor, geometri, kanıt",
                CreatedAt = DateTime.Now.AddDays(-1)
            };
            db.Posts.AddRange(p1, p2, p3, p4, p5);

            db.Reviews.AddRange(
                new Review { Post = p1, Reviewer = mehmet, Accuracy = 5, Originality = 3, Clarity = 5, Comment = "Kanıt eksiksiz; 30031 örneği çok yerinde." },
                new Review { Post = p1, Reviewer = demo, Accuracy = 5, Originality = 4, Clarity = 4, Comment = "Olmayana ergi yöntemini bununla daha iyi anladım." },
                new Review { Post = p2, Reviewer = ayse, Accuracy = 4, Originality = 4, Clarity = 4, Comment = "Hardy–Littlewood tahminine de bakmanızı öneririm." },
                new Review { Post = p5, Reviewer = ayse, Accuracy = 4, Originality = 3, Clarity = 5, Comment = "İçteki şeklin kare olduğunun gerekçesi biraz daha açılabilir." }
            );

            // ---- Örnek eğitimler ----
            var c1 = new Course
            {
                Instructor = ayse, Topic = T("Türev"),
                Title = "Türev ve İntegrale Giriş Atölyesi",
                Description = "Limit kavramından başlayarak türev ve integralin temel fikirlerini görsel örneklerle işleyeceğiz. Lise 12 ve üniversite 1. sınıf öğrencileri için uygundur.",
                StartDate = DateTime.Today.AddDays(10).AddHours(19),
                DurationMinutes = 90, Capacity = 30,
                Location = "Çevrim içi (bağlantı kayıt olanlara gönderilecek)"
            };
            var c2 = new Course
            {
                Instructor = mehmet, Topic = T("Asal Sayılar"),
                Title = "Sayılar Teorisine Giriş Semineri",
                Description = "Bölünebilme, asal sayılar, modüler aritmetik ve şifrelemedeki kullanımları.",
                StartDate = DateTime.Today.AddDays(20).AddHours(14),
                DurationMinutes = 120, Capacity = 20,
                Location = "Mühendislik Fakültesi, Seminer Salonu B-102"
            };
            db.Courses.AddRange(c1, c2);
            db.Enrollments.Add(new Enrollment { Course = c1, User = demo });
            db.Enrollments.Add(new Enrollment { Course = c2, User = ayse });

            db.SaveChanges();
        }

        private static User CreateUser(string userName, string password, string fullName, string email, string title, string bio)
        {
            var (hash, salt) = PasswordHasher.Hash(password);
            return new User
            {
                UserName = userName, FullName = fullName, Email = email, Title = title, Bio = bio,
                PasswordHash = hash, PasswordSalt = salt
            };
        }

        // =====================================================================
        //  MATEMATİĞİN KISA TARİHİ
        // =====================================================================
        private const string Era1 = "1. Antik Çağ (MÖ 3000 – MS 500)";
        private const string Era2 = "2. Orta Çağ ve İslam Dünyası (500 – 1450)";
        private const string Era3 = "3. Rönesans ve Bilimsel Devrim (1450 – 1700)";
        private const string Era4 = "4. Aydınlanma ve 19. Yüzyıl (1700 – 1900)";
        private const string Era5 = "5. Modern Matematik (1900 – Günümüz)";

        private static HistoryEvent H(string era, string year, int sortYear, string title, string person, string desc) =>
            new HistoryEvent { Era = era, YearText = year, SortYear = sortYear, Title = title, Person = person, Description = desc };

        private static List<HistoryEvent> GetHistory() => new()
        {
            H(Era1, "MÖ ~1800", -1800, "60 tabanlı sayı sistemi ve Plimpton 322 tableti", "Babilliler",
                "Babilliler 60 tabanlı, basamak değerli bir sayı sistemi kullandı. Bugün bir saati 60 dakikaya, bir çemberi 360 dereceye bölmemiz bu mirastan gelir. " +
                "Plimpton 322 kil tableti, Pisagor üçlülerine benzeyen sayı listeleri içerir ve Babillilerin dik üçgen ilişkilerini bildiğini gösterir."),
            H(Era1, "MÖ ~1650", -1650, "Rhind Papirüsü", "Mısırlılar (Ahmes)",
                "Katip Ahmes'in kopyaladığı Rhind Papirüsü; kesirler, alan ve hacim hesapları, ekmek ve bira paylaştırma gibi pratik problemler içerir. " +
                "Mısırlılar özellikle birim kesirler (1/n) ile çalışmış, Nil taşkınlarından sonra arazi ölçümünde geometriyi kullanmıştır."),
            H(Era1, "MÖ ~530", -530, "Sayılar ve Pisagor okulu", "Pisagor",
                "Pisagor ve öğrencileri sayıları evrenin temeli olarak gördü. Dik üçgende a² + b² = c² bağıntısı onun adıyla anılır; " +
                "ilişki daha önce Babilliler tarafından da biliniyordu, ancak Pisagorcular genel bir ispat fikrini öne çıkardı. √2'nin rasyonel olmadığının keşfi de bu okula atfedilir."),
            H(Era1, "MÖ ~300", -300, "Elementler: Aksiyomatik yöntem", "Öklid",
                "Öklid'in 13 kitaptan oluşan Elementler eseri, birkaç temel aksiyomdan yola çıkarak teoremleri mantıksal olarak ispatlar. " +
                "Yaklaşık 2000 yıl boyunca ders kitabı olarak okutuldu. Asal sayıların sonsuzluğunun ispatı da bu eserdedir."),
            H(Era1, "MÖ ~250", -250, "π'nin yaklaşık hesabı ve tüketme yöntemi", "Arşimet",
                "Arşimet, çembere iç ve dış çokgenler çizerek π sayısının 3 10/71 ile 3 1/7 arasında olduğunu gösterdi. " +
                "Alan ve hacim hesaplarında kullandığı 'tüketme yöntemi', integral hesabın öncüsü sayılır."),
            H(Era1, "MS ~250", 250, "Arithmetica: Cebirsel semboller", "Diophantus",
                "İskenderiyeli Diophantus, denklemleri kısaltmalar ve sembollerle yazmaya başladı. Tam sayı çözümleri aranan denklemlere bugün 'Diofant denklemleri' denir."),

            H(Era2, "628", 628, "Sıfırın bir sayı olarak kuralları", "Brahmagupta",
                "Hint matematikçi Brahmagupta, sıfırı bir sayı olarak ele alıp sıfır ve negatif sayılarla toplama, çıkarma, çarpma kurallarını yazdı. " +
                "Bugün kullandığımız onluk basamak sistemi Hindistan'da gelişti ve İslam dünyası aracılığıyla yayıldı."),
            H(Era2, "~820", 820, "Cebirin doğuşu", "Harezmi",
                "Bağdat'taki Beytü'l-Hikme'de çalışan Harezmi, 'el-Kitâbü'l-Muhtasar fî Hisâbi'l-Cebr ve'l-Mukâbele' adlı eserinde denklemleri sistemli biçimde çözdü. " +
                "'Cebir' kelimesi bu eserin adından, 'algoritma' kelimesi ise Harezmi'nin Latince adından (Algoritmi) gelir."),
            H(Era2, "~1070", 1070, "Kübik denklemlerin geometrik çözümü", "Ömer Hayyam",
                "Şair olarak da tanınan Ömer Hayyam, üçüncü dereceden denklemleri sınıflandırdı ve konik kesitlerin kesişimiyle geometrik olarak çözdü. " +
                "Ayrıca çok hassas bir takvim (Celali takvimi) hazırlanmasında görev aldı."),
            H(Era2, "1202", 1202, "Liber Abaci ve Hint-Arap rakamları", "Fibonacci",
                "Pisalı Leonardo (Fibonacci), Kuzey Afrika'da öğrendiği Hint-Arap rakamlarını Liber Abaci ile Avrupa'ya tanıttı. " +
                "Kitaptaki tavşan problemi, her terimin önceki iki terimin toplamı olduğu Fibonacci dizisini (1, 1, 2, 3, 5, 8, ...) ortaya çıkarır."),
            H(Era2, "1424", 1424, "π'nin 16 ondalık basamağa hesaplanması", "Cemşid el-Kâşî",
                "Uluğ Bey'in Semerkant'taki rasathanesinde çalışan el-Kâşî, π'yi 16 ondalık basamak doğrulukla hesapladı; bu rekor yaklaşık 180 yıl kırılamadı. " +
                "Ondalık kesirlerin kullanımını da yaygınlaştırdı. Aynı ekipten Ali Kuşçu daha sonra İstanbul'da matematik ve astronomi öğretti."),

            H(Era3, "1545", 1545, "Ars Magna: Kübik ve dördüncü derece denklemler", "Cardano, Tartaglia, Ferrari",
                "Cardano'nun Ars Magna kitabı, üçüncü ve dördüncü dereceden denklemlerin genel çözüm yöntemlerini yayımladı. " +
                "Bu çözümlerde negatif sayıların karekökleri ortaya çıktı ve karmaşık sayılara giden yol açıldı."),
            H(Era3, "1614", 1614, "Logaritma", "John Napier",
                "Napier'in bulduğu logaritma, çarpma ve bölme işlemlerini toplama ve çıkarmaya indirgeyerek astronomik hesapları büyük ölçüde hızlandırdı. " +
                "Hesap cetveli (sürgülü cetvel) bu fikre dayanır."),
            H(Era3, "1637", 1637, "Analitik geometri", "René Descartes",
                "Descartes, La Géométrie eserinde noktaları sayı çiftleriyle (koordinatlarla) ifade ederek cebir ile geometriyi birleştirdi. " +
                "Bugün kullandığımız 'Kartezyen koordinat sistemi' onun adını taşır. Pierre de Fermat da benzer fikirleri bağımsız olarak geliştirdi."),
            H(Era3, "1654", 1654, "Olasılık teorisinin temelleri", "Blaise Pascal, Pierre de Fermat",
                "Yarıda kalan bir şans oyununda payların nasıl bölüşüleceği sorusu üzerine Pascal ile Fermat arasındaki mektuplaşma, olasılık teorisinin başlangıcı kabul edilir."),
            H(Era3, "1665 – 1687", 1670, "Diferansiyel ve integral hesap", "Isaac Newton, Gottfried Leibniz",
                "Newton ve Leibniz birbirlerinden bağımsız olarak türev ve integrali geliştirdi. Newton bu araçları hareket ve kütleçekim yasalarında kullandı (Principia, 1687). " +
                "Bugün kullandığımız dx ve ∫ gösterimleri Leibniz'e aittir."),

            H(Era4, "1748", 1748, "Fonksiyon kavramı ve Euler özdeşliği", "Leonhard Euler",
                "Tarihin en üretken matematikçilerinden Euler; f(x), e, i, π gösterimlerini yaygınlaştırdı. " +
                "e^(iπ) + 1 = 0 özdeşliği matematiğin en önemli beş sabitini tek bir eşitlikte birleştirir. Königsberg köprüleri problemiyle çizge teorisini de başlattı."),
            H(Era4, "1801", 1801, "Disquisitiones Arithmeticae", "Carl Friedrich Gauss",
                "'Matematikçilerin prensi' Gauss, sayılar teorisini modern bir disiplin haline getirdi ve modüler aritmetiği sistemleştirdi. " +
                "Normal dağılım, en küçük kareler yöntemi ve cebirin temel teoremi üzerine çalışmaları da vardır."),
            H(Era4, "1832", 1832, "Grup teorisi", "Évariste Galois",
                "20 yaşında hayatını kaybeden Galois, beşinci ve daha yüksek dereceden denklemlerin neden genel bir kök formülü olmadığını açıklayan fikirleri geliştirdi. " +
                "Bu çalışmalar grup teorisinin ve soyut cebirin temelini oluşturdu."),
            H(Era4, "1854 – 1859", 1854, "Riemann geometrisi ve Riemann Hipotezi", "Bernhard Riemann",
                "Riemann, eğri uzayların geometrisini tanımladı; bu geometri sonradan Einstein'ın genel görelilik kuramının dili oldu. " +
                "1859'da asal sayıların dağılımıyla ilgili ortaya attığı Riemann Hipotezi, bugün hâlâ çözülemeyen en ünlü problemlerden biridir."),
            H(Era4, "1874", 1874, "Küme teorisi ve sonsuzluğun boyutları", "Georg Cantor",
                "Cantor, farklı büyüklükte sonsuzluklar olduğunu gösterdi: Doğal sayılar sayılabilir sonsuzken, reel sayılar sayılamaz sonsuzdur. " +
                "Küme teorisi modern matematiğin ortak dili haline geldi."),

            H(Era5, "1900", 1900, "Hilbert'in 23 problemi", "David Hilbert",
                "Paris'teki Uluslararası Matematikçiler Kongresi'nde Hilbert, yeni yüzyılda çözülmesi gereken 23 problemi açıkladı. " +
                "Bu liste 20. yüzyıl matematik araştırmalarına yön verdi."),
            H(Era5, "1931", 1931, "Eksiklik teoremleri", "Kurt Gödel",
                "Gödel, aritmetiği içeren tutarlı her biçimsel sistemde doğru olduğu halde o sistem içinde ispatlanamayan önermeler bulunduğunu gösterdi. " +
                "Bu sonuç matematiğin temelleri hakkındaki düşünceyi kökten değiştirdi."),
            H(Era5, "1936", 1936, "Turing makinesi ve hesaplanabilirlik", "Alan Turing",
                "Turing, hesaplamanın matematiksel bir modelini (Turing makinesi) tanımladı ve bazı problemlerin hiçbir algoritmayla çözülemeyeceğini gösterdi. " +
                "Bu çalışma bilgisayar biliminin kuramsal temelidir."),
            H(Era5, "1941", 1941, "Arf değişmezi", "Cahit Arf",
                "Türk matematikçi Cahit Arf, ikinci dereceden formlar üzerine çalışmasında bugün 'Arf değişmezi' olarak bilinen kavramı tanımladı. " +
                "Bu kavram cebir ve topolojide önemli uygulamalar buldu. Arf'ın portresi 10 TL banknotunda yer almıştır."),
            H(Era5, "1948", 1948, "Bilgi teorisi", "Claude Shannon",
                "Shannon, bilginin matematiksel olarak ölçülebileceğini gösterdi ve 'bit' kavramını temel aldı. " +
                "Veri sıkıştırma, hata düzeltme kodları ve tüm dijital iletişim bu teoriye dayanır."),
            H(Era5, "1976", 1976, "Dört renk teoreminin bilgisayarla ispatı", "Kenneth Appel, Wolfgang Haken",
                "Her düzlemsel haritanın komşu bölgeler farklı renkte olacak şekilde dört renkle boyanabileceği, bilgisayar yardımıyla ispatlandı. " +
                "Bilgisayar destekli ilk büyük ispat olarak 'ispat nedir?' tartışmasını başlattı."),
            H(Era5, "1994", 1994, "Fermat'nın Son Teoremi'nin ispatı", "Andrew Wiles",
                "Fermat'nın 1637'de bir kitabın kenarına not ettiği, n > 2 için xⁿ + yⁿ = zⁿ denkleminin pozitif tam sayı çözümü olmadığı iddiası, " +
                "yaklaşık 350 yıl sonra Andrew Wiles tarafından ispatlandı."),
            H(Era5, "2003", 2003, "Poincaré Sanısı'nın ispatı", "Grigori Perelman",
                "Milenyum Problemleri'nden biri olan Poincaré Sanısı'nı Perelman ispatladı. Perelman hem Fields Madalyası'nı hem de 1 milyon dolarlık ödülü reddetti."),
        };

        // =====================================================================
        //  KULLANIM ALANLARI
        // =====================================================================
        private static List<UsageArea> GetUsageAreas()
        {
            int i = 0;
            UsageArea U(string name, string shortText, string color, string desc, string examples) =>
                new UsageArea { Name = name, ShortText = shortText, ColorHex = color, Description = desc, Examples = examples, SortOrder = i++ };

            return new List<UsageArea>
            {
                U("Fizik ve Mühendislik", "Doğa yasalarının dili", "#3F51B5",
                    "Fizik yasaları denklemlerle ifade edilir. Hareket, elektrik, ısı ve dalgalar diferansiyel denklemlerle modellenir. " +
                    "Mühendisler köprü, bina, uçak ve elektrik devrelerini tasarlarken bu modelleri kullanır.",
                    "• Newton'un hareket yasaları (F = m·a)\r\n• Köprü ve binalarda statik hesaplar\r\n• Elektrik devrelerinde karmaşık sayılar\r\n• Sinyal işlemede Fourier dönüşümü"),
                U("Bilgisayar Bilimi ve Yapay Zekâ", "Algoritmalar, veri ve öğrenme", "#009688",
                    "Bilgisayarlar ikili (binary) sayı sistemi ve mantık üzerine kuruludur. Algoritmaların hızı matematiksel olarak analiz edilir. " +
                    "Yapay zekâ modelleri lineer cebir, olasılık ve türev (optimizasyon) kullanarak öğrenir.",
                    "• Algoritma karmaşıklığı (Big-O)\r\n• Yapay sinir ağlarında matris çarpımı\r\n• Gradyan inişi ile öğrenme (türev)\r\n• Bilgisayar grafiklerinde vektörler ve dönüşümler"),
                U("Kriptografi ve Siber Güvenlik", "Şifrelerin arkasındaki sayılar", "#E91E63",
                    "İnternette güvenli iletişim, sayılar teorisine dayanır. RSA gibi şifreleme yöntemleri, büyük sayıları asal çarpanlarına ayırmanın zorluğundan yararlanır.",
                    "• RSA şifreleme (asal sayılar, modüler aritmetik)\r\n• Eliptik eğri kriptografisi\r\n• Özet (hash) fonksiyonları\r\n• Kripto paralar ve dijital imzalar"),
                U("Ekonomi ve Finans", "Faiz, risk ve karar", "#FF9800",
                    "Faiz hesapları üstel fonksiyonlarla, riskler olasılık ve istatistikle modellenir. Şirketler kârı en büyük, maliyeti en küçük yapmak için optimizasyon kullanır.",
                    "• Bileşik faiz ve kredi taksitleri\r\n• Borsa ve risk analizi\r\n• Arz-talep modelleri\r\n• Oyun teorisi ile strateji analizi"),
                U("Tıp ve Biyoloji", "Sağlıkta modeller ve görüntüler", "#4CAF50",
                    "Salgınların yayılması diferansiyel denklemlerle tahmin edilir. Tomografi (BT) ve MR cihazları ölçümlerden görüntü oluşturmak için ileri matematik kullanır. " +
                    "İlaç denemelerinin sonuçları istatistikle değerlendirilir.",
                    "• Salgın modelleri (SIR modeli)\r\n• Tomografide Radon dönüşümü\r\n• Klinik araştırmalarda istatistik\r\n• DNA dizilerinin analizi"),
                U("İstatistik ve Veri Bilimi", "Veriden anlam çıkarmak", "#673AB7",
                    "Anketler, seçim tahminleri, hava durumu ve kalite kontrol istatistik ile yapılır. Veri bilimi büyük veri yığınlarından örüntüler çıkarır.",
                    "• Ortalama, medyan, standart sapma\r\n• Regresyon ile tahmin\r\n• Hipotez testleri\r\n• Öneri sistemleri (film, müzik önerileri)"),
                U("Navigasyon ve Uzay", "GPS'ten roketlere", "#00BCD4",
                    "GPS alıcısı en az dört uydudan gelen sinyallerin sürelerini kullanarak konumunu hesaplar. Uyduların ve roketlerin yörüngeleri matematiksel olarak hesaplanır.",
                    "• GPS'te üçgenleme ve zaman düzeltmeleri\r\n• Uydu yörüngeleri (Kepler yasaları)\r\n• Harita projeksiyonları\r\n• Rota optimizasyonu"),
                U("Mimarlık ve Sanat", "Oran, simetri ve estetik", "#795548",
                    "Mimarlar geometri ve oranları hem sağlamlık hem de estetik için kullanır. Sanatta perspektif, simetri ve altın oran gibi kavramlar öne çıkar.",
                    "• Mimar Sinan eserlerinde kubbe geometrisi\r\n• Perspektif çizimi\r\n• İslam sanatında geometrik desenler\r\n• Fraktal sanatı"),
                U("Müzik", "Frekanslar ve ritim", "#9C27B0",
                    "Notalar arasındaki ilişkiler frekans oranlarıyla açıklanır. Bir oktav yukarıdaki notanın frekansı iki katıdır. Dijital müzik ise sinyal işleme ile kaydedilir.",
                    "• Frekans oranları ve akort\r\n• Ritimde kesirler (4/4, 3/4 ölçü)\r\n• MP3 sıkıştırmada Fourier analizi"),
                U("Günlük Yaşam", "Alışverişten yemek tarifine", "#607D8B",
                    "Bütçe yapmak, indirim hesaplamak, tarif ölçülerini ayarlamak, yolculuk süresini tahmin etmek gibi günlük işlerin tamamı matematiğe dayanır.",
                    "• Yüzde ve indirim hesapları\r\n• Bütçe planlama\r\n• Tarif ölçülerini orantıyla değiştirme\r\n• Hız-zaman-yol hesapları"),
            };
        }

        // =====================================================================
        //  KONU ANLATIMLARI VE TEST SORULARI
        // =====================================================================
        private static Question Q(string text, string a, string b, string c, string d, string correct, string explanation) =>
            new Question { Text = text, OptionA = a, OptionB = b, OptionC = c, OptionD = d, CorrectOption = correct, Explanation = explanation };

        private static Topic Parent(string name, int order, string summary) =>
            new Topic { Name = name, SortOrder = order, Summary = summary, Content = summary, Level = "" };

        private static Topic Leaf(Topic parent, string name, int order, string level, string summary, string content, params Question[] questions)
        {
            var t = new Topic { Parent = parent, Name = name, SortOrder = order, Level = level, Summary = summary, Content = content };
            t.Questions.AddRange(questions);
            parent.Children.Add(t);
            return t;
        }

        private static List<Topic> GetTopics()
        {
            // ---------------- SAYILAR VE ARİTMETİK ----------------
            var sayilar = Parent("Sayılar ve Aritmetik", 1,
                "Sayılar matematiğin en temel yapı taşıdır. Bu bölümde bölünebilme, asal sayılar, kesirler ve ondalık sayılar işlenir.\r\n\r\nSoldaki listeden bir alt konu seçin.");

            Leaf(sayilar, "Bölünebilme Kuralları", 1, "Başlangıç",
                "Bir sayının başka bir sayıya kalansız bölünüp bölünmediğini bölme işlemi yapmadan anlamak.",
                "BÖLÜNEBİLME KURALLARI\r\n\r\n" +
                "Bir a tam sayısı b'ye kalansız bölünüyorsa 'a, b ile tam bölünür' denir ve b | a şeklinde yazılır.\r\n\r\n" +
                "• 2 ile bölünebilme: Son basamak çift (0, 2, 4, 6, 8) olmalıdır.\r\n" +
                "• 3 ile bölünebilme: Rakamları toplamı 3'ün katı olmalıdır.  Örnek: 1236 → 1+2+3+6 = 12 ✓\r\n" +
                "• 4 ile bölünebilme: Son iki basamağın oluşturduğu sayı 4'ün katı olmalıdır.  Örnek: 1316 → 16 ✓\r\n" +
                "• 5 ile bölünebilme: Son basamak 0 veya 5 olmalıdır.\r\n" +
                "• 6 ile bölünebilme: Sayı hem 2'ye hem 3'e bölünmelidir.\r\n" +
                "• 9 ile bölünebilme: Rakamları toplamı 9'un katı olmalıdır.  Örnek: 4518 → 4+5+1+8 = 18 ✓\r\n" +
                "• 10 ile bölünebilme: Son basamak 0 olmalıdır.\r\n" +
                "• 11 ile bölünebilme: Sağdan başlayarak rakamlara sırayla +, −, +, ... işaretleri verilir; sonuç 11'in katı olmalıdır.\r\n\r\n" +
                "NEDEN ÇALIŞIR? 10 sayısı 9'a bölündüğünde 1 kalanını verir. Bu yüzden her basamak değeri (10, 100, 1000...) 9'a bölündüğünde 1 kalır " +
                "ve sayının 9'a bölümünden kalan, rakamları toplamının 9'a bölümünden kalana eşit olur.",
                Q("Aşağıdaki sayılardan hangisi 9 ile tam bölünür?", "1234", "4518", "2023", "7001", "B",
                    "4 + 5 + 1 + 8 = 18 ve 18, 9'un katıdır."),
                Q("Bir sayının 3 ile tam bölünebilmesi için rakamları toplamı ile ilgili hangisi doğrudur?",
                    "3'ün katı olmalıdır", "Çift olmalıdır", "5'ten büyük olmalıdır", "Tek olmalıdır", "A",
                    "3 ile bölünebilme kuralı: Rakamlar toplamı 3'ün katı olmalıdır."),
                Q("Bir sayının 4 ile tam bölünebilmesi için hangisi gerekir?",
                    "Son basamağı 4 olmalı", "Son iki basamağının oluşturduğu sayı 4'ün katı olmalı",
                    "Rakamları toplamı 4'ün katı olmalı", "İlk basamağı çift olmalı", "B",
                    "100, 4'ün katı olduğundan yalnızca son iki basamak belirleyicidir."));

            Leaf(sayilar, "Asal Sayılar", 2, "Başlangıç",
                "Yalnızca 1'e ve kendisine bölünebilen 1'den büyük doğal sayılar.",
                "ASAL SAYILAR\r\n\r\n" +
                "1'den büyük olan ve yalnızca 1'e ve kendisine bölünebilen doğal sayılara asal sayı denir.\r\n" +
                "İlk asal sayılar: 2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, ...\r\n\r\n" +
                "• 2, tek çift asal sayıdır ve en küçük asal sayıdır.\r\n" +
                "• 1 asal sayı değildir.\r\n\r\n" +
                "ARİTMETİĞİN TEMEL TEOREMİ: 1'den büyük her doğal sayı, asal sayıların çarpımı olarak tek bir şekilde yazılabilir.\r\n" +
                "Örnek: 84 = 2 · 2 · 3 · 7 = 2² · 3 · 7\r\n\r\n" +
                "BİR SAYININ ASAL OLUP OLMADIĞINI ANLAMAK: n sayısının √n'den küçük veya eşit asallardan hiçbirine bölünmediğini kontrol etmek yeterlidir.\r\n" +
                "Örnek: 97 için √97 ≈ 9,8 → 2, 3, 5, 7'ye bölünmüyor → 97 asaldır.\r\n\r\n" +
                "ERATOSTHENES KALBURU: 2'den başlayarak her asalın katlarını listeden silersek geriye asal sayılar kalır.\r\n\r\n" +
                "Asal sayıların sonsuz olduğu Öklid tarafından MÖ 300 civarında ispatlanmıştır (Paylaşımlar bölümünde bu ispatı bulabilirsiniz).",
                Q("Aşağıdakilerden hangisi asal sayıdır?", "51", "57", "61", "91", "C",
                    "51 = 3·17, 57 = 3·19, 91 = 7·13. 61 ise yalnızca 1'e ve kendisine bölünür."),
                Q("En küçük asal sayı kaçtır?", "0", "1", "2", "3", "C",
                    "1 asal değildir; en küçük asal sayı 2'dir."),
                Q("84 sayısının asal çarpanlarına ayrılmış biçimi hangisidir?", "2² · 3 · 7", "2 · 3² · 7", "2³ · 3 · 7", "2² · 21", "A",
                    "84 = 4 · 21 = 2² · 3 · 7. (21 asal olmadığı için son seçenek asal çarpanlara ayrılmış değildir.)"));

            Leaf(sayilar, "Kesirler ve Ondalık Sayılar", 3, "Başlangıç",
                "Bütünün parçalarını ifade eden sayılarla işlemler.",
                "KESİRLER VE ONDALIK SAYILAR\r\n\r\n" +
                "a/b biçimindeki sayıya kesir denir (b ≠ 0). a pay, b paydadır.\r\n\r\n" +
                "TOPLAMA - ÇIKARMA: Paydalar eşitlenir, paylar toplanır.\r\n" +
                "   1/2 + 1/3 = 3/6 + 2/6 = 5/6\r\n\r\n" +
                "ÇARPMA: Paylar ve paydalar kendi aralarında çarpılır.\r\n" +
                "   2/3 · 4/5 = 8/15\r\n\r\n" +
                "BÖLME: Birinci kesir, ikincinin ters çevrilmişi ile çarpılır.\r\n" +
                "   (2/3) ÷ (4/9) = 2/3 · 9/4 = 18/12 = 3/2\r\n\r\n" +
                "SADELEŞTİRME: Pay ve payda aynı sayıya bölünür. 18/12 = 3/2\r\n\r\n" +
                "ONDALIK SAYILAR: Paydası 10'un kuvveti olan kesirlerin farklı yazılışıdır.\r\n" +
                "   0,75 = 75/100 = 3/4      0,2 = 2/10 = 1/5\r\n\r\n" +
                "Devirli ondalık sayılar da kesre çevrilebilir: 0,333... = 1/3",
                Q("1/2 + 1/3 işleminin sonucu kaçtır?", "2/5", "5/6", "1/6", "2/6", "B",
                    "Paydalar 6'da eşitlenir: 3/6 + 2/6 = 5/6."),
                Q("0,75 sayısının kesir olarak en sade hali hangisidir?", "3/4", "7/5", "75/10", "4/3", "A",
                    "0,75 = 75/100 = 3/4."),
                Q("(2/3) ÷ (4/9) işleminin sonucu kaçtır?", "8/27", "3/2", "2/3", "4/3", "B",
                    "2/3 · 9/4 = 18/12 = 3/2."));

            // ---------------- CEBİR ----------------
            var cebir = Parent("Cebir", 2,
                "Cebir, bilinmeyenleri harflerle göstererek genel kurallar ve denklemler üzerinde çalışmamızı sağlar. Adını Harezmi'nin eserinden alır.\r\n\r\nSoldaki listeden bir alt konu seçin.");

            Leaf(cebir, "Birinci Dereceden Denklemler", 1, "Başlangıç",
                "ax + b = c biçimindeki denklemlerin çözümü.",
                "BİRİNCİ DERECEDEN BİR BİLİNMEYENLİ DENKLEMLER\r\n\r\n" +
                "ax + b = 0 (a ≠ 0) biçimindeki denklemlerdir. Amaç x'i yalnız bırakmaktır.\r\n\r\n" +
                "TEMEL KURAL: Eşitliğin iki tarafına aynı işlem yapılırsa eşitlik bozulmaz.\r\n\r\n" +
                "Örnek 1:  3x − 7 = 11\r\n" +
                "          3x = 18        (iki tarafa 7 eklendi)\r\n" +
                "           x = 6         (iki taraf 3'e bölündü)\r\n\r\n" +
                "Örnek 2:  2(x + 3) = 4x − 2\r\n" +
                "          2x + 6 = 4x − 2\r\n" +
                "          8 = 2x  →  x = 4\r\n\r\n" +
                "PROBLEM KURMA: 'Bir sayının 3 katının 5 fazlası 20'dir' →  3x + 5 = 20  →  x = 5\r\n\r\n" +
                "KONTROL: Bulunan değeri denklemde yerine koyarak doğruluğunu her zaman kontrol edin.",
                Q("3x − 7 = 11 ise x kaçtır?", "4", "5", "6", "18", "C", "3x = 18 → x = 6."),
                Q("2(x + 3) = 4x − 2 ise x kaçtır?", "2", "3", "4", "5", "C", "2x + 6 = 4x − 2 → 8 = 2x → x = 4."),
                Q("Bir sayının 3 katının 5 fazlası 20 ise bu sayı kaçtır?", "5", "6", "15", "25/3", "A", "3x + 5 = 20 → 3x = 15 → x = 5."));

            Leaf(cebir, "İkinci Dereceden Denklemler", 2, "Orta",
                "ax² + bx + c = 0 denklemleri, diskriminant ve kök formülü.",
                "İKİNCİ DERECEDEN DENKLEMLER\r\n\r\n" +
                "ax² + bx + c = 0  (a ≠ 0)\r\n\r\n" +
                "DİSKRİMİNANT:  Δ = b² − 4ac\r\n" +
                "  • Δ > 0 ise iki farklı gerçek kök vardır.\r\n" +
                "  • Δ = 0 ise iki eşit (çakışık) gerçek kök vardır.\r\n" +
                "  • Δ < 0 ise gerçek kök yoktur (karmaşık kökler vardır).\r\n\r\n" +
                "KÖK FORMÜLÜ:  x = (−b ± √Δ) / (2a)\r\n\r\n" +
                "ÇARPANLARA AYIRMA: x² − 5x + 6 = 0  →  (x − 2)(x − 3) = 0  →  x = 2 veya x = 3\r\n\r\n" +
                "KÖKLER İLE KATSAYILAR ARASINDAKİ BAĞINTI (Vieta):\r\n" +
                "  x₁ + x₂ = −b/a\r\n" +
                "  x₁ · x₂ = c/a\r\n\r\n" +
                "Örnek: x² − 7x + 10 = 0 için kökler toplamı 7, kökler çarpımı 10'dur (kökler 2 ve 5).",
                Q("x² − 5x + 6 = 0 denkleminin kökleri nelerdir?", "2 ve 3", "−2 ve −3", "1 ve 6", "−1 ve 6", "A",
                    "(x − 2)(x − 3) = 0 olduğundan kökler 2 ve 3'tür."),
                Q("ax² + bx + c = 0 denkleminde Δ = b² − 4ac < 0 ise ne söylenebilir?",
                    "İki farklı gerçek kök vardır", "Çakışık iki kök vardır", "Gerçek kök yoktur", "Kökler 0'dır", "C",
                    "Diskriminant negatifse karekök gerçek sayılarda tanımsızdır; gerçek kök yoktur."),
                Q("x² − 7x + 10 = 0 denkleminin kökler çarpımı kaçtır?", "7", "−7", "10", "−10", "C",
                    "Kökler çarpımı c/a = 10/1 = 10 (kökler 2 ve 5)."));

            Leaf(cebir, "Fonksiyonlar", 3, "Orta",
                "Her girdiye tek bir çıktı eşleyen kurallar; bileşke ve ters fonksiyon.",
                "FONKSİYONLAR\r\n\r\n" +
                "A kümesinin her elemanını B kümesinin yalnız bir elemanına eşleyen kurala A'dan B'ye fonksiyon denir: f: A → B\r\n\r\n" +
                "Örnek: f(x) = 2x + 3 ise f(4) = 2·4 + 3 = 11\r\n\r\n" +
                "BİLEŞKE FONKSİYON: (f∘g)(x) = f(g(x))\r\n" +
                "  f(x) = x², g(x) = x + 1 ise (f∘g)(2) = f(g(2)) = f(3) = 9\r\n" +
                "  Dikkat: Genellikle f∘g ≠ g∘f'dir. (g∘f)(2) = g(4) = 5\r\n\r\n" +
                "TERS FONKSİYON: f birebir ve örten ise f⁻¹ vardır ve f(f⁻¹(x)) = x olur.\r\n" +
                "  Bulma yöntemi: y = f(x) yazılır, x yalnız bırakılır, sonra x ile y'nin yeri değiştirilir.\r\n" +
                "  f(x) = 3x − 6  →  y = 3x − 6  →  x = (y + 6)/3  →  f⁻¹(x) = (x + 6)/3\r\n\r\n" +
                "Fonksiyonlar, bir büyüklüğün diğerine nasıl bağlı olduğunu anlatmanın matematiksel yoludur (örneğin yol = hız · zaman).",
                Q("f(x) = 2x + 3 ise f(4) kaçtır?", "8", "11", "14", "10", "B", "f(4) = 2·4 + 3 = 11."),
                Q("f(x) = x² ve g(x) = x + 1 ise (f∘g)(2) kaçtır?", "5", "9", "4", "6", "B", "g(2) = 3, f(3) = 9."),
                Q("f(x) = 3x − 6 fonksiyonunun tersi hangisidir?", "(x + 6)/3", "(x − 6)/3", "3x + 6", "x/3 − 6", "A",
                    "y = 3x − 6 → x = (y + 6)/3 → f⁻¹(x) = (x + 6)/3."));

            // ---------------- GEOMETRİ ----------------
            var geometri = Parent("Geometri", 3,
                "Geometri; şekiller, uzunluklar, alanlar ve açılarla ilgilenir. Öklid'in Elementler eseri geometrinin binlerce yıllık temelidir.\r\n\r\nSoldaki listeden bir alt konu seçin.");

            Leaf(geometri, "Üçgenler ve Pisagor Teoremi", 1, "Başlangıç",
                "Üçgenin açıları, alanı ve dik üçgende kenar bağıntısı.",
                "ÜÇGENLER VE PİSAGOR TEOREMİ\r\n\r\n" +
                "• Bir üçgenin iç açıları toplamı 180°'dir.\r\n" +
                "• Üçgenin alanı = (taban · yükseklik) / 2\r\n" +
                "• Üçgen eşitsizliği: Herhangi iki kenarın toplamı üçüncü kenardan büyüktür.\r\n\r\n" +
                "PİSAGOR TEOREMİ: Dik üçgende dik kenarlar a ve b, hipotenüs c ise\r\n" +
                "          a² + b² = c²\r\n\r\n" +
                "Örnek: Dik kenarlar 6 ve 8 ise c² = 36 + 64 = 100 → c = 10\r\n\r\n" +
                "ÖZEL DİK ÜÇGENLER (Pisagor üçlüleri): 3-4-5,  5-12-13,  8-15-17,  7-24-25\r\n\r\n" +
                "Tarihçe: Bu bağıntı Babilliler tarafından da biliniyordu; adını genel ispat fikrini öne çıkaran Pisagor okulundan alır. " +
                "Bugün bu teoremin yüzlerce farklı ispatı bilinmektedir.",
                Q("Dik kenarları 6 cm ve 8 cm olan dik üçgenin hipotenüsü kaç cm'dir?", "10", "12", "14", "100", "A",
                    "6² + 8² = 36 + 64 = 100 → hipotenüs = 10."),
                Q("Bir üçgenin iç açıları toplamı kaç derecedir?", "90", "180", "270", "360", "B",
                    "Düzlemde her üçgenin iç açıları toplamı 180°'dir."),
                Q("Tabanı 10 cm, bu tabana ait yüksekliği 6 cm olan üçgenin alanı kaç cm²'dir?", "60", "30", "16", "32", "B",
                    "Alan = (10 · 6) / 2 = 30 cm²."));

            Leaf(geometri, "Çember ve Daire", 2, "Başlangıç",
                "Çevre, alan ve çemberde açılar.",
                "ÇEMBER VE DAİRE\r\n\r\n" +
                "Düzlemde sabit bir noktaya (merkez) eşit uzaklıktaki noktaların kümesine çember, çemberin iç bölgesiyle birlikte oluşan şekle daire denir.\r\n\r\n" +
                "• Yarıçap: r      • Çap: d = 2r\r\n" +
                "• Çemberin çevresi: Ç = 2πr = πd\r\n" +
                "• Dairenin alanı: A = πr²\r\n\r\n" +
                "Örnek: r = 5 cm ise A = 25π cm², Ç = 10π cm\r\n" +
                "Örnek: d = 14 cm, π ≈ 22/7 ise Ç = 22/7 · 14 = 44 cm\r\n\r\n" +
                "ÇEMBERDE AÇILAR:\r\n" +
                "• Merkez açının ölçüsü, gördüğü yayın ölçüsüne eşittir.\r\n" +
                "• Çevre açının ölçüsü, aynı yayı gören merkez açının yarısıdır.\r\n" +
                "• Çapı gören çevre açı 90°'dir.\r\n\r\n" +
                "π SAYISI: Herhangi bir çemberin çevresinin çapına oranıdır (π ≈ 3,14159...). Arşimet ve el-Kâşî π'nin hesaplanmasında önemli adımlar atmıştır.",
                Q("Yarıçapı 5 cm olan dairenin alanı kaç cm²'dir?", "10π", "25π", "5π", "50π", "B", "A = πr² = π · 25 = 25π."),
                Q("Çapı 14 cm olan çemberin çevresi kaç cm'dir? (π = 22/7 alınız)", "22", "44", "88", "154", "B",
                    "Ç = π · d = 22/7 · 14 = 44 cm."),
                Q("Bir çemberde aynı yayı gören çevre açı, merkez açının ... dir. Boşluğa ne gelmelidir?",
                    "iki katı", "yarısı", "eşiti", "üçte biri", "B",
                    "Çevre açı, aynı yayı gören merkez açının yarısıdır."));

            // ---------------- TRİGONOMETRİ ----------------
            var trig = Parent("Trigonometri", 4,
                "Trigonometri, üçgenlerde açı ve kenar ilişkilerini inceler. Astronomi, navigasyon ve dalga hareketlerinin incelenmesinde temel araçtır.\r\n\r\nSoldaki listeden bir alt konu seçin.");

            Leaf(trig, "Temel Trigonometrik Oranlar", 1, "Orta",
                "Dik üçgende sinüs, kosinüs ve tanjant.",
                "TEMEL TRİGONOMETRİK ORANLAR\r\n\r\n" +
                "Bir dik üçgende dar açı α için:\r\n" +
                "  sin α = karşı dik kenar / hipotenüs\r\n" +
                "  cos α = komşu dik kenar / hipotenüs\r\n" +
                "  tan α = karşı dik kenar / komşu dik kenar = sin α / cos α\r\n\r\n" +
                "ÖZEL AÇILAR:\r\n" +
                "  sin 30° = 1/2      sin 45° = √2/2      sin 60° = √3/2\r\n" +
                "  cos 30° = √3/2     cos 45° = √2/2      cos 60° = 1/2\r\n" +
                "  tan 30° = √3/3     tan 45° = 1           tan 60° = √3\r\n\r\n" +
                "TEMEL ÖZDEŞLİK:  sin²α + cos²α = 1\r\n\r\n" +
                "Örnek: Karşı kenar 3, hipotenüs 5 ise komşu kenar 4'tür (3-4-5 üçgeni). sin α = 3/5, cos α = 4/5, tan α = 3/4.\r\n\r\n" +
                "Kullanım: Bir ağacın gölge uzunluğu ve güneşin açısı biliniyorsa ağacın boyu tan ile hesaplanabilir.",
                Q("sin 30° kaçtır?", "1/2", "√3/2", "√2/2", "1", "A", "sin 30° = 1/2."),
                Q("sin²x + cos²x ifadesinin değeri nedir?", "0", "1", "2", "tan x", "B", "Temel trigonometrik özdeşlik: sin²x + cos²x = 1."),
                Q("Bir dik üçgende α açısının karşısındaki kenar 3, hipotenüs 5 ise cos α kaçtır?", "3/5", "4/5", "3/4", "5/4", "B",
                    "Komşu kenar √(25 − 9) = 4; cos α = 4/5."));

            // ---------------- ANALİZ ----------------
            var analiz = Parent("Analiz (Kalkülüs)", 5,
                "Analiz; limit, türev ve integral kavramlarıyla değişimi ve birikimi inceler. Newton ve Leibniz tarafından geliştirilmiştir.\r\n\r\nSoldaki listeden bir alt konu seçin.");

            Leaf(analiz, "Limit", 1, "Orta",
                "Bir fonksiyonun bir noktaya yaklaşırken aldığı değerlerin yöneldiği sayı.",
                "LİMİT\r\n\r\n" +
                "x değeri a'ya yaklaşırken f(x) değerleri L sayısına yaklaşıyorsa  lim(x→a) f(x) = L  yazılır.\r\n" +
                "Limit, fonksiyonun o noktadaki değerinden farklı olabilir; hatta fonksiyon o noktada tanımsız olabilir.\r\n\r\n" +
                "Örnek 1 (0/0 belirsizliği):\r\n" +
                "  lim(x→2) (x² − 4)/(x − 2) = lim(x→2) (x − 2)(x + 2)/(x − 2) = lim(x→2) (x + 2) = 4\r\n\r\n" +
                "Örnek 2 (sonsuzda limit):\r\n" +
                "  lim(x→∞) 1/x = 0    (x büyüdükçe 1/x sıfıra yaklaşır)\r\n\r\n" +
                "Önemli limit:\r\n" +
                "  lim(x→0) sin x / x = 1   (x radyan cinsinden)\r\n\r\n" +
                "SAĞDAN VE SOLDAN LİMİT: Limitin var olması için sağdan ve soldan limitlerin eşit olması gerekir.\r\n\r\n" +
                "Limit kavramı, türev ve integralin temelidir.",
                Q("lim(x→2) (x² − 4)/(x − 2) kaçtır?", "0", "2", "4", "Tanımsız", "C",
                    "Pay (x − 2)(x + 2) olarak çarpanlara ayrılır; sadeleştirince x + 2 → 4."),
                Q("lim(x→∞) 1/x kaçtır?", "0", "1", "∞", "Tanımsız", "A", "x büyüdükçe 1/x sıfıra yaklaşır."),
                Q("lim(x→0) sin x / x kaçtır? (x radyan)", "0", "1", "∞", "Tanımsız", "B", "Bu, analizdeki temel limitlerden biridir ve değeri 1'dir."));

            Leaf(analiz, "Türev", 2, "Orta",
                "Anlık değişim oranı ve teğet eğimi.",
                "TÜREV\r\n\r\n" +
                "TANIM:  f'(x) = lim(h→0) [f(x + h) − f(x)] / h\r\n\r\n" +
                "GEOMETRİK ANLAM: f'(a), y = f(x) eğrisine x = a noktasında çizilen teğet doğrusunun eğimidir.\r\n" +
                "FİZİKSEL ANLAM: Konum fonksiyonunun türevi hız, hızın türevi ivmedir.\r\n\r\n" +
                "TEMEL KURALLAR:\r\n" +
                "  (c)' = 0                     (sabitin türevi)\r\n" +
                "  (xⁿ)' = n · xⁿ⁻¹             Örnek: (x³)' = 3x²\r\n" +
                "  (f + g)' = f' + g'\r\n" +
                "  (f · g)' = f'g + fg'\r\n" +
                "  (sin x)' = cos x,  (cos x)' = −sin x,  (eˣ)' = eˣ\r\n\r\n" +
                "Örnek: f(x) = 5x² − 3x + 2  →  f'(x) = 10x − 3  →  f'(1) = 7\r\n\r\n" +
                "KULLANIM: Bir fonksiyonun en büyük / en küçük değerleri f'(x) = 0 olan noktalarda aranır (optimizasyon). " +
                "Yapay zekâ modelleri de türev kullanarak hatalarını en aza indirir.",
                Q("f(x) = x³ ise f'(x) nedir?", "3x²", "x²", "3x³", "x⁴/4", "A", "(xⁿ)' = n·xⁿ⁻¹ → (x³)' = 3x²."),
                Q("f(x) = 5x² − 3x + 2 ise f'(1) kaçtır?", "7", "10", "4", "2", "A", "f'(x) = 10x − 3 → f'(1) = 7."),
                Q("Türevin geometrik anlamı nedir?", "Eğri altındaki alan", "Teğet doğrusunun eğimi", "Fonksiyonun en büyük değeri", "Eğrinin uzunluğu", "B",
                    "f'(a), eğriye a noktasında çizilen teğetin eğimidir."));

            Leaf(analiz, "İntegral", 3, "İleri",
                "Türevin tersi (ters türev) ve eğri altındaki alan.",
                "İNTEGRAL\r\n\r\n" +
                "BELİRSİZ İNTEGRAL: Türevi f(x) olan fonksiyonlar ailesidir.\r\n" +
                "  ∫ f(x) dx = F(x) + C      (F'(x) = f(x), C sabit)\r\n\r\n" +
                "TEMEL KURALLAR:\r\n" +
                "  ∫ xⁿ dx = xⁿ⁺¹/(n + 1) + C   (n ≠ −1)\r\n" +
                "  ∫ 2x dx = x² + C\r\n" +
                "  ∫ cos x dx = sin x + C\r\n" +
                "  ∫ eˣ dx = eˣ + C\r\n\r\n" +
                "BELİRLİ İNTEGRAL ve ANALİZİN TEMEL TEOREMİ:\r\n" +
                "  ∫ₐᵇ f(x) dx = F(b) − F(a)\r\n" +
                "  Örnek: ∫₀¹ 3x² dx = [x³]₀¹ = 1 − 0 = 1\r\n\r\n" +
                "GEOMETRİK ANLAM: f(x) ≥ 0 ise ∫ₐᵇ f(x) dx, eğri ile x ekseni arasında a'dan b'ye kalan alandır.\r\n\r\n" +
                "KULLANIM: Alan, hacim, iş, olasılık hesapları ve bir hızdan toplam yol bulma.",
                Q("∫ 2x dx nedir?", "x² + C", "2x² + C", "2 + C", "x²/2 + C", "A", "Türevi 2x olan fonksiyon x²'dir."),
                Q("∫₀¹ 3x² dx kaçtır?", "1", "3", "1/3", "0", "A", "[x³]₀¹ = 1 − 0 = 1."),
                Q("f(x) ≥ 0 iken belirli integral geometrik olarak neyi verir?", "Teğetin eğimini", "Eğri altında kalan alanı", "Fonksiyonun köklerini", "Eğrinin uzunluğunu", "B",
                    "Belirli integral, eğri ile x ekseni arasındaki alanı verir."));

            // ---------------- OLASILIK VE İSTATİSTİK ----------------
            var olasilik = Parent("Olasılık ve İstatistik", 6,
                "Olasılık belirsizliği ölçer; istatistik ise veriden anlam çıkarır. Pascal ve Fermat'nın mektuplaşmasıyla başlayan bu alan bugün veri biliminin temelidir.\r\n\r\nSoldaki listeden bir alt konu seçin.");

            Leaf(olasilik, "Temel Olasılık", 1, "Başlangıç",
                "Bir olayın gerçekleşme şansının sayısal ölçüsü.",
                "TEMEL OLASILIK\r\n\r\n" +
                "ÖRNEK UZAY (E): Bir deneyin tüm olası sonuçlarının kümesi.  Zar için E = {1, 2, 3, 4, 5, 6}\r\n" +
                "OLAY (A): Örnek uzayın bir alt kümesi.  Çift gelmesi: A = {2, 4, 6}\r\n\r\n" +
                "Eş olasılıklı örnek uzayda:\r\n" +
                "  P(A) = s(A) / s(E) = istenen durum sayısı / tüm durumların sayısı\r\n" +
                "  Zarda çift gelme olasılığı: 3/6 = 1/2\r\n\r\n" +
                "ÖZELLİKLER:\r\n" +
                "  • 0 ≤ P(A) ≤ 1\r\n" +
                "  • P(E) = 1 (kesin olay),  P(∅) = 0 (imkânsız olay)\r\n" +
                "  • Tümleyen: P(A') = 1 − P(A)\r\n\r\n" +
                "BAĞIMSIZ OLAYLAR: P(A ve B) = P(A) · P(B)\r\n" +
                "  Bir para iki kez atıldığında iki kez yazı gelme olasılığı: 1/2 · 1/2 = 1/4",
                Q("Hilesiz bir zar atıldığında çift sayı gelme olasılığı kaçtır?", "1/6", "1/3", "1/2", "2/3", "C", "Çift sayılar {2, 4, 6}: 3/6 = 1/2."),
                Q("Hilesiz bir para iki kez atıldığında iki kez de yazı gelme olasılığı kaçtır?", "1/2", "1/4", "1/3", "3/4", "B", "Bağımsız olaylar: 1/2 · 1/2 = 1/4."),
                Q("P(A) = 0,3 ise A olayının tümleyeninin olasılığı kaçtır?", "0,3", "0,6", "0,7", "1,3", "C", "P(A') = 1 − 0,3 = 0,7."));

            Leaf(olasilik, "Merkezi Eğilim ve Yayılım Ölçüleri", 2, "Başlangıç",
                "Ortalama, medyan, mod ve açıklık.",
                "MERKEZİ EĞİLİM VE YAYILIM ÖLÇÜLERİ\r\n\r\n" +
                "Veri: 2, 4, 4, 5, 10\r\n\r\n" +
                "ARİTMETİK ORTALAMA: Değerlerin toplamı / değer sayısı = 25 / 5 = 5\r\n" +
                "MEDYAN (ortanca): Veriler sıralandığında ortadaki değer = 4\r\n" +
                "   (Veri sayısı çiftse ortadaki iki değerin ortalaması alınır.)\r\n" +
                "MOD (tepe değer): En çok tekrar eden değer = 4\r\n" +
                "AÇIKLIK (ranj): En büyük değer − en küçük değer = 10 − 2 = 8\r\n\r\n" +
                "STANDART SAPMA: Verilerin ortalamadan ne kadar uzaklaştığının ölçüsüdür. Küçük standart sapma, verilerin ortalama etrafında toplandığını gösterir.\r\n\r\n" +
                "NOT: Ortalama uç değerlerden (örneğimizdeki 10 gibi) çok etkilenir; medyan ise daha dayanıklıdır. " +
                "Bu nedenle gelir dağılımı gibi verilerde genellikle medyan tercih edilir.",
                Q("2, 4, 4, 5, 10 veri grubunun aritmetik ortalaması kaçtır?", "4", "5", "6", "25", "B", "(2 + 4 + 4 + 5 + 10) / 5 = 25 / 5 = 5."),
                Q("2, 4, 4, 5, 10 veri grubunun medyanı kaçtır?", "4", "5", "4,5", "10", "A", "Sıralı veride ortadaki (3.) değer 4'tür."),
                Q("2, 4, 4, 5, 10 veri grubunun açıklığı (ranjı) kaçtır?", "5", "8", "10", "12", "B", "10 − 2 = 8."));

            // ---------------- LİNEER CEBİR ----------------
            var lineer = Parent("Lineer Cebir", 7,
                "Lineer cebir; vektörler, matrisler ve doğrusal denklem sistemleriyle ilgilenir. Bilgisayar grafiklerinden yapay zekâya kadar çok geniş bir kullanım alanı vardır.\r\n\r\nSoldaki listeden bir alt konu seçin.");

            Leaf(lineer, "Matrisler", 1, "İleri",
                "Sayıların satır ve sütunlar halinde düzenlenmesi; matris çarpımı ve determinant.",
                "MATRİSLER\r\n\r\n" +
                "m satır ve n sütundan oluşan sayı tablosuna m×n boyutlu matris denir.\r\n\r\n" +
                "TOPLAMA: Aynı boyuttaki matrislerin karşılıklı elemanları toplanır.\r\n\r\n" +
                "ÇARPMA: A (m×n) ile B (n×p) çarpılabilir ve sonuç m×p boyutludur.\r\n" +
                "  A'nın sütun sayısı, B'nin satır sayısına eşit olmalıdır.\r\n" +
                "  Sonucun (i, j) elemanı = A'nın i. satırı ile B'nin j. sütununun karşılıklı çarpımlarının toplamı.\r\n" +
                "  Genellikle A·B ≠ B·A'dır.\r\n\r\n" +
                "BİRİM MATRİS (I): Köşegeni 1, diğer elemanları 0 olan kare matris. A · I = I · A = A\r\n\r\n" +
                "DETERMİNANT (2×2):\r\n" +
                "  | a  b |\r\n" +
                "  | c  d |  = a·d − b·c\r\n" +
                "  Örnek: | 1 2 ; 3 4 | → 1·4 − 2·3 = −2\r\n\r\n" +
                "Determinantı 0 olmayan kare matrisin tersi vardır. Matrisler, doğrusal denklem sistemlerini çözmekte, " +
                "3B grafiklerde döndürme/ölçekleme yapmakta ve yapay sinir ağlarında kullanılır.",
                Q("2×3 boyutlu bir matris ile 3×4 boyutlu bir matrisin çarpımı hangi boyuttadır?", "2×4", "3×3", "4×2", "Çarpılamaz", "A",
                    "(m×n)·(n×p) = m×p → 2×4."),
                Q("Satırları (1, 2) ve (3, 4) olan 2×2 matrisin determinantı kaçtır?", "−2", "2", "10", "−10", "A",
                    "1·4 − 2·3 = 4 − 6 = −2."),
                Q("I birim matris olmak üzere A · I çarpımı neye eşittir?", "I", "A", "0", "A²", "B",
                    "Birim matris çarpmada etkisiz elemandır: A · I = A."));

            return new List<Topic> { sayilar, cebir, geometri, trig, analiz, olasilik, lineer };
        }
    }
}
