using DevExpress.Utils;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;
using MatematikAkademi.Helpers;
using MatematikAkademi.Modules;
using MatematikAkademi.Services;

namespace MatematikAkademi.Forms
{
    /// <summary>
    /// Ana pencere: üstte kurum bandı, solda simgeli AccordionControl menüsü,
    /// ortada seçilen sayfa (XtraUserControl), altta bilgi şeridi.
    /// </summary>
    public class MainForm : XtraForm
    {
        private readonly AccordionControl accordion = new();
        private readonly PanelControl contentPanel = new();
        private readonly Dictionary<string, Control> modules = new();

        public bool LogoutRequested { get; private set; }

        public MainForm()
        {
            Text = "Matematik Akademi — Matematik Eğitim ve Araştırma Platformu";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1300, 820);
            MinimumSize = new Size(1050, 680);
            WindowState = FormWindowState.Maximized;

            // ---- İçerik alanı ----
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            contentPanel.Padding = new Padding(Theme.Px(20), Theme.Px(14), Theme.Px(20), Theme.Px(14));

            // ---- Sol menü ----
            accordion.Dock = DockStyle.Left;
            accordion.Width = Theme.Px(270);
            accordion.AllowItemSelection = true;
            accordion.Appearance.Group.Normal.Font = new Font("Segoe UI Semibold", 9.5f);
            accordion.Appearance.Group.Normal.ForeColor = Theme.Muted;
            accordion.Appearance.Item.Normal.Font = new Font("Segoe UI", 10.5f);
            BuildMenu();
            accordion.ElementClick += (_, e) =>
            {
                if (e.Element.Style == ElementStyle.Item && e.Element.Tag is string key)
                    ShowModule(key);
            };

            // Dock sırası: önce Fill, sonra Left, en son Top/Bottom eklenir
            Controls.Add(contentPanel);
            Controls.Add(accordion);
            Controls.Add(BuildFooter());
            Controls.Add(new Panel { Dock = DockStyle.Top, Height = Theme.Px(3), BackColor = Theme.Gold });
            Controls.Add(BuildHeader());

            Load += (_, _) => ShowModule("home");
        }

        // ---------------- Üst kurum bandı ----------------
        private Control BuildHeader()
        {
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = Theme.Px(74),
                BackColor = Theme.Navy,
                Padding = new Padding(Theme.Px(20), Theme.Px(10), Theme.Px(18), Theme.Px(10))
            };

            var logo = new LabelControl { Text = "∑", Dock = DockStyle.Left, AutoSizeMode = LabelAutoSizeMode.None, Width = Theme.Px(54) };
            logo.Appearance.BackColor = Color.Transparent;
            logo.Appearance.Font = new Font("Cambria", 30f, FontStyle.Bold);
            logo.Appearance.ForeColor = Theme.Gold;
            logo.Appearance.TextOptions.VAlignment = VertAlignment.Center;

            var titles = new Panel { Dock = DockStyle.Fill, Padding = new Padding(Theme.Px(6), Theme.Px(2), 0, 0) };
            titles.Controls.Add(Theme.BandLabel("Matematik Eğitim ve Araştırma Platformu", 9.5f, Theme.OnDark));
            titles.Controls.Add(Theme.BandLabel("Matematik Akademi", 17f, Color.White, bold: true));

            // Sağ: kullanıcı bilgisi + çıkış
            var right = new Panel { Dock = DockStyle.Right, Width = Theme.Px(440), Padding = new Padding(0, Theme.Px(6), 0, Theme.Px(6)) };

            var btnLogout = new SimpleButton { Text = "Çıkış Yap", Dock = DockStyle.Right, Width = Theme.Px(120) };
            btnLogout.ImageOptions.Image = Theme.Icon(Theme.IconPower, Theme.Navy, Theme.Px(16));
            btnLogout.Click += (_, _) =>
            {
                if (!Ui.Confirm("Oturumu kapatmak istiyor musunuz?")) return;
                LogoutRequested = true;
                Session.CurrentUser = null;
                Close();
            };

