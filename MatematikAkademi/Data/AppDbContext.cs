using System.IO;
using Microsoft.EntityFrameworkCore;

namespace MatematikAkademi.Data
{
    public class AppDbContext : DbContext
    {
        /// <summary>Veritabanı dosyası programın çalıştığı klasörde (bin\Debug\...) oluşturulur.</summary>
        public static string DbPath => Path.Combine(AppContext.BaseDirectory, "matematik_akademi.db");

        public DbSet<User> Users => Set<User>();
        public DbSet<Topic> Topics => Set<Topic>();
        public DbSet<Post> Posts => Set<Post>();
        public DbSet<Review> Reviews => Set<Review>();
        public DbSet<Question> Questions => Set<Question>();
        public DbSet<TestResult> TestResults => Set<TestResult>();
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<Enrollment> Enrollments => Set<Enrollment>();
        public DbSet<HistoryEvent> HistoryEvents => Set<HistoryEvent>();
        public DbSet<UsageArea> UsageAreas => Set<UsageArea>();

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlite($"Data Source={DbPath}");
        }

        protected override void OnModelCreating(ModelBuilder b)
        {
            b.Entity<User>().HasIndex(u => u.UserName).IsUnique();

            b.Entity<Topic>()
                .HasOne(t => t.Parent)
                .WithMany(t => t.Children)
                .HasForeignKey(t => t.ParentId)
                .OnDelete(DeleteBehavior.Restrict);

            b.Entity<Post>()
                .HasOne(p => p.Author).WithMany()
                .HasForeignKey(p => p.AuthorId)
                .OnDelete(DeleteBehavior.Cascade);

            b.Entity<Post>()
                .HasOne(p => p.Topic).WithMany()
                .HasForeignKey(p => p.TopicId)
                .OnDelete(DeleteBehavior.SetNull);

            b.Entity<Review>()
                .HasOne(r => r.Post).WithMany(p => p.Reviews)
                .HasForeignKey(r => r.PostId)
                .OnDelete(DeleteBehavior.Cascade);

            b.Entity<Review>()
                .HasOne(r => r.Reviewer).WithMany()
                .HasForeignKey(r => r.ReviewerId)
                .OnDelete(DeleteBehavior.Cascade);

            // Bir kullanıcı bir paylaşımı yalnızca bir kez değerlendirebilir
            b.Entity<Review>().HasIndex(r => new { r.PostId, r.ReviewerId }).IsUnique();

            b.Entity<Course>()
                .HasOne(c => c.Instructor).WithMany()
                .HasForeignKey(c => c.InstructorId)
                .OnDelete(DeleteBehavior.Cascade);

            b.Entity<Course>()
                .HasOne(c => c.Topic).WithMany()
                .HasForeignKey(c => c.TopicId)
                .OnDelete(DeleteBehavior.SetNull);

            b.Entity<Enrollment>()
                .HasOne(e => e.Course).WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            // Bir kullanıcı bir eğitime yalnızca bir kez kayıt olabilir
            b.Entity<Enrollment>().HasIndex(e => new { e.CourseId, e.UserId }).IsUnique();
        }
    }
}
