using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using MatematikAkademi.Data;
using MatematikAkademi.Forms;
using MatematikAkademi.Helpers;
using MatematikAkademi.Models;

namespace MatematikAkademi.Modules
{
    /// <summary>
    /// Olimpiyat soruları: solda problem listesi (konuya göre filtre), sağda problem metni.
    /// İpucu ve çözüm, öğrenci önce kendisi denesin diye düğmeye basılınca açılır.
    /// </summary>
    public class OlympiadModule : XtraUserControl, IRefreshable
    {
        private const string HintHidden = "İpucu gizli. Takılırsanız \"İpucunu Göster\" düğmesine basın.";
        private const string SolutionHidden = "Önce problemi kendiniz çözmeyi deneyin. Hazır olduğunuzda \"Çözümü Göster\" düğmesine basın.";

        private readonly GridControl grid;
        private readonly GridView view;
        private readonly ComboBoxEdit cmbCategory = new();
        private readonly LabelControl lblTitle;
        private readonly LabelControl lblMeta;
        private readonly MemoEdit memoStatement;
        private readonly MemoEdit memoHint;
        private readonly MemoEdit memoSolution;
        private readonly SimpleButton btnHint;
        private readonly SimpleButton btnSolution;
        private List<OlympiadProblem> problems = new();
        private OlympiadProblem current;
        private bool hintOpen, solutionOpen, loaded;

        public OlympiadModule()
        {
            var split = new SplitContainerControl { Dock = DockStyle.Fill, SplitterPosition = Theme.Px(560) };

            // ---- Sol: liste ----
            cmbCategory.Properties.Items.AddRange(new object[] { "Tüm Konular", "Sayılar Teorisi", "Cebir", "Geometri", "Kombinatorik" });
            cmbCategory.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            cmbCategory.SelectedIndex = 0;
            cmbCategory.Width = Theme.Px(200);
            cmbCategory.Margin = new Padding(Theme.Px(4), Theme.Px(8), Theme.Px(4), Theme.Px(4));
            cmbCategory.SelectedIndexChanged += (_, _) => BindList();

            grid = Ui.Grid(out view, showFindPanel: true);
            view.FocusedRowChanged += (_, _) => ShowSelected();
            view.RowCellStyle += (_, e) =>
            {
                if (e.Column.FieldName != nameof(OlympiadRow.Difficulty)) return;
                e.Appearance.ForeColor = (e.CellValue as string) switch
                {
                    "Kolay" => Theme.Success,
                    "Orta" => Theme.Warning,
                    "Zor" => Theme.Danger,
                    _ => e.Appearance.ForeColor
                };
                e.Appearance.Font = new Font("Segoe UI Semibold", 9.75f);
            };

            split.Panel1.Controls.Add(grid);
            split.Panel1.Controls.Add(Ui.Toolbar(cmbCategory));

            // ---- Sağ: problem kartı ----
            var right = new Panel { Dock = DockStyle.Fill, Padding = new Padding(Theme.Px(10), 0, 0, 0) };

            lblTitle = Ui.Title("Bir problem seçin");
            lblMeta = Ui.Text("");
            lblMeta.Appearance.ForeColor = Theme.Muted;

            var grpStatement = new GroupControl { Text = "Problem", Dock = DockStyle.Top, Height = Theme.Px(130) };
            memoStatement = Ui.ReadOnlyMemo();
            memoStatement.Properties.Appearance.Font = new Font("Segoe UI", 12f);
            grpStatement.Controls.Add(memoStatement);

            btnHint = Ui.Button("İpucunu Göster", (_, _) => ToggleHint(), 170);
            btnSolution = Theme.PrimaryButton("Çözümü Göster", (_, _) => ToggleSolution());
            var buttons = Ui.Toolbar(btnHint, btnSolution);

            var grpHint = new GroupControl { Text = "İpucu", Dock = DockStyle.Top, Height = Theme.Px(88) };
            memoHint = Ui.ReadOnlyMemo();
            grpHint.Controls.Add(memoHint);

            var grpSolution = new GroupControl { Text = "Çözüm", Dock = DockStyle.Fill };
            memoSolution = Ui.ReadOnlyMemo();
            memoSolution.Properties.Appearance.Font = new Font("Segoe UI", 11.5f);
            grpSolution.Controls.Add(memoSolution);

            right.Controls.Add(grpSolution);
            right.Controls.Add(new Panel { Dock = DockStyle.Top, Height = Theme.Px(8) });
            right.Controls.Add(grpHint);
            right.Controls.Add(buttons);
            right.Controls.Add(grpStatement);
            right.Controls.Add(lblMeta);
            right.Controls.Add(lblTitle);
            split.Panel2.Controls.Add(right);

            Controls.Add(split);
            Controls.Add(Theme.PageHeader("Olimpiyat Soruları",
                "Uluslararası Matematik Olimpiyatı'ndan (IMO) ve klasik yarışma problemlerinden seçmeler. " +
                "Önce kendiniz çözmeyi deneyin; takılırsanız ipucuna, ardından adım adım çözüme bakın."));
        }

        public void RefreshData()
        {
            if (loaded) return;
            loaded = true;

            using var db = new AppDbContext();
            problems = db.OlympiadProblems.OrderBy(p => p.SortOrder).ToList();
            BindList();
        }

        private void BindList()
        {
            string cat = cmbCategory.SelectedIndex > 0 ? cmbCategory.Text : null;
            var rows = problems
                .Where(p => cat == null || p.Category == cat)
                .Select(p => new OlympiadRow { Id = p.Id, Source = p.Source, Title = p.Title, Category = p.Category, Difficulty = p.Difficulty })
                .ToList();
            Ui.Bind(grid, view, rows);

            // Sütun oranları: problem adı geniş, zorluk dar
            void W(string field, int width) { var c = view.Columns.ColumnByFieldName(field); if (c != null) c.Width = width; }
            W(nameof(OlympiadRow.Source), 150);
            W(nameof(OlympiadRow.Title), 230);
            W(nameof(OlympiadRow.Category), 105);
            W(nameof(OlympiadRow.Difficulty), 60);
            ShowSelected();
        }

        private void ShowSelected()
        {
            var row = Ui.FocusedRow<OlympiadRow>(view);
            current = row == null ? null : problems.FirstOrDefault(p => p.Id == row.Id);
            if (current == null) return;

            lblTitle.Text = current.Title;
            lblMeta.Text = $"{current.Source}   ·   {current.Category}   ·   Zorluk: {current.Difficulty}";
            memoStatement.Text = current.Statement;

            hintOpen = solutionOpen = false;
            UpdateReveal();
        }

        private void ToggleHint()
        {
            if (current == null) return;
            hintOpen = !hintOpen;
            UpdateReveal();
        }

        private void ToggleSolution()
        {
            if (current == null) return;
            solutionOpen = !solutionOpen;
            UpdateReveal();
        }

        private void UpdateReveal()
        {
            memoHint.Text = hintOpen ? current.Hint : HintHidden;
            memoSolution.Text = solutionOpen ? current.Solution : SolutionHidden;
            btnHint.Text = hintOpen ? "İpucunu Gizle" : "İpucunu Göster";
            btnSolution.Text = solutionOpen ? "Çözümü Gizle" : "Çözümü Göster";
        }
    }
}
