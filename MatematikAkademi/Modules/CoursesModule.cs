using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using MatematikAkademi.Data;
using MatematikAkademi.Forms;
using MatematikAkademi.Helpers;
using MatematikAkademi.Models;
using MatematikAkademi.Services;
using Microsoft.EntityFrameworkCore;

namespace MatematikAkademi.Modules
{
    /// <summary>
    /// Eğitimler: isteyen her kullanıcı eğitim açabilir, diğerleri kontenjan dahilinde kayıt olabilir.
    /// </summary>
    public class CoursesModule : XtraUserControl, IRefreshable
    {
        private readonly GridControl grid;
        private readonly GridView view;
        private readonly CheckEdit chkUpcoming = new();

        public CoursesModule()
        {
            chkUpcoming.Properties.Caption = "Sadece yaklaşan eğitimler";
            chkUpcoming.Checked = true;
            chkUpcoming.Width = 250;
            chkUpcoming.Margin = new Padding(8, 8, 4, 4);
            chkUpcoming.CheckedChanged += (_, _) => RefreshData();

            var toolbar = Ui.Toolbar(
                Ui.Button("+ Eğitim Ver", (_, _) => NewCourse(), 130),
                Ui.Button("Kayıt Ol", (_, _) => Enroll(), 100),
                Ui.Button("Kaydımı Sil", (_, _) => Unenroll(), 110),
                Ui.Button("Ayrıntılar", (_, _) => ShowDetails(), 100),
                Ui.Button("Katılımcılar", (_, _) => ShowParticipants(), 110),
                Ui.Button("Düzenle", (_, _) => EditCourse(), 90),
                Ui.Button("Sil", (_, _) => DeleteCourse(), 70),
                chkUpcoming);

            grid = Ui.Grid(out view, showFindPanel: true);
            view.DoubleClick += (_, _) => ShowDetails();

            // Kayıtlı olduğum eğitimleri yeşil, dolu olanları gri göster
            view.RowStyle += (_, e) =>
            {
                if (view.GetRow(e.RowHandle) is not CourseRow r) return;
                if (r.IsEnrolled) { e.Appearance.BackColor = Color.FromArgb(220, 245, 220); e.HighPriority = true; }
                else if (r.EnrolledCount >= r.Capacity) e.Appearance.ForeColor = Color.Gray;
            };

            Controls.Add(grid);
            Controls.Add(toolbar);
            Controls.Add(Ui.Text(
                "Bilgisini paylaşmak isteyen her kullanıcı ders, seminer veya atölye açabilir. Diğer kullanıcılar kontenjan dolana kadar kayıt olabilir. " +
                "Kayıtlı olduğunuz eğitimler yeşil renkte gösterilir."));
            Controls.Add(Ui.Title("Eğitimler"));
        }

        public void RefreshData()
        {
            using var db = new AppDbContext();
            int me = Session.UserId;

            var query = db.Courses.Include(c => c.Instructor).Include(c => c.Topic).Include(c => c.Enrollments).AsQueryable();
            if (chkUpcoming.Checked)
            {
                var now = DateTime.Now;
                query = query.Where(c => c.StartDate >= now);
            }

            var rows = query.OrderBy(c => c.StartDate).AsEnumerable().Select(c => new CourseRow
            {
                Id = c.Id,
                InstructorId = c.InstructorId,
                Title = c.Title,
                Instructor = c.Instructor.FullName,
                Topic = c.Topic?.Name ?? "—",
                StartDate = c.StartDate,
                DurationMinutes = c.DurationMinutes,
                Location = c.Location,
                Capacity = c.Capacity,
                EnrolledCount = c.Enrollments.Count,
                IsEnrolled = c.Enrollments.Any(e => e.UserId == me)
            }).ToList();

            Ui.Bind(grid, view, rows);
        }

        private CourseRow Selected()
        {
            var row = Ui.FocusedRow<CourseRow>(view);
            if (row == null) Ui.Warn("Lütfen listeden bir eğitim seçin.");
            return row;
        }

        private CourseRow SelectedMine()
        {
            var row = Selected();
            if (row != null && row.InstructorId != Session.UserId)
            {
                Ui.Warn("Bu işlem yalnızca eğitimi açan kişi tarafından yapılabilir.");
                return null;
            }
            return row;
        }

