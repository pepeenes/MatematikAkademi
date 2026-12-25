using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraTab;
using MatematikAkademi.Data;
using MatematikAkademi.Forms;
using MatematikAkademi.Helpers;
using MatematikAkademi.Models;

namespace MatematikAkademi.Modules
{
    /// <summary>
    /// Ünlü matematikçiler: solda kişi listesi, sağda profil kartı (baş harfli avatar)
    /// ve "Hayatı" / "Matematiğe Katkıları" sekmeleri.
    /// </summary>
    public class MathematiciansModule : XtraUserControl, IRefreshable
    {
        private readonly GridControl grid;
        private readonly GridView view;
        private readonly AvatarCircle avatar = new();
        private readonly LabelControl lblName;
        private readonly LabelControl lblYears;
        private readonly LabelControl lblField;
        private readonly LabelControl lblSummary;
        private readonly MemoEdit memoLife;
        private readonly MemoEdit memoContrib;
        private List<Mathematician> people = new();
        private bool loaded;

        public MathematiciansModule()
        {
            var split = new SplitContainerControl { Dock = DockStyle.Fill, SplitterPosition = Theme.Px(320) };

            // ---- Sol: kişi listesi ----
            grid = Ui.ListGrid(out view);
            view.FocusedRowChanged += (_, _) => ShowSelected();
            var listGroup = new GroupControl { Text = "Matematikçiler (doğum sırasına göre)", Dock = DockStyle.Fill };
            listGroup.Controls.Add(grid);
            split.Panel1.Controls.Add(listGroup);

            // ---- Sağ: profil kartı ----
            var profile = new Panel
            {
                Dock = DockStyle.Top,
                Height = Theme.Px(160),
                BackColor = Theme.Navy,
                Padding = new Padding(Theme.Px(26), Theme.Px(20), Theme.Px(26), Theme.Px(16))
            };
            avatar.Dock = DockStyle.Left;
            avatar.Width = Theme.Px(116);

            var texts = new Panel { Dock = DockStyle.Fill, Padding = new Padding(Theme.Px(22), 0, 0, 0) };
            lblSummary = Theme.BandLabel("", 10.5f, Color.White);
            lblField = Theme.BandLabel("", 9.5f, Theme.Gold, bold: true);
            lblYears = Theme.BandLabel("", 10f, Theme.OnDark);
            lblName = Theme.BandLabel("", 23f, Color.White, bold: true);
            texts.Controls.Add(lblSummary);
            texts.Controls.Add(lblField);
            texts.Controls.Add(lblYears);
            texts.Controls.Add(lblName);

            profile.Controls.Add(texts);
            profile.Controls.Add(avatar);

            var tabs = new XtraTabControl { Dock = DockStyle.Fill };
            memoLife = AddTab(tabs, "Hayatı");
            memoContrib = AddTab(tabs, "Matematiğe Katkıları");

            var right = new Panel { Dock = DockStyle.Fill, Padding = new Padding(Theme.Px(10), 0, 0, 0) };
            right.Controls.Add(tabs);
            right.Controls.Add(new Panel { Dock = DockStyle.Top, Height = Theme.Px(10) });
            right.Controls.Add(profile);
            split.Panel2.Controls.Add(right);

            Controls.Add(split);
            Controls.Add(Theme.PageHeader("Ünlü Matematikçiler",
                "Antik çağdan günümüze matematiğe yön vermiş insanların hayat hikâyeleri ve bıraktıkları miras. " +
                "Listeden bir isim seçin."));
        }

        private static MemoEdit AddTab(XtraTabControl tabs, string text)
        {
            var page = new XtraTabPage { Text = text, Padding = new Padding(Theme.Px(18), Theme.Px(14), Theme.Px(18), Theme.Px(10)) };
            var memo = Ui.ReadOnlyMemo();
            memo.Properties.Appearance.Font = new Font("Georgia", 12.5f);
            memo.Properties.Appearance.ForeColor = Theme.TextDark;
            memo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            page.Controls.Add(memo);
            tabs.TabPages.Add(page);
            return memo;
        }

        public void RefreshData()
        {
            if (loaded) return;
            loaded = true;

            using var db = new AppDbContext();
            people = db.Mathematicians.OrderBy(m => m.SortOrder).ToList();

            var rows = people.Select(m => new ListRow
            {
                Id = m.Id,
                Html = $"<b><size=+1>{m.Name}</size></b><br><size=-1>{m.Years}  ·  {m.Field}</size>"
            }).ToList();
            Ui.BindHtmlList(grid, view, rows);
            ShowSelected();
        }

        private void ShowSelected()
        {
            var row = Ui.FocusedRow<ListRow>(view);
            var m = row == null ? null : people.FirstOrDefault(p => p.Id == row.Id);
            if (m == null) return;

            avatar.Initials = Initials(m.Name);
            lblName.Text = m.Name;
            lblYears.Text = $"{m.Years}   ·   {m.Country}";
            lblField.Text = m.Field.ToUpper(new System.Globalization.CultureInfo("tr-TR"));
            lblSummary.Text = m.Summary;
            memoLife.Text = m.LifeStory;
            memoContrib.Text = m.Contributions;
        }

        /// <summary>"Carl Friedrich Gauss" → "CG", "Arşimet" → "A"</summary>
        private static string Initials(string name)
        {
            var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) return "";
            if (parts.Length == 1) return parts[0].Substring(0, 1);
            return $"{parts[0][0]}{parts[^1][0]}";
        }
    }
}
