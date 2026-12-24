using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraTab;
using MatematikAkademi.Data;
using MatematikAkademi.Forms;
using MatematikAkademi.Helpers;
using MatematikAkademi.Models;
using MatematikAkademi.Services;
using Microsoft.EntityFrameworkCore;

namespace MatematikAkademi.Modules
{
    /// <summary>Kullanıcının profili: bilgiler, paylaşımları, test sonuçları ve eğitimleri.</summary>
    public class ProfileModule : XtraUserControl, IRefreshable
    {
        private readonly LabelControl lblName;
        private readonly LabelControl lblInfo;
        private readonly LabelControl lblStats;

        private readonly GridControl gridPosts, gridResults, gridGiven, gridJoined;
        private readonly GridView viewPosts, viewResults, viewGiven, viewJoined;

        public ProfileModule()
        {
            lblName = Ui.Title("");
            lblInfo = Ui.Text("");
            lblInfo.Appearance.ForeColor = Color.DimGray;
            lblStats = Ui.Text("", font: Ui.SubTitleFont);

            var toolbar = Ui.Toolbar(Ui.Button("Profili Düzenle", (_, _) =>
            {
                using var f = new ProfileEditForm();
                if (f.ShowDialog(FindForm()) == DialogResult.OK) RefreshData();
            }));

            var tabs = new XtraTabControl { Dock = DockStyle.Fill };
            gridPosts = AddTab(tabs, "Paylaşımlarım", out viewPosts);
            gridResults = AddTab(tabs, "Test Sonuçlarım", out viewResults);
            gridGiven = AddTab(tabs, "Verdiğim Eğitimler", out viewGiven);
            gridJoined = AddTab(tabs, "Katıldığım Eğitimler", out viewJoined);

            viewPosts.DoubleClick += (_, _) =>
            {
                if (Ui.FocusedRow<PostRow>(viewPosts) is not PostRow r) return;
                using var f = new PostDetailForm(r.Id);
                f.ShowDialog(FindForm());
                RefreshData();
            };

            Controls.Add(tabs);
            Controls.Add(toolbar);
            Controls.Add(lblStats);
            Controls.Add(lblInfo);
            Controls.Add(lblName);
        }

        private static GridControl AddTab(XtraTabControl tabs, string text, out GridView view)
        {
            var page = new XtraTabPage { Text = text, Padding = new Padding(4) };
            var grid = Ui.Grid(out view);
            page.Controls.Add(grid);
            tabs.TabPages.Add(page);
            return grid;
        }

        public void RefreshData()
        {
            using var db = new AppDbContext();
            int me = Session.UserId;
            var u = db.Users.Find(me);
            Session.CurrentUser = u;

            lblName.Text = $"{u.FullName}  (@{u.UserName})";
            lblInfo.Text = $"{u.Title}  •  {u.Email}  •  Üyelik: {u.CreatedAt:dd.MM.yyyy}" +
                           (string.IsNullOrWhiteSpace(u.Bio) ? "" : $"\r\n{u.Bio}");

            // Paylaşımlarım
            var posts = db.Posts.Include(p => p.Author).Include(p => p.Topic).Include(p => p.Reviews)
                .Where(p => p.AuthorId == me).OrderByDescending(p => p.CreatedAt)
                .AsEnumerable().Select(PostsModule.ToRow).ToList();
            Ui.Bind(gridPosts, viewPosts, posts);

            // Test sonuçlarım
            var results = db.TestResults.Include(r => r.Topic)
                .Where(r => r.UserId == me).OrderByDescending(r => r.TakenAt)
                .AsEnumerable()
                .Select(r => new ResultRow
                {
                    Topic = r.Topic.Name, Correct = r.CorrectCount, Total = r.TotalCount,
                    Percent = r.TotalCount == 0 ? 0 : r.CorrectCount * 100 / r.TotalCount, TakenAt = r.TakenAt
                }).ToList();
            Ui.Bind(gridResults, viewResults, results);

            // Eğitimler
            CourseRow ToCourseRow(Course c) => new()
            {
                Id = c.Id, InstructorId = c.InstructorId, Title = c.Title, Instructor = c.Instructor.FullName,
                Topic = c.Topic?.Name ?? "—", StartDate = c.StartDate, DurationMinutes = c.DurationMinutes,
                Location = c.Location, Capacity = c.Capacity, EnrolledCount = c.Enrollments.Count,
                IsEnrolled = c.Enrollments.Any(e => e.UserId == me)
            };

            var courses = db.Courses.Include(c => c.Instructor).Include(c => c.Topic).Include(c => c.Enrollments);
            var given = courses.Where(c => c.InstructorId == me).OrderByDescending(c => c.StartDate).AsEnumerable().Select(ToCourseRow).ToList();
            var joined = courses.Where(c => c.Enrollments.Any(e => e.UserId == me)).OrderByDescending(c => c.StartDate).AsEnumerable().Select(ToCourseRow).ToList();
            Ui.Bind(gridGiven, viewGiven, given);
            Ui.Bind(gridJoined, viewJoined, joined);

            // Özet istatistik
            int reviewsGiven = db.Reviews.Count(r => r.ReviewerId == me);
            double avgScore = posts.Where(p => p.ReviewCount > 0).Select(p => p.AverageScore).DefaultIfEmpty(0).Average();
            double avgTest = results.Select(r => (double)r.Percent).DefaultIfEmpty(0).Average();

            lblStats.Text =
                $"Paylaşım: {posts.Count}   •   Paylaşımlarımın ortalama puanı: {avgScore:0.00} / 5   •   " +
                $"Yaptığım değerlendirme: {reviewsGiven}   •   Çözülen test: {results.Count} (ort. %{avgTest:0})   •   " +
                $"Verdiğim eğitim: {given.Count}   •   Katıldığım eğitim: {joined.Count}";
        }
    }
}
