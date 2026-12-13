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
    /// <summary>Testler: konu listesi ve kullanıcının geçmiş test sonuçları.</summary>
    public class TestsModule : XtraUserControl, IRefreshable
    {
        private readonly GridControl gridTopics;
        private readonly GridView viewTopics;
        private readonly GridControl gridResults;
        private readonly GridView viewResults;

        public TestsModule()
        {
            gridTopics = Ui.Grid(out viewTopics, showFindPanel: true);
            viewTopics.DoubleClick += (_, _) => StartTest();

            var groupTopics = new GroupControl { Text = "Konu Testleri (başlatmak için çift tıklayın)", Dock = DockStyle.Fill };
            groupTopics.Controls.Add(gridTopics);

            gridResults = Ui.Grid(out viewResults);
            var groupResults = new GroupControl { Text = "Geçmiş Sonuçlarım", Dock = DockStyle.Bottom, Height = 260 };
            groupResults.Controls.Add(gridResults);

            var toolbar = Ui.Toolbar(
                Ui.Button("Testi Başlat", (_, _) => StartTest()),
                Ui.Button("Yenile", (_, _) => RefreshData(), 100));

            Controls.Add(groupTopics);
            Controls.Add(groupResults);
            Controls.Add(toolbar);
            Controls.Add(Ui.Text("Bir konu seçip testi başlatın. Her test bitiminde doğru cevaplar ve açıklamaları gösterilir; sonuçlarınız kaydedilir."));
            Controls.Add(Ui.Title("Testler"));
        }

        public void RefreshData()
        {
            using var db = new AppDbContext();
            int userId = Session.UserId;

            var best = db.TestResults
                .Where(r => r.UserId == userId)
                .AsEnumerable()
                .GroupBy(r => r.TopicId)
                .ToDictionary(g => g.Key, g => g.Max(r => r.TotalCount == 0 ? 0 : r.CorrectCount * 100 / r.TotalCount));

            var topics = db.Topics
                .Include(t => t.Parent)
                .Include(t => t.Questions)
                .Where(t => t.ParentId != null)
                .OrderBy(t => t.Parent.SortOrder).ThenBy(t => t.SortOrder)
                .AsEnumerable()
                .Where(t => t.Questions.Count > 0)
                .Select(t => new TopicTestRow
                {
                    Id = t.Id,
                    Category = t.Parent.Name,
                    Name = t.Name,
                    Level = t.Level,
                    QuestionCount = t.Questions.Count,
                    BestResult = best.TryGetValue(t.Id, out int p) ? $"%{p}" : "—"
                })
                .ToList();
            Ui.Bind(gridTopics, viewTopics, topics);

            var results = db.TestResults
                .Include(r => r.Topic)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.TakenAt)
                .AsEnumerable()
                .Select(r => new ResultRow
                {
                    Topic = r.Topic.Name,
                    Correct = r.CorrectCount,
                    Total = r.TotalCount,
                    Percent = r.TotalCount == 0 ? 0 : r.CorrectCount * 100 / r.TotalCount,
                    TakenAt = r.TakenAt
                })
                .ToList();
            Ui.Bind(gridResults, viewResults, results);
        }

        private void StartTest()
        {
            var row = Ui.FocusedRow<TopicTestRow>(viewTopics);
            if (row == null)
            {
                Ui.Warn("Lütfen bir konu seçin.");
                return;
            }

            using (var f = new QuizForm(row.Id))
                f.ShowDialog(FindForm());

            RefreshData();
        }
    }
}
