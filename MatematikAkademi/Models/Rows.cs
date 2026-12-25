using System.ComponentModel.DataAnnotations;

namespace MatematikAkademi.Models
{
    // Bu sınıflar ızgaralarda (GridControl) gösterilecek satırlardır.
    // [Display(Name = ...)] sütun başlığını, AutoGenerateField = false sütunun gizlenmesini sağlar.

    public class PostRow
    {
        [Display(AutoGenerateField = false)] public int Id { get; set; }
        [Display(AutoGenerateField = false)] public int AuthorId { get; set; }

        [Display(Name = "Başlık")] public string Title { get; set; }
        [Display(Name = "Tür")] public string TypeText { get; set; }
        [Display(Name = "Yazar")] public string Author { get; set; }
        [Display(Name = "Konu")] public string Topic { get; set; }
        [Display(Name = "Ortalama Puan")] public double AverageScore { get; set; }
        [Display(Name = "Değerlendirme")] public int ReviewCount { get; set; }
        [Display(Name = "Tarih")] public DateTime CreatedAt { get; set; }
    }

    public class ReviewRow
    {
        [Display(Name = "Değerlendiren")] public string Reviewer { get; set; }
        [Display(Name = "Doğruluk")] public int Accuracy { get; set; }
        [Display(Name = "Özgünlük")] public int Originality { get; set; }
        [Display(Name = "Açıklık")] public int Clarity { get; set; }
        [Display(Name = "Ortalama")] public double Average { get; set; }
        [Display(Name = "Yorum")] public string Comment { get; set; }
        [Display(Name = "Tarih")] public DateTime CreatedAt { get; set; }
    }

    public class CourseRow
    {
        [Display(AutoGenerateField = false)] public int Id { get; set; }
        [Display(AutoGenerateField = false)] public int InstructorId { get; set; }

        [Display(Name = "Eğitim")] public string Title { get; set; }
        [Display(Name = "Eğitmen")] public string Instructor { get; set; }
        [Display(Name = "Konu")] public string Topic { get; set; }
        [Display(Name = "Başlangıç")] public DateTime StartDate { get; set; }
        [Display(Name = "Süre (dk)")] public int DurationMinutes { get; set; }
        [Display(Name = "Yer / Bağlantı")] public string Location { get; set; }
        [Display(Name = "Kontenjan")] public int Capacity { get; set; }
        [Display(Name = "Kayıtlı")] public int EnrolledCount { get; set; }
        [Display(Name = "Kayıtlıyım")] public bool IsEnrolled { get; set; }
    }

    public class ParticipantRow
    {
        [Display(Name = "Kullanıcı Adı")] public string UserName { get; set; }
        [Display(Name = "Ad Soyad")] public string FullName { get; set; }
        [Display(Name = "Unvan")] public string Title { get; set; }
        [Display(Name = "E-posta")] public string Email { get; set; }
        [Display(Name = "Kayıt Tarihi")] public DateTime EnrolledAt { get; set; }
    }

    public class TopicTestRow
    {
        [Display(AutoGenerateField = false)] public int Id { get; set; }
        [Display(Name = "Kategori")] public string Category { get; set; }
        [Display(Name = "Konu")] public string Name { get; set; }
        [Display(Name = "Seviye")] public string Level { get; set; }
        [Display(Name = "Soru Sayısı")] public int QuestionCount { get; set; }
        [Display(Name = "En İyi Sonucum")] public string BestResult { get; set; }
    }

    public class ResultRow
    {
        [Display(Name = "Konu")] public string Topic { get; set; }
        [Display(Name = "Doğru")] public int Correct { get; set; }
        [Display(Name = "Toplam")] public int Total { get; set; }
        [Display(Name = "Başarı (%)")] public int Percent { get; set; }
        [Display(Name = "Tarih")] public DateTime TakenAt { get; set; }
    }

    /// <summary>TreeList için düğüm. ParentId = 0 olanlar kök düğümdür.</summary>
    public class TopicNode
    {
        public int Id { get; set; }
        public int ParentId { get; set; }
        [Display(Name = "Konular")] public string Name { get; set; }
    }

    public class TopicLookup
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class UpcomingCourseRow
    {
        [Display(Name = "Eğitim")] public string Title { get; set; }
        [Display(Name = "Eğitmen")] public string Instructor { get; set; }
        [Display(Name = "Tarih")] public DateTime StartDate { get; set; }
        [Display(Name = "Kontenjan")] public string Seats { get; set; }
    }

    public class OlympiadRow
    {
        [Display(AutoGenerateField = false)] public int Id { get; set; }
        [Display(Name = "Kaynak")] public string Source { get; set; }
        [Display(Name = "Problem")] public string Title { get; set; }
        [Display(Name = "Konu")] public string Category { get; set; }
        [Display(Name = "Zorluk")] public string Difficulty { get; set; }
    }

    /// <summary>Başlıksız listeler için: Html sütunu iki satırlı biçimli metin taşır.</summary>
    public class ListRow
    {
        [Display(AutoGenerateField = false)] public int Id { get; set; }
        [Display(Name = " ")] public string Html { get; set; }
    }
}
