using DevExpress.XtraEditors;
using MatematikAkademi.Data;
using MatematikAkademi.Forms;
using MatematikAkademi.Helpers;

namespace MatematikAkademi.Modules
{
    /// <summary>Matematiğin kullanım alanları: renkli kutucuklar (TileControl) + seçilen alanın açıklaması.</summary>
    public class UsageAreasModule : XtraUserControl, IRefreshable
    {
        private readonly TileControl tiles = new();
        private readonly GroupControl detailGroup;
        private readonly MemoEdit memo;
        private bool loaded;

        public UsageAreasModule()
        {
            tiles.Dock = DockStyle.Fill;
            tiles.AllowDrag = false;
            tiles.ItemSize = 125;
            tiles.Orientation = Orientation.Vertical;
            tiles.ItemClick += (_, e) =>
            {
                if (e.Item.Tag is UsageArea area) ShowDetail(area);
            };

            detailGroup = new GroupControl { Text = "Bir alan seçin", Dock = DockStyle.Bottom, Height = 260 };
            memo = Ui.ReadOnlyMemo();
            detailGroup.Controls.Add(memo);

            Controls.Add(tiles);
            Controls.Add(detailGroup);
            Controls.Add(Ui.Text(
                "Matematik yalnızca okulda öğrenilen bir ders değil; bilimden teknolojiye, sanattan günlük yaşama kadar her yerde kullanılan ortak bir dildir. " +
                "Ayrıntılarını görmek için bir kutucuğa tıklayın."));
            Controls.Add(Ui.Title("Matematiğin Kullanım Alanları"));
        }

        public void RefreshData()
        {
            if (loaded) return;
            loaded = true;

            using var db = new AppDbContext();
            var areas = db.UsageAreas.OrderBy(a => a.SortOrder).ToList();

            var group = new TileGroup();
            tiles.Groups.Add(group);

            foreach (var a in areas)
            {
                var color = ColorTranslator.FromHtml(a.ColorHex);
                var item = new TileItem { ItemSize = TileItemSize.Wide, Tag = a };
                item.AppearanceItem.Normal.BackColor = color;
                item.AppearanceItem.Normal.BorderColor = color;

                var title = new TileItemElement { Text = a.Name, TextAlignment = TileItemContentAlignment.TopLeft };
                title.Appearance.Normal.Font = new Font("Segoe UI Semibold", 11.5f);
                title.Appearance.Normal.ForeColor = Color.White;

                var sub = new TileItemElement { Text = a.ShortText, TextAlignment = TileItemContentAlignment.BottomLeft };
                sub.Appearance.Normal.ForeColor = Color.White;

                item.Elements.Add(title);
                item.Elements.Add(sub);
                group.Items.Add(item);
            }

            if (areas.Count > 0) ShowDetail(areas[0]);
        }

        private void ShowDetail(UsageArea a)
        {
            detailGroup.Text = a.Name;
            memo.Text = a.Description + "\r\n\r\nÖRNEKLER\r\n" + a.Examples;
        }
    }
}
