using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using MatematikAkademi.Data;
using MatematikAkademi.Helpers;
using MatematikAkademi.Services;
using Microsoft.EntityFrameworkCore;
using InsertType = DevExpress.XtraLayout.Utils.InsertType;

namespace MatematikAkademi.Forms
{
    /// <summary>Eğitim oluşturma / düzenleme formu.</summary>
    public class CourseEditForm : XtraForm
    {
        private readonly int? courseId;

        private readonly TextEdit txtTitle = new();
        private readonly LookUpEdit lookTopic;
        private readonly MemoEdit memoDescription = new();
        private readonly DateEdit dateStart = new();
        private readonly SpinEdit spinDuration = new();
        private readonly SpinEdit spinCapacity = new();
        private readonly TextEdit txtLocation = new();

        public CourseEditForm(int? courseId)
        {
            this.courseId = courseId;

            Text = courseId == null ? "Yeni Eğitim" : "Eğitimi Düzenle";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(700, 600);
            MinimumSize = new Size(560, 500);

            lookTopic = Ui.TopicLookUp();

            dateStart.Properties.CalendarTimeEditing = DefaultBoolean.True;
            dateStart.Properties.DisplayFormat.FormatType = FormatType.DateTime;
            dateStart.Properties.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
            dateStart.Properties.EditFormat.FormatType = FormatType.DateTime;
            dateStart.Properties.EditFormat.FormatString = "dd.MM.yyyy HH:mm";
            dateStart.DateTime = DateTime.Today.AddDays(7).AddHours(19);

            spinDuration.Properties.IsFloatValue = false;
            spinDuration.Properties.MinValue = 15;
            spinDuration.Properties.MaxValue = 600;
            spinDuration.Properties.Increment = 15;
            spinDuration.Value = 60;

            spinCapacity.Properties.IsFloatValue = false;
            spinCapacity.Properties.MinValue = 1;
            spinCapacity.Properties.MaxValue = 500;
            spinCapacity.Value = 20;

            memoDescription.Properties.NullValuePrompt = "Eğitimin içeriği, hedef kitlesi ve ön koşullar...";
            txtLocation.Properties.NullValuePrompt = "Çevrim içi bağlantı veya derslik / adres";

            var layout = new LayoutControl { Dock = DockStyle.Fill };
            Controls.Add(layout);

            layout.Root.AddItem("Eğitim Adı *", txtTitle);
            layout.Root.AddItem("Konu", lookTopic);
            layout.Root.AddItem("Açıklama *", memoDescription);
            var dateItem = layout.Root.AddItem("Başlangıç *", dateStart);
            layout.Root.AddItem("Süre (dk)", spinDuration, dateItem, InsertType.Right);
            layout.Root.AddItem("Kontenjan", spinCapacity);
            layout.Root.AddItem("Yer / Bağlantı *", txtLocation);

            var btnSave = new SimpleButton { Text = "Kaydet", Height = 34 };
            var btnCancel = new SimpleButton { Text = "İptal", Height = 34 };
            btnSave.Click += (_, _) => Save();
            btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
            var saveItem = layout.Root.AddItem(string.Empty, btnSave);
            saveItem.TextVisible = false;
            layout.Root.AddItem(string.Empty, btnCancel, saveItem, InsertType.Right).TextVisible = false;
            CancelButton = btnCancel;

            if (courseId != null) LoadCourse();
        }

        private void LoadCourse()
        {
            using var db = new AppDbContext();
            var c = db.Courses.Find(courseId.Value);
            if (c == null) return;

            txtTitle.Text = c.Title;
            lookTopic.EditValue = c.TopicId;
            memoDescription.Text = c.Description;
            dateStart.DateTime = c.StartDate;
            spinDuration.Value = c.DurationMinutes;
            spinCapacity.Value = c.Capacity;
            txtLocation.Text = c.Location;
        }

        private void Save()
        {
            string title = txtTitle.Text.Trim();
            if (title.Length < 5) { Ui.Warn("Eğitim adı en az 5 karakter olmalıdır."); return; }
            if (memoDescription.Text.Trim().Length < 20) { Ui.Warn("Lütfen en az 20 karakterlik bir açıklama yazın."); return; }
            if (string.IsNullOrWhiteSpace(txtLocation.Text)) { Ui.Warn("Lütfen eğitimin yerini veya bağlantısını yazın."); return; }
            if (dateStart.DateTime <= DateTime.Now) { Ui.Warn("Başlangıç tarihi ileri bir tarih olmalıdır."); return; }

            using var db = new AppDbContext();
            Course c;
            if (courseId == null)
            {
                c = new Course { InstructorId = Session.UserId };
                db.Courses.Add(c);
            }
            else
            {
                c = db.Courses.Include(x => x.Enrollments).FirstOrDefault(x => x.Id == courseId.Value);
                if (c == null || c.InstructorId != Session.UserId) { Ui.Error("Bu eğitimi düzenleme yetkiniz yok."); return; }
                if ((int)spinCapacity.Value < c.Enrollments.Count)
                {
                    Ui.Warn($"Kontenjan, kayıtlı kişi sayısından ({c.Enrollments.Count}) az olamaz.");
                    return;
                }
            }

            c.Title = title;
            c.TopicId = lookTopic.EditValue is int id ? id : null;
            c.Description = memoDescription.Text.Trim();
            c.StartDate = dateStart.DateTime;
            c.DurationMinutes = (int)spinDuration.Value;
            c.Capacity = (int)spinCapacity.Value;
            c.Location = txtLocation.Text.Trim();
            db.SaveChanges();

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
