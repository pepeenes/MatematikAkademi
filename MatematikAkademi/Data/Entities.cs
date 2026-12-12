using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MatematikAkademi.Data
{
    /// <summary>Paylaşım türleri. Sıra değiştirilmemeli (veritabanında int olarak tutuluyor).</summary>
    public enum PostType
    {
        Blog = 0,
        Teorem = 1,
        Hipotez = 2,
        Calisma = 3
    }

    public static class PostTypes
    {
        public static readonly string[] Names = { "Blog Yazısı", "Teorem", "Hipotez", "Çalışma / Makale" };

        public static string ToText(PostType t) => Names[(int)t];
    }

    public class User
    {
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string UserName { get; set; }

        [MaxLength(100)]
        public string FullName { get; set; }

        [MaxLength(150)]
        public string Email { get; set; }

        /// <summary>Öğrenci, Öğretmen, Araştırmacı, Akademisyen...</summary>
        [MaxLength(50)]
        public string Title { get; set; }

        public string Bio { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required]
        public string PasswordSalt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    /// <summary>Matematik konuları (ağaç yapısı). Ana başlıklar ParentId = null.</summary>
    public class Topic
    {
        public int Id { get; set; }
        public int? ParentId { get; set; }
        public Topic Parent { get; set; }
        public List<Topic> Children { get; set; } = new();

        [Required, MaxLength(100)]
        public string Name { get; set; }

        public string Summary { get; set; }

        /// <summary>Konu anlatımı metni</summary>
        public string Content { get; set; }

        /// <summary>Başlangıç / Orta / İleri</summary>
        [MaxLength(20)]
        public string Level { get; set; }

        public int SortOrder { get; set; }

        public List<Question> Questions { get; set; } = new();
    }

    public class Post
    {
        public int Id { get; set; }

        public int AuthorId { get; set; }
        public User Author { get; set; }

        public int? TopicId { get; set; }
        public Topic Topic { get; set; }

        public PostType Type { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; }

        /// <summary>Özet (abstract)</summary>
        public string Abstract { get; set; }

        [Required]
        public string Content { get; set; }

        [MaxLength(200)]
        public string Keywords { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        public List<Review> Reviews { get; set; } = new();
    }

    /// <summary>Hakem değerlendirmesi: 3 kriter (1-5) + yorum. Bir kullanıcı bir paylaşımı bir kez değerlendirir.</summary>
    public class Review
    {
        public int Id { get; set; }

        public int PostId { get; set; }
        public Post Post { get; set; }

        public int ReviewerId { get; set; }
        public User Reviewer { get; set; }

        /// <summary>Doğruluk / kanıtın geçerliliği</summary>
        public int Accuracy { get; set; }

        /// <summary>Özgünlük</summary>
        public int Originality { get; set; }

        /// <summary>Açıklık / anlaşılırlık</summary>
        public int Clarity { get; set; }

        public string Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [NotMapped]
        public double Average => Math.Round((Accuracy + Originality + Clarity) / 3.0, 2);
    }

    public class Question
    {
        public int Id { get; set; }

        public int TopicId { get; set; }
        public Topic Topic { get; set; }

        [Required]
        public string Text { get; set; }

        public string OptionA { get; set; }
        public string OptionB { get; set; }
        public string OptionC { get; set; }
        public string OptionD { get; set; }

        /// <summary>"A", "B", "C" veya "D"</summary>
        [Required, MaxLength(1)]
        public string CorrectOption { get; set; }

        public string Explanation { get; set; }
    }

    public class TestResult
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public int TopicId { get; set; }
        public Topic Topic { get; set; }

        public int CorrectCount { get; set; }
        public int TotalCount { get; set; }

        public DateTime TakenAt { get; set; } = DateTime.Now;
    }

    /// <summary>Kullanıcıların açtığı eğitimler (ders, seminer, atölye).</summary>
    public class Course
    {
        public int Id { get; set; }

        public int InstructorId { get; set; }
        public User Instructor { get; set; }

        public int? TopicId { get; set; }
        public Topic Topic { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; }

        public string Description { get; set; }

        public DateTime StartDate { get; set; }

        public int DurationMinutes { get; set; }

        public int Capacity { get; set; }

        /// <summary>Çevrim içi bağlantı veya fiziksel yer</summary>
        [MaxLength(200)]
        public string Location { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public List<Enrollment> Enrollments { get; set; } = new();
    }

    public class Enrollment
    {
        public int Id { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public DateTime EnrolledAt { get; set; } = DateTime.Now;
    }

    /// <summary>Matematiğin kısa tarihi için olaylar.</summary>
    public class HistoryEvent
    {
        [Display(AutoGenerateField = false)]
        public int Id { get; set; }

        [Display(Name = "Dönem")]
        public string Era { get; set; }

        [Display(Name = "Yıl")]
        public string YearText { get; set; }

        /// <summary>Sıralama için yıl (MÖ yıllar negatif).</summary>
        [Display(AutoGenerateField = false)]
        public int SortYear { get; set; }

        [Display(Name = "Gelişme")]
        public string Title { get; set; }

        [Display(Name = "Kişi / Uygarlık")]
        public string Person { get; set; }

        [Display(AutoGenerateField = false)]
        public string Description { get; set; }
    }

    /// <summary>Matematiğin kullanım alanları.</summary>
    public class UsageArea
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ShortText { get; set; }
        public string Description { get; set; }
        public string Examples { get; set; }
        public string ColorHex { get; set; }
        public int SortOrder { get; set; }
    }
}
