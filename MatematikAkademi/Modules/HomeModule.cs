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
    public class HomeModule : XtraUserControl, IRefreshable
    {
        private readonly MainForm main;
        private readonly LabelControl lblWelcome;
        private readonly TileControl tiles = new();
        private readonly GridControl grid;
        private readonly GridView view;

        public HomeModule(MainForm main)
        {
            this.main = main;

            lblWelcome = Ui.Title("Hoş geldin!");

            var lblIntro = Ui.Text(
                "Matematik Akademi; matematiğin kısa tarihini ve kullanım alanlarını tanıtan, konu anlatımları ve testlerle öğrenmeyi destekleyen, " +
                "kullanıcıların blog yazısı, teorem, hipotez ve çalışmalarını paylaşıp birbirlerinin çalışmalarını akademik ölçütlerle " +
                "değerlendirebildiği ve isteyenlerin eğitim verebildiği bir platformdur.");

            // İstatistik kutucukları
            tiles.Dock = DockStyle.Top;
            tiles.Height = 170;
            tiles.AllowDrag = false;
            tiles.ItemSize = 150;
            tiles.Padding = new Padding(0);
            tiles.Orientation = Orientation.Horizontal;

            // Hızlı erişim
            var toolbar = Ui.Toolbar(
                Ui.Button("Kısa Tarihi Oku", (_, _) => main.ShowModule("history")),
                Ui.Button("Konu Çalış", (_, _) => main.ShowModule("lessons")),
                Ui.Button("Test Çöz", (_, _) => main.ShowModule("tests")),
                Ui.Button("Paylaşım Yap", (_, _) => main.ShowModule("posts")),
                Ui.Button("Eğitimlere Göz At", (_, _) => main.ShowModule("courses")));

            // Son paylaşımlar
            var group = new GroupControl { Text = "Son Paylaşımlar (açmak için çift tıklayın)", Dock = DockStyle.Fill };
            grid = Ui.Grid(out view);
            group.Controls.Add(grid);
            view.DoubleClick += (_, _) =>
            {
                var row = Ui.FocusedRow<PostRow>(view);
                if (row == null) return;
                using var f = new PostDetailForm(row.Id);
                f.ShowDialog(FindForm());
                RefreshData();
            };

            Controls.Add(group);
            Controls.Add(toolbar);
            Controls.Add(tiles);
            Controls.Add(lblIntro);
            Controls.Add(lblWelcome);
        }

        public void RefreshData()
        {
            lblWelcome.Text = $"Hoş geldin, {Session.CurrentUser.FullName}!";

            using var db = new AppDbContext();

            tiles.Groups.Clear();
            var g = new TileGroup();
            tiles.Groups.Add(g);
            AddStat(g, db.Users.Count(), "Üye", "#3F51B5");
            AddStat(g, db.Posts.Count(), "Paylaşım", "#009688");
            AddStat(g, db.Reviews.Count(), "Değerlendirme", "#FF9800");
            AddStat(g, db.Topics.Count(t => t.ParentId != null), "Konu Anlatımı", "#673AB7");
            AddStat(g, db.Questions.Count(), "Test Sorusu", "#E91E63");
            AddStat(g, db.Courses.Count(c => c.StartDate >= DateTime.Now), "Yaklaşan Eğitim", "#4CAF50");

            var rows = db.Posts
                .Include(p => p.Author).Include(p => p.Topic).Include(p => p.Reviews)
                .OrderByDescending(p => p.CreatedAt)
                .Take(10)
                .AsEnumerable()
                .Select(PostsModule.ToRow)
                .ToList();
            Ui.Bind(grid, view, rows);
        }

        private static void AddStat(TileGroup group, int value, string caption, string color)
        {
            var item = new TileItem { ItemSize = TileItemSize.Medium };
            item.AppearanceItem.Normal.BackColor = ColorTranslator.FromHtml(color);
            item.AppearanceItem.Normal.BorderColor = ColorTranslator.FromHtml(color);

            var number = new TileItemElement { Text = value.ToString(), TextAlignment = TileItemContentAlignment.TopLeft };
            number.Appearance.Normal.Font = new Font("Segoe UI Light", 24f);
            number.Appearance.Normal.ForeColor = Color.White;

            var text = new TileItemElement { Text = caption, TextAlignment = TileItemContentAlignment.BottomLeft };
            text.Appearance.Normal.Font = new Font("Segoe UI", 9.5f);
            text.Appearance.Normal.ForeColor = Color.White;

            item.Elements.Add(number);
            item.Elements.Add(text);
            group.Items.Add(item);
        }
    }
}