            var u = Session.CurrentUser;
            var userBox = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, Theme.Px(14), 0) };
            var lblTitle = Theme.BandLabel(u.Title ?? "", 9f, Theme.OnDark);
            lblTitle.Appearance.TextOptions.HAlignment = HorzAlignment.Far;
            var lblName = Theme.BandLabel(u.FullName, 11f, Color.White, bold: true);
            lblName.Appearance.TextOptions.HAlignment = HorzAlignment.Far;
            userBox.Controls.Add(lblTitle);
            userBox.Controls.Add(lblName);

            right.Controls.Add(userBox);
            right.Controls.Add(btnLogout);

            header.Controls.Add(titles);
            header.Controls.Add(right);
            header.Controls.Add(logo);
            return header;
        }

        // ---------------- Alt bilgi şeridi ----------------
        private static Control BuildFooter()
        {
            var footer = new Panel { Dock = DockStyle.Bottom, Height = Theme.Px(30), BackColor = Theme.NavyDark };
            var lbl = Theme.BandLabel(
                $"© {DateTime.Now.Year} Matematik Akademi   ·   Matematiğin Kullanım Alanları ve Kısa Tarihi   ·   C# WinForms + DevExpress Dönem Projesi",
                8.5f, Theme.OnDark, dock: DockStyle.Fill);
            lbl.AutoSizeMode = LabelAutoSizeMode.None;
            lbl.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
            lbl.Appearance.TextOptions.VAlignment = VertAlignment.Center;
            footer.Controls.Add(lbl);
            return footer;
        }

        // ---------------- Menü ----------------
        private void BuildMenu()
        {
            AccordionControlElement Group(string text)
            {
                var g = new AccordionControlElement { Text = text, Style = ElementStyle.Group, Expanded = true };
                accordion.Elements.Add(g);
                return g;
            }

            void Item(AccordionControlElement group, string text, string key, char icon)
            {
                var el = new AccordionControlElement { Text = text, Style = ElementStyle.Item, Tag = key };
                el.ImageOptions.Image = Theme.Icon(icon, Theme.Navy, Theme.Px(20));
                group.Elements.Add(el);
            }

            var gHome = Group("GENEL");
            Item(gHome, "Ana Sayfa", "home", Theme.IconHome);

            var gExplore = Group("KEŞFET");
            Item(gExplore, "Matematiğin Kısa Tarihi", "history", Theme.IconHistory);
            Item(gExplore, "Kullanım Alanları", "usage", Theme.IconGlobe);
            Item(gExplore, "Ünlü Matematikçiler", "mathematicians", Theme.IconPeople);
            Item(gExplore, "Çözülemeyen Problemler", "unsolved", Theme.IconVideo);

            var gLearn = Group("ÖĞREN");
            Item(gLearn, "Konu Anlatımları", "lessons", Theme.IconLibrary);
            Item(gLearn, "Testler", "tests", Theme.IconTest);
            Item(gLearn, "Olimpiyat Soruları", "olympiad", Theme.IconStar);

            var gAcademy = Group("AKADEMİ");
            Item(gAcademy, "Akademik Paylaşımlar", "posts", Theme.IconChat);
            Item(gAcademy, "Eğitimler", "courses", Theme.IconEducation);

            var gAccount = Group("HESABIM");
            Item(gAccount, "Profilim", "profile", Theme.IconContact);
        }

        /// <summary>Sayfayı oluşturur (ilk seferde) ve içerik alanında gösterir.</summary>
        public void ShowModule(string key)
        {
            if (!modules.TryGetValue(key, out var module))
            {
                module = key switch
                {
                    "home" => new HomeModule(this),
                    "history" => new HistoryModule(),
                    "usage" => new UsageAreasModule(),
                    "mathematicians" => new MathematiciansModule(),
                    "unsolved" => new UnsolvedModule(),
                    "lessons" => new LessonsModule(),
                    "tests" => new TestsModule(),
                    "olympiad" => new OlympiadModule(),
                    "posts" => new PostsModule(),
                    "courses" => new CoursesModule(),
                    "profile" => new ProfileModule(),
                    _ => null
                };
                if (module == null) return;
                module.Dock = DockStyle.Fill;
                modules[key] = module;
            }

            contentPanel.SuspendLayout();
            contentPanel.Controls.Clear();
            contentPanel.Controls.Add(module);
            contentPanel.ResumeLayout();

            if (module is IRefreshable r) r.RefreshData();

            // Menüde ilgili öğeyi seçili göster
            foreach (var group in accordion.Elements)
                foreach (var el in group.Elements)
                    if (el.Tag as string == key) accordion.SelectedElement = el;
        }
    }

    /// <summary>Sayfa her gösterildiğinde verilerini yenilemesi için.</summary>
    public interface IRefreshable
    {
        void RefreshData();
    }
}
