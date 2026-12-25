using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using MatematikAkademi.Data;
using MatematikAkademi.Models;
using Microsoft.EntityFrameworkCore;

namespace MatematikAkademi.Helpers
{
    /// <summary>Formlarda sık kullanılan DevExpress kontrollerini oluşturan yardımcı metotlar.</summary>
    public static class Ui
    {
        public static readonly Font TitleFont = new("Segoe UI Semibold", 18f);
        public static readonly Font SubTitleFont = new("Segoe UI Semibold", 12f);
        public static readonly Font ContentFont = new("Segoe UI", 11f);

        // ---------------- Mesaj kutuları ----------------
        public static void Info(string message) =>
            XtraMessageBox.Show(message, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

        public static void Warn(string message) =>
            XtraMessageBox.Show(message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        public static void Error(string message) =>
            XtraMessageBox.Show(message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

        public static bool Confirm(string message) =>
            XtraMessageBox.Show(message, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        // ---------------- Etiketler ----------------
        public static LabelControl Title(string text, DockStyle dock = DockStyle.Top)
        {
            var lbl = new LabelControl
            {
                Text = text,
                Dock = dock,
                AutoSizeMode = LabelAutoSizeMode.Vertical,
                Padding = new Padding(4, 8, 4, 8)
            };
            lbl.Appearance.Font = TitleFont;
            lbl.Appearance.ForeColor = Theme.Navy;
            lbl.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
            return lbl;
        }

        public static LabelControl Text(string text, DockStyle dock = DockStyle.Top, Font font = null)
        {
            var lbl = new LabelControl
            {
                Text = text,
                Dock = dock,
                AutoSizeMode = LabelAutoSizeMode.Vertical,
                Padding = new Padding(4, 2, 4, 6)
            };
            lbl.Appearance.Font = font ?? new Font("Segoe UI", 10f);
            lbl.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
            return lbl;
        }

        // ---------------- Butonlar ----------------
        public static SimpleButton Button(string text, EventHandler onClick, int width = 150)
        {
            var btn = new SimpleButton { Text = text, Width = width, Height = 32, Margin = new Padding(4) };
            if (onClick != null) btn.Click += onClick;
            return btn;
        }

        /// <summary>Üstte butonların yan yana dizildiği bir araç çubuğu paneli.</summary>
        public static FlowLayoutPanel Toolbar(params Control[] controls)
        {
            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 50,
                Padding = new Padding(2, 4, 2, 2),
                WrapContents = false,
                AutoScroll = false
            };
            flow.Controls.AddRange(controls);
            return flow;
        }

        // ---------------- Salt okunur metin alanı ----------------
        public static MemoEdit ReadOnlyMemo()
        {
            var memo = new MemoEdit { Dock = DockStyle.Fill };
            memo.Properties.ReadOnly = true;
            memo.Properties.WordWrap = true;
            memo.Properties.ScrollBars = ScrollBars.Vertical;
            memo.Properties.Appearance.Font = ContentFont;
            return memo;
        }

        // ---------------- Grid ----------------
        public static GridControl Grid(out GridView view, bool showFindPanel = false)
        {
            var grid = new GridControl { Dock = DockStyle.Fill };
            view = new GridView(grid);
            grid.MainView = view;
            grid.ViewCollection.Add(view);

            view.OptionsBehavior.Editable = false;
            view.OptionsBehavior.ReadOnly = true;
            view.OptionsView.ShowGroupPanel = false;
            view.OptionsView.ShowIndicator = false;
            view.OptionsSelection.EnableAppearanceFocusedCell = false;
            view.OptionsView.EnableAppearanceEvenRow = true;
            view.OptionsFind.AlwaysVisible = showFindPanel;
            view.FocusRectStyle = DrawFocusRectStyle.RowFocus;
            view.RowHeight = Theme.Px(30);
            view.Appearance.HeaderPanel.Font = new Font("Segoe UI Semibold", 9.75f);
            view.Appearance.HeaderPanel.ForeColor = Theme.Navy;
            return grid;
        }

        /// <summary>Grid'e veri bağlar; ilk bağlamada sütunları oluşturur ve tarih biçimlerini ayarlar.</summary>
        public static void Bind(GridControl grid, GridView view, object data)
        {
            grid.DataSource = data;
            // Sütun ayarları yalnızca ilk bağlamada bir kez yapılır.
            // (Grid sütunları kendiliğinden de oluşturabildiği için sütun sayısına değil Tag'e bakılır.)
            if (view.Tag == null)
            {
                view.Tag = "init";
                if (view.Columns.Count == 0) view.PopulateColumns();
                foreach (DevExpress.XtraGrid.Columns.GridColumn col in view.Columns)
                {
                    if (col.ColumnType == typeof(DateTime))
                    {
                        // Tarih + saat gösterimi (varsayılan tarih editörü saati gizlediği için metin editörü kullanılır)
                        var dateText = new RepositoryItemTextEdit();
                        dateText.DisplayFormat.FormatType = FormatType.DateTime;
                        dateText.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
                        grid.RepositoryItems.Add(dateText);
                        col.ColumnEdit = dateText;
                    }
                    if (col.FieldName == "Id" || col.FieldName.EndsWith("Id"))
                        col.Visible = false;
                }
            }
            view.BestFitColumns();
        }

        /// <summary>Başlıksız, iki satırlı (HTML) liste görünümü: bölüm ve kişi listeleri için.</summary>
        public static GridControl ListGrid(out GridView view)
        {
            var grid = Grid(out view);
            view.OptionsView.ShowColumnHeaders = false;
            view.OptionsView.RowAutoHeight = true;
            view.OptionsView.EnableAppearanceEvenRow = false;
            view.OptionsView.ShowVerticalLines = DefaultBoolean.False;
            view.OptionsSelection.EnableAppearanceHideSelection = false;
            view.Appearance.FocusedRow.BackColor = Theme.Navy;
            view.Appearance.FocusedRow.ForeColor = Color.White;
            view.Appearance.SelectedRow.BackColor = Theme.Navy;
            view.Appearance.SelectedRow.ForeColor = Color.White;
            view.Appearance.Row.Font = new Font("Segoe UI", 10f);
            return grid;
        }

        /// <summary>ListGrid'e veri bağlar; "Html" sütununu biçimli metin olarak gösterir.</summary>
        public static void BindHtmlList(GridControl grid, GridView view, object data)
        {
            Bind(grid, view, data);
            var col = view.Columns.ColumnByFieldName("Html");
            if (col != null && col.ColumnEdit == null)
            {
                var html = new RepositoryItemHypertextLabel();
                grid.RepositoryItems.Add(html);
                col.ColumnEdit = html;
            }
        }

        public static T FocusedRow<T>(GridView view) where T : class =>
            view.GetFocusedRow() as T;

        // ---------------- Konu listeleri ----------------
        /// <summary>Alt konular (yaprak konular) — "Kategori › Konu" biçiminde.</summary>
        public static List<TopicLookup> LeafTopics()
        {
            using var db = new AppDbContext();
            return db.Topics.Include(t => t.Parent)
                .Where(t => t.ParentId != null)
                .OrderBy(t => t.Parent.SortOrder).ThenBy(t => t.SortOrder)
                .AsEnumerable()
                .Select(t => new TopicLookup { Id = t.Id, Name = $"{t.Parent.Name} › {t.Name}" })
                .ToList();
        }

        public static LookUpEdit TopicLookUp()
        {
            var lookUp = new LookUpEdit();
            lookUp.Properties.DataSource = LeafTopics();
            lookUp.Properties.DisplayMember = nameof(TopicLookup.Name);
            lookUp.Properties.ValueMember = nameof(TopicLookup.Id);
            lookUp.Properties.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo(nameof(TopicLookup.Name), "Konu"));
            lookUp.Properties.ShowHeader = false;
            lookUp.Properties.NullText = "(Konu seçilmedi)";
            lookUp.Properties.AllowNullInput = DefaultBoolean.True;
            return lookUp;
        }
    }
}
