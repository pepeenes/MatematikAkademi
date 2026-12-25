using DevExpress.Utils;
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
    /// Ana sayfa: karşılama bandı, günün matematikçisi, bölümlere hızlı erişim kartları,
    /// son paylaşımlar ve yaklaşan eğitimler.
    /// </summary>
    public class HomeModule : XtraUserControl, IRefreshable
    {
        private readonly MainForm main;
        private readonly LabelControl lblWelcome;
        private readonly LabelControl lblMathName;
        private readonly LabelControl lblMathYears;
        private readonly LabelControl lblMathSummary;
        private readonly TileControl tiles = new();
        private readonly GridControl gridPosts, gridCourses;
        private readonly GridView viewPosts, viewCourses;
        private readonly SplitContainerControl split;

        public HomeModule(MainForm main)
        {
            this.main = main;

            // ================= Karşılama bandı =================
            var banner = new Panel
            {
                Dock = DockStyle.Top,
                Height = Theme.Px(178),
                BackColor = Theme.Navy,
                Padding = new Padding(Theme.Px(28), Theme.Px(20), Theme.Px(20), Theme.Px(18))
            };

            // Sağ: Günün matematikçisi kartı
            var card = new Panel
            {
                Dock = DockStyle.Right,
                Width = Theme.Px(400),
                BackColor = Theme.NavyDark,
                Padding = new Padding(Theme.Px(20), Theme.Px(14), Theme.Px(20), Theme.Px(12)),
                Cursor = Cursors.Hand
            };
            var lblLink = Theme.BandLabel("Hayat hikâyesini oku  →", 9.5f, Theme.Gold, bold: true);
            lblMathSummary = Theme.BandLabel("", 9.5f, Theme.OnDark);
            lblMathYears = Theme.BandLabel("", 9f, Theme.OnDark);
            lblMathName = Theme.BandLabel("", 15f, Color.White, bold: true);
            var lblDay = Theme.BandLabel("GÜNÜN MATEMATİKÇİSİ", 8.5f, Theme.Gold, bold: true);
            card.Controls.Add(lblLink);
            card.Controls.Add(lblMathSummary);
            card.Controls.Add(lblMathYears);
            card.Controls.Add(lblMathName);
            card.Controls.Add(lblDay);
            foreach (Control c in card.Controls) { c.Cursor = Cursors.Hand; c.Click += (_, _) => main.ShowModule("mathematicians"); }
            card.Click += (_, _) => main.ShowModule("mathematicians");

            // Sol: karşılama metni
            var left = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, Theme.Px(24), 0) };
            var lblIntro = Theme.BandLabel(
                "Matematiğin binlerce yıllık yolculuğunu keşfedin: tarihten günümüzün çözülemeyen problemlerine, konu anlatımlarından " +
                "olimpiyat sorularına kadar. Çalışmalarınızı paylaşın, akademik ölçütlerle değerlendirin, eğitim verin.",
                10.5f, Theme.OnDark);
            lblWelcome = Theme.BandLabel("Hoş geldiniz", 21f, Color.White, bold: true);
            var lblKicker = Theme.BandLabel("MATEMATİK EĞİTİM VE ARAŞTIRMA PLATFORMU", 8.5f, Theme.Gold, bold: true);
            left.Controls.Add(lblIntro);
            left.Controls.Add(lblWelcome);
            left.Controls.Add(lblKicker);

            banner.Controls.Add(left);
            banner.Controls.Add(card);

            // ================= Hızlı erişim kartları =================
            tiles.Dock = DockStyle.Top;
            tiles.Height = Theme.Px(250);
            tiles.AllowDrag = false;
            tiles.ItemSize = 122;
            tiles.IndentBetweenItems = 12;
            tiles.Padding = new Padding(0);
            tiles.Orientation = Orientation.Vertical;
            tiles.ItemClick += (_, e) =>
            {
                if (e.Item.Tag is string key) main.ShowModule(key);
            };

            // ================= Son paylaşımlar + yaklaşan eğitimler =================
            split = new SplitContainerControl { Dock = DockStyle.Fill };

            var groupPosts = new GroupControl { Text = "Son Akademik Paylaşımlar (açmak için çift tıklayın)", Dock = DockStyle.Fill };
            gridPosts = Ui.Grid(out viewPosts);
            groupPosts.Controls.Add(gridPosts);
            viewPosts.DoubleClick += (_, _) =>
            {
                var row = Ui.FocusedRow<PostRow>(viewPosts);
                if (row == null) return;
                using var f = new PostDetailForm(row.Id);
                f.ShowDialog(FindForm());
                RefreshData();
            };
            split.Panel1.Controls.Add(groupPosts);

            var groupCourses = new GroupControl { Text = "Yaklaşan Eğitimler", Dock = DockStyle.Fill };
            gridCourses = Ui.Grid(out viewCourses);
            groupCourses.Controls.Add(gridCourses);
            viewCourses.DoubleClick += (_, _) => main.ShowModule("courses");
            split.Panel2.Controls.Add(groupCourses);
            split.SizeChanged += (_, _) => { if (split.Width > 0) split.SplitterPosition = split.Width * 58 / 100; };

            Controls.Add(split);
            Controls.Add(new Panel { Dock = DockStyle.Top, Height = Theme.Px(10) });
            Controls.Add(tiles);
            Controls.Add(Theme.SectionTitle("Keşfet ve Öğren"));
            Controls.Add(banner);
        }

        public void RefreshData()
        {
            lblWelcome.Text = $"Hoş geldiniz, {Session.CurrentUser.FullName}";

            using var db = new AppDbContext();

            // ---- Günün matematikçisi (her gün farklı biri) ----
            var people = db.Mathematicians.OrderBy(m => m.SortOrder).ToList();
            if (people.Count > 0)
            {
                var m = people[DateTime.Today.DayOfYear % people.Count];
                lblMathName.Text = m.Name;
                lblMathYears.Text = $"{m.Years}  ·  {m.Field}";
                lblMathSummary.Text = m.Summary;
            }

            // ---- Hızlı erişim kartları (sayılarla) ----
            int upcoming = db.Courses.Count(c => c.StartDate >= DateTime.Now);
            var cards = new (string key, string title, string info, char icon)[]
            {
                ("history", "Matematiğin Kısa Tarihi", $"{db.HistoryEvents.Count()} tarihî olay", Theme.IconHistory),
                ("usage", "Kullanım Alanları", $"{db.UsageAreas.Count()} alan, gerçek örnekler", Theme.IconGlobe),
                ("mathematicians", "Ünlü Matematikçiler", $"{people.Count} hayat hikâyesi", Theme.IconPeople),
                ("unsolved", "Çözülemeyen Problemler", $"{db.UnsolvedProblems.Count()} bölümlük belgesel", Theme.IconVideo),
                ("lessons", "Konu Anlatımları", $"{db.Topics.Count(t => t.ParentId != null)} konu", Theme.IconLibrary),
                ("tests", "Testler", $"{db.Questions.Count()} soru", Theme.IconTest),
                ("olympiad", "Olimpiyat Soruları", $"{db.OlympiadProblems.Count()} soru ve çözüm", Theme.IconStar),
                ("posts", "Akademik Paylaşımlar", $"{db.Posts.Count()} paylaşım", Theme.IconChat),
                ("courses", "Eğitimler", $"{upcoming} yaklaşan eğitim", Theme.IconEducation),
            };

            tiles.Groups.Clear();
            var group = new TileGroup();
            tiles.Groups.Add(group);
            for (int i = 0; i < cards.Length; i++)
            {
                var c = cards[i];
                var color = Theme.PaletteAt(i);
                var item = new TileItem { ItemSize = TileItemSize.Wide, Tag = c.key, AllowHtmlText = DefaultBoolean.True };
                item.AppearanceItem.Normal.BackColor = color;
                item.AppearanceItem.Normal.BorderColor = color;

                var icon = new TileItemElement();
                icon.ImageOptions.Image = Theme.Icon(c.icon, Color.White, Theme.Px(30));
                icon.ImageOptions.ImageAlignment = TileItemContentAlignment.TopLeft;

                var text = new TileItemElement
                {
                    Text = $"<b><size=+1>{c.title}</size></b><br>{c.info}",
                    TextAlignment = TileItemContentAlignment.BottomLeft
                };
                text.Appearance.Normal.Font = new Font("Segoe UI", 9.5f);
                text.Appearance.Normal.ForeColor = Color.White;

                item.Elements.Add(icon);
                item.Elements.Add(text);
                group.Items.Add(item);
            }

            // ---- Son paylaşımlar ----
            var posts = db.Posts
                .Include(p => p.Author).Include(p => p.Topic).Include(p => p.Reviews)
                .OrderByDescending(p => p.CreatedAt)
                .Take(10)
                .AsEnumerable()
                .Select(PostsModule.ToRow)
                .ToList();
            Ui.Bind(gridPosts, viewPosts, posts);

            // ---- Yaklaşan eğitimler ----
            int me = Session.UserId;
            var courses = db.Courses.Include(c => c.Instructor).Include(c => c.Topic).Include(c => c.Enrollments)
                .Where(c => c.StartDate >= DateTime.Now)
                .OrderBy(c => c.StartDate)
                .Take(8)
                .AsEnumerable()
                .Select(c => new UpcomingCourseRow
                {
                    Title = c.Title,
                    Instructor = c.Instructor.FullName,
                    StartDate = c.StartDate,
                    Seats = $"{c.Enrollments.Count} / {c.Capacity}"
                })
                .ToList();
            Ui.Bind(gridCourses, viewCourses, courses);
        }
    }
}
