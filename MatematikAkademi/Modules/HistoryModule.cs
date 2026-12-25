using DevExpress.Data;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using MatematikAkademi.Data;
using MatematikAkademi.Forms;
using MatematikAkademi.Helpers;

namespace MatematikAkademi.Modules
{
    /// <summary>Matematiğin kısa tarihi: dönemlere göre gruplanmış olaylar + seçilen olayın açıklaması.</summary>
    public class HistoryModule : XtraUserControl, IRefreshable
    {
        private readonly GridControl grid;
        private readonly GridView view;
        private readonly LabelControl lblTitle;
        private readonly LabelControl lblMeta;
        private readonly MemoEdit memo;
        private bool loaded;

        public HistoryModule()
        {
            var split = new SplitContainerControl { Dock = DockStyle.Fill, SplitterPosition = 640 };

            grid = Ui.Grid(out view, showFindPanel: true);
            split.Panel1.Controls.Add(grid);

            var detail = new GroupControl { Text = "Ayrıntı", Dock = DockStyle.Fill };
            memo = Ui.ReadOnlyMemo();
            lblMeta = Ui.Text("");
            lblMeta.Appearance.ForeColor = Color.DimGray;
            lblTitle = Ui.Title("Bir olay seçin");
            detail.Controls.Add(memo);
            detail.Controls.Add(lblMeta);
            detail.Controls.Add(lblTitle);
            split.Panel2.Controls.Add(detail);

            Controls.Add(split);
            Controls.Add(Ui.Text(
                "Matematik; Babil ve Mısır'daki pratik hesaplardan, Antik Yunan'ın ispat geleneğine, İslam dünyasındaki cebir çalışmalarından " +
                "Newton ve Leibniz'in kalkülüsüne ve bilgisayar çağına uzanan binlerce yıllık bir birikimdir. Soldan bir olay seçerek ayrıntısını okuyabilirsiniz."));
            Controls.Add(Ui.Title("Matematiğin Kısa Tarihi"));

            view.FocusedRowChanged += (_, _) => ShowDetail();
        }

        public void RefreshData()
        {
            if (loaded) return; // tarih verisi değişmediği için bir kez yüklemek yeterli
            loaded = true;

            using var db = new AppDbContext();
            var events = db.HistoryEvents.OrderBy(h => h.SortYear).ToList();
            Ui.Bind(grid, view, events);

            // Dönemlere göre grupla, her grubun içinde yıla göre sırala
            var colEra = view.Columns[nameof(HistoryEvent.Era)];
            if (colEra != null) colEra.GroupIndex = 0;

            var colSort = view.Columns.ColumnByFieldName(nameof(HistoryEvent.SortYear));
            if (colSort == null) colSort = view.Columns.AddField(nameof(HistoryEvent.SortYear));
            colSort.Visible = false;
            colSort.SortOrder = ColumnSortOrder.Ascending;

            var colDesc = view.Columns.ColumnByFieldName(nameof(HistoryEvent.Description));
            if (colDesc != null) colDesc.Visible = false;

            view.OptionsView.ShowGroupedColumns = false;
            view.ExpandAllGroups();
            view.BestFitColumns();

            var colYear = view.Columns.ColumnByFieldName(nameof(HistoryEvent.YearText));
            if (colYear != null) colYear.MinWidth = 110;
            var colPerson = view.Columns.ColumnByFieldName(nameof(HistoryEvent.Person));
            if (colPerson != null) colPerson.MinWidth = 160;

            // İlk veri satırını seç
            int first = view.GetVisibleRowHandle(0);
            if (view.IsGroupRow(first)) first = view.GetChildRowHandle(first, 0);
            view.FocusedRowHandle = first;
            ShowDetail();
        }

        private void ShowDetail()
        {
            if (view.GetFocusedRow() is not HistoryEvent h) return;

            lblTitle.Text = h.Title;
            lblMeta.Text = $"{h.YearText}  •  {h.Person}  •  {h.Era.Substring(3)}";
            memo.Text = h.Description;
        }
    }
}
