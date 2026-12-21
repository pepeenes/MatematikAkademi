using DevExpress.Utils;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;
using MatematikAkademi.Helpers;
using MatematikAkademi.Modules;
using MatematikAkademi.Services;

namespace MatematikAkademi.Forms
{
    /// <summary>
    /// Ana pencere: solda AccordionControl menüsü, sağda seçilen modül (XtraUserControl).
    /// </summary>
    public class MainForm : XtraForm
    {
        private readonly AccordionControl accordion = new();
        private readonly PanelControl contentPanel = new();
        private readonly LabelControl lblHeader = new();
        private readonly Dictionary<string, Control> modules = new();

        public bool LogoutRequested { get; private set; }

        public MainForm()
        {
            Text = "Matematik Akademi";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1300, 820);
            MinimumSize = new Size(1000, 650);
            WindowState = FormWindowState.Maximized;

            // ---- İçerik alanı ----
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            contentPanel.Padding = new Padding(12);

            // ---- Sol menü ----
            accordion.Dock = DockStyle.Left;
            accordion.Width = 250;
            accordion.AllowItemSelection = true;
            BuildMenu();
            accordion.ElementClick += (_, e) =>
            {
                if (e.Element.Style == ElementStyle.Item && e.Element.Tag is string key)
                    ShowModule(key);
            };

            // ---- Üst başlık ----
            var header = new PanelControl { Dock = DockStyle.Top, Height = 58, Padding = new Padding(16, 6, 12, 6) };

            lblHeader.Text = "∑  Matematik Akademi";
            lblHeader.Dock = DockStyle.Fill;
            lblHeader.AutoSizeMode = LabelAutoSizeMode.None;
            lblHeader.Appearance.Font = new Font("Segoe UI Semibold", 17f);
            lblHeader.Appearance.TextOptions.VAlignment = VertAlignment.Center;

            var u = Session.CurrentUser;
            var lblUser = new LabelControl
            {
                Text = $"{u.FullName}  ({u.Title})",
                Dock = DockStyle.Right,
                AutoSizeMode = LabelAutoSizeMode.None,
                Width = 320
            };
            lblUser.Appearance.TextOptions.HAlignment = HorzAlignment.Far;
            lblUser.Appearance.TextOptions.VAlignment = VertAlignment.Center;
            lblUser.Padding = new Padding(0, 0, 12, 0);

            var btnLogout = new SimpleButton { Text = "Çıkış Yap", Dock = DockStyle.Right, Width = 110 };
            btnLogout.Click += (_, _) =>
            {
                if (!Ui.Confirm("Oturumu kapatmak istiyor musunuz?")) return;
                LogoutRequested = true;
                Session.CurrentUser = null;
                Close();
            };

            header.Controls.Add(lblHeader);
            header.Controls.Add(lblUser);
            header.Controls.Add(btnLogout);

            // Dock sırası: önce Fill, sonra Left, en son Top eklenir
            Controls.Add(contentPanel);
            Controls.Add(accordion);
            Controls.Add(header);

            Load += (_, _) => ShowModule("history");
        }

        private void BuildMenu()
        {
            AccordionControlElement Group(string text)
            {
                var g = new AccordionControlElement { Text = text, Style = ElementStyle.Group, Expanded = true };
                accordion.Elements.Add(g);
                return g;
            }

            void Item(AccordionControlElement group, string text, string key) =>
                group.Elements.Add(new AccordionControlElement { Text = text, Style = ElementStyle.Item, Tag = key });

            var gMath = Group("Matematik");
            Item(gMath, "Ana Sayfa", "home");
            Item(gMath, "Matematiğin Kısa Tarihi", "history");
            Item(gMath, "Kullanım Alanları", "usage");

            var gLearn = Group("Öğren");
            Item(gLearn, "Konu Anlatımları", "lessons");
            Item(gLearn, "Testler", "tests");

            var gAcademy = Group("Akademi");
            Item(gAcademy, "Paylaşımlar (Blog / Teorem / Hipotez)", "posts");
            Item(gAcademy, "Eğitimler", "courses");

            var gAccount = Group("Hesabım");
            Item(gAccount, "Profilim", "profile");
        }

        /// <summary>Modülü oluşturur (ilk seferde) ve içerik alanında gösterir.</summary>
        public void ShowModule(string key)
        {
            if (!modules.TryGetValue(key, out var module))
            {
                module = key switch
                {
                    "history" => new HistoryModule(),
                    "usage" => new UsageAreasModule(),
                    "lessons" => new LessonsModule(),
                    "tests" => new TestsModule(),
                    "posts" => new PostsModule(),
                    "courses" => new CoursesModule(),
                    _ => null
                };
                if (module == null)
                {
                    Ui.Info("Bu bölüm henüz geliştirme aşamasında.");
                    return;
                }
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

    /// <summary>Modül her gösterildiğinde verilerini yenilemesi için.</summary>
    public interface IRefreshable
    {
        void RefreshData();
    }
}
