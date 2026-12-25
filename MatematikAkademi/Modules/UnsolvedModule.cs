using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using MatematikAkademi.Data;
using MatematikAkademi.Forms;
using MatematikAkademi.Helpers;
using MatematikAkademi.Models;

namespace MatematikAkademi.Modules
{
    /// <summary>
    /// Çözülemeyen problemler: her problem bir belgesel bölümü gibi anlatılır.
    /// Solda bölüm listesi; sağda koyu bir "başlık kartı" ve hikâye metni; altta önceki/sonraki bölüm.
    /// </summary>
    public class UnsolvedModule : XtraUserControl, IRefreshable
    {
        private readonly GridControl grid;
        private readonly GridView view;
        private readonly LabelControl lblEpisode;
        private readonly LabelControl lblTitle;
        private readonly LabelControl lblTagline;
        private readonly LabelControl lblFacts;
        private readonly MemoEdit memoStory;
        private readonly SimpleButton btnPrev;
        private readonly SimpleButton btnNext;
        private List<UnsolvedProblem> episodes = new();
        private bool loaded;

        public UnsolvedModule()
        {
            var split = new SplitContainerControl { Dock = DockStyle.Fill, SplitterPosition = Theme.Px(330) };

            // ---- Sol: bölüm listesi ----
            grid = Ui.ListGrid(out view);
            view.FocusedRowChanged += (_, _) => ShowSelected();
            var listGroup = new GroupControl { Text = "Bölümler", Dock = DockStyle.Fill };
            listGroup.Controls.Add(grid);
            split.Panel1.Controls.Add(listGroup);

            // ---- Sağ: başlık kartı ----
            var titleCard = new Panel
            {
                Dock = DockStyle.Top,
                Height = Theme.Px(200),
                BackColor = Theme.NavyDark,
                Padding = new Padding(Theme.Px(30), Theme.Px(20), Theme.Px(30), Theme.Px(16))
            };
            lblFacts = Theme.BandLabel("", 9.5f, Theme.Gold);
            lblTagline = Theme.BandLabel("", 12f, Theme.OnDark);
            lblTagline.Appearance.Font = new Font("Georgia", 12.5f, FontStyle.Italic);
            lblTitle = Theme.BandLabel("", 24f, Color.White, bold: true);
            lblEpisode = Theme.BandLabel("", 9f, Theme.Gold, bold: true);
            titleCard.Controls.Add(lblFacts);
            titleCard.Controls.Add(lblTagline);
            titleCard.Controls.Add(lblTitle);
            titleCard.Controls.Add(lblEpisode);

            // Hikâye metni: okuması rahat, tırnaklı (serif) yazı tipiyle
            memoStory = Ui.ReadOnlyMemo();
            memoStory.Properties.Appearance.Font = new Font("Georgia", 12.5f);
            memoStory.Properties.Appearance.ForeColor = Theme.TextDark;
            memoStory.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            var storyHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(Theme.Px(30), Theme.Px(18), Theme.Px(30), Theme.Px(8)) };
            storyHost.Controls.Add(memoStory);

            btnPrev = Ui.Button("◀  Önceki Bölüm", (_, _) => GoTo(-1), 170);
            btnNext = Theme.PrimaryButton("Sonraki Bölüm  ▶", (_, _) => GoTo(+1));
            var nav = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom, Height = Theme.Px(54), FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(Theme.Px(24), Theme.Px(8), Theme.Px(24), Theme.Px(8))
            };
            nav.Controls.Add(btnNext);
            nav.Controls.Add(btnPrev);

            var screen = new Panel { Dock = DockStyle.Fill, Padding = new Padding(Theme.Px(10), 0, 0, 0) };
            screen.Controls.Add(storyHost);
            screen.Controls.Add(nav);
            screen.Controls.Add(titleCard);
            split.Panel2.Controls.Add(screen);

            Controls.Add(split);
            Controls.Add(Theme.PageHeader("Çözülemeyen Problemler",
                "Matematiğin hâlâ cevap bekleyen büyük soruları, birer belgesel bölümü gibi. " +
                "Bir bölüm seçin; sorunun nasıl doğduğunu, neden önemli olduğunu ve bugüne kadar nelerin başarıldığını okuyun."));
        }

        public void RefreshData()
        {
            if (loaded) return;
            loaded = true;

            using var db = new AppDbContext();
            episodes = db.UnsolvedProblems.OrderBy(u => u.SortOrder).ToList();

            var rows = episodes.Select((u, i) => new ListRow
            {
                Id = u.Id,
                Html = $"<b><size=+1>{u.Title}</size></b><br><size=-1>BÖLÜM {i + 1}  ·  {u.Year}  ·  {u.Status}</size>"
            }).ToList();
            Ui.BindHtmlList(grid, view, rows);
            ShowSelected();
        }

        private int CurrentIndex()
        {
            var row = Ui.FocusedRow<ListRow>(view);
            return row == null ? -1 : episodes.FindIndex(u => u.Id == row.Id);
        }

        private void ShowSelected()
        {
            int i = CurrentIndex();
            if (i < 0) return;
            var u = episodes[i];

            lblEpisode.Text = $"BÖLÜM {i + 1} / {episodes.Count}";
            lblTitle.Text = u.Title;
            lblTagline.Text = u.Tagline;
            lblFacts.Text = $"Ortaya atılış: {u.Year}   ·   {u.ProposedBy}   ·   Alan: {u.Field}   ·   Ödül: {u.Prize}   ·   Durum: {u.Status}";

            memoStory.Text =
                u.Story + "\r\n\r\n" +
                "NEDEN ÖNEMLİ?\r\n" + u.WhyItMatters + "\r\n\r\n" +
                "BUGÜNE KADAR NE OLDU?\r\n" + u.Progress;
            memoStory.SelectionStart = 0;
            memoStory.ScrollToCaret();

            btnPrev.Enabled = i > 0;
            btnNext.Enabled = i < episodes.Count - 1;
        }

        private void GoTo(int delta)
        {
            int i = CurrentIndex() + delta;
            if (i < 0 || i >= episodes.Count) return;
            view.FocusedRowHandle = view.GetRowHandle(i);
        }
    }
}