        private void NewCourse()
        {
            using var f = new CourseEditForm(null);
            if (f.ShowDialog(FindForm()) == DialogResult.OK) RefreshData();
        }

        private void EditCourse()
        {
            var row = SelectedMine();
            if (row == null) return;
            using var f = new CourseEditForm(row.Id);
            if (f.ShowDialog(FindForm()) == DialogResult.OK) RefreshData();
        }

        private void DeleteCourse()
        {
            var row = SelectedMine();
            if (row == null) return;
            if (!Ui.Confirm($"\"{row.Title}\" eğitimi ve tüm kayıtları silinecek. Emin misiniz?")) return;

            using var db = new AppDbContext();
            var c = db.Courses.Find(row.Id);
            if (c != null) { db.Courses.Remove(c); db.SaveChanges(); }
            RefreshData();
        }

        private void Enroll()
        {
            var row = Selected();
            if (row == null) return;

            using var db = new AppDbContext();
            var c = db.Courses.Include(x => x.Enrollments).FirstOrDefault(x => x.Id == row.Id);
            if (c == null) return;

            int me = Session.UserId;
            if (c.InstructorId == me) { Ui.Warn("Kendi açtığınız eğitime kayıt olamazsınız."); return; }
            if (c.StartDate < DateTime.Now) { Ui.Warn("Bu eğitim başlamış veya sona ermiş."); return; }
            if (c.Enrollments.Any(e => e.UserId == me)) { Ui.Info("Bu eğitime zaten kayıtlısınız."); return; }
            if (c.Enrollments.Count >= c.Capacity) { Ui.Warn("Kontenjan dolu."); return; }

            db.Enrollments.Add(new Enrollment { CourseId = c.Id, UserId = me });
            db.SaveChanges();
            Ui.Info($"\"{c.Title}\" eğitimine kaydınız alındı.\n\nTarih: {c.StartDate:dd.MM.yyyy HH:mm}\nYer: {c.Location}");
            RefreshData();
        }

        private void Unenroll()
        {
            var row = Selected();
            if (row == null) return;

            using var db = new AppDbContext();
            int me = Session.UserId;
            var e = db.Enrollments.FirstOrDefault(x => x.CourseId == row.Id && x.UserId == me);
            if (e == null) { Ui.Info("Bu eğitime kayıtlı değilsiniz."); return; }
            if (!Ui.Confirm("Kaydınızı silmek istiyor musunuz?")) return;

            db.Enrollments.Remove(e);
            db.SaveChanges();
            RefreshData();
        }

        private void ShowDetails()
        {
            var row = Selected();
            if (row == null) return;

            using var db = new AppDbContext();
            var c = db.Courses.Include(x => x.Instructor).Include(x => x.Topic).FirstOrDefault(x => x.Id == row.Id);
            if (c == null) return;

            XtraMessageBox.Show(
                $"{c.Title}\n\n" +
                $"Eğitmen: {c.Instructor.FullName} ({c.Instructor.Title})\n" +
                $"Konu: {c.Topic?.Name ?? "—"}\n" +
                $"Tarih: {c.StartDate:dd.MM.yyyy HH:mm}  •  Süre: {c.DurationMinutes} dk\n" +
                $"Yer / Bağlantı: {c.Location}\n" +
                $"Kontenjan: {row.EnrolledCount} / {c.Capacity}\n\n" +
                $"{c.Description}",
                "Eğitim Ayrıntıları", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowParticipants()
        {
            var row = SelectedMine();
            if (row == null) return;

            using var db = new AppDbContext();
            var list = db.Enrollments.Include(e => e.User)
                .Where(e => e.CourseId == row.Id)
                .OrderBy(e => e.EnrolledAt)
                .AsEnumerable()
                .Select(e => new ParticipantRow
                {
                    UserName = e.User.UserName,
                    FullName = e.User.FullName,
                    Title = e.User.Title,
                    Email = e.User.Email,
                    EnrolledAt = e.EnrolledAt
                }).ToList();

            using var f = new GridForm($"Katılımcılar — {row.Title} ({list.Count} / {row.Capacity})", list);
            f.ShowDialog(FindForm());
        }
    }
}
