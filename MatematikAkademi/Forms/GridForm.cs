using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using MatematikAkademi.Helpers;

namespace MatematikAkademi.Forms
{
    /// <summary>Herhangi bir listeyi tablo halinde gösteren basit pencere (ör. katılımcı listesi).</summary>
    public class GridForm : XtraForm
    {
        public GridForm(string title, object data)
        {
            Text = title;
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(760, 460);

            var grid = Ui.Grid(out GridView view, showFindPanel: true);
            Controls.Add(grid);
            Load += (_, _) => Ui.Bind(grid, view, data);

            var btnExport = Ui.Button("Excel'e Aktar", (_, _) =>
            {
                using var dlg = new SaveFileDialog { Filter = "Excel Dosyası|*.xlsx", FileName = "liste.xlsx" };
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    grid.ExportToXlsx(dlg.FileName);
                    Ui.Info("Liste kaydedildi.");
                }
            });
            var bar = Ui.Toolbar(btnExport);
            bar.Dock = DockStyle.Bottom;
            Controls.Add(bar);
        }
    }
}
