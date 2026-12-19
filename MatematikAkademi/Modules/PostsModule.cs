using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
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
    /// Akademik paylaşımlar: blog yazıları, teoremler, hipotezler ve çalışmalar.
    /// Kullanıcılar paylaşım ekler/düzenler/siler, başkalarının paylaşımlarını değerlendirir.
    /// </summary>
    public class PostsModule : XtraUserControl, IRefreshable
    {
        private readonly GridControl grid;
        private readonly GridView view;
        private readonly ComboBoxEdit cmbType = new();
        private readonly CheckEdit chkMine = new();

        public PostsModule()
        {
            cmbType.Properties.Items.Add("Tüm Türler");
            cmbType.Properties.Items.AddRange(PostTypes.Names);
            cmbType.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            cmbType.SelectedIndex = 0;
            cmbType.Width = 170;
            cmbType.Margin = new Padding(4, 8, 4, 4);
            cmbType.SelectedIndexChanged += (_, _) => RefreshData();

            chkMine.Properties.Caption = "Sadece benimkiler";
            chkMine.Width = 150;
            chkMine.Margin = new Padding(8, 8, 4, 4);
            chkMine.CheckedChanged += (_, _) => RefreshData();

            var toolbar = Ui.Toolbar(
                Ui.Button("+ Yeni Paylaşım", (_, _) => NewPost()),
                Ui.Button("Oku / Değerlendir", (_, _) => OpenPost()),
                Ui.Button("Düzenle", (_, _) => EditPost(), 100),
                Ui.Button("Sil", (_, _) => DeletePost(), 80),
                cmbType,
                chkMine);

            grid = Ui.Grid(out view, showFindPanel: true);
            view.DoubleClick += (_, _) => OpenPost();

            Controls.Add(grid);
            Controls.Add(toolbar);
            Controls.Add(Ui.Text(
                "Kendi blog yazılarınızı, teoremlerinizi (ifade + kanıt), hipotezlerinizi ve çalışmalarınızı paylaşın. " +
                "Diğer kullanıcılar paylaşımları doğruluk, özgünlük ve açıklık ölçütlerine göre 1–5 arası puanlayıp yorum yazabilir."));
            Controls.Add(Ui.Title("Akademik Paylaşımlar"));
        }

        /// <summary>Post varlığını grid satırına dönüştürür (Ana sayfa da kullanır).</summary>
        public static PostRow ToRow(Post p) => new()
        {
            Id = p.Id,
            AuthorId = p.AuthorId,
            Title = p.Title,
            TypeText = PostTypes.ToText(p.Type),
            Author = p.Author?.FullName,
            Topic = p.Topic?.Name ?? "—",
            ReviewCount = p.Reviews.Count,
            AverageScore = p.Reviews.Count == 0 ? 0 : Math.Round(p.Reviews.Average(r => r.Average), 2),
            CreatedAt = p.CreatedAt
        };

        public void RefreshData()
        {
            using var db = new AppDbContext();
            var query = db.Posts.Include(p => p.Author).Include(p => p.Topic).Include(p => p.Reviews).AsQueryable();

            if (cmbType.SelectedIndex > 0)
            {
                var type = (PostType)(cmbType.SelectedIndex - 1);
                query = query.Where(p => p.Type == type);
            }
            if (chkMine.Checked)
            {
                int me = Session.UserId;
                query = query.Where(p => p.AuthorId == me);
            }

            var rows = query.OrderByDescending(p => p.CreatedAt).AsEnumerable().Select(ToRow).ToList();
            Ui.Bind(grid, view, rows);
        }

        private PostRow Selected(bool mustBeMine)
        {
            var row = Ui.FocusedRow<PostRow>(view);
            if (row == null)
            {
                Ui.Warn("Lütfen listeden bir paylaşım seçin.");
                return null;
            }
            if (mustBeMine && row.AuthorId != Session.UserId)
            {
                Ui.Warn("Yalnızca kendi paylaşımlarınızı düzenleyebilir veya silebilirsiniz.");
                return null;
            }
            return row;
        }

        private void NewPost()
        {
            using var f = new PostEditForm(null);
            if (f.ShowDialog(FindForm()) == DialogResult.OK) RefreshData();
        }

        private void OpenPost()
        {
            var row = Selected(false);
            if (row == null) return;
            using var f = new PostDetailForm(row.Id);
            f.ShowDialog(FindForm());
            RefreshData();
        }

        private void EditPost()
        {
            var row = Selected(true);
            if (row == null) return;
            using var f = new PostEditForm(row.Id);
            if (f.ShowDialog(FindForm()) == DialogResult.OK) RefreshData();
        }

        private void DeletePost()
        {
            var row = Selected(true);
            if (row == null) return;
            if (!Ui.Confirm($"\"{row.Title}\" paylaşımı ve tüm değerlendirmeleri silinecek. Emin misiniz?")) return;

            using var db = new AppDbContext();
            var post = db.Posts.Find(row.Id);
            if (post != null)
            {
                db.Posts.Remove(post);
                db.SaveChanges();
            }
            RefreshData();
        }
    }
}
