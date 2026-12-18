using DevExpress.XtraEditors;
using MatematikAkademi.Data;
using MatematikAkademi.Helpers;
using Microsoft.EntityFrameworkCore;

namespace MatematikAkademi.Forms
{
    /// <summary>Paylaşımın okunduğu pencere: başlık, yazar/konu bilgisi, özet ve içerik.</summary>
    public class PostDetailForm : XtraForm
    {
        private readonly int postId;

        private readonly LabelControl lblTitle;
        private readonly LabelControl lblMeta;
        private readonly MemoEdit memoContent;

        public PostDetailForm(int postId)
        {
            this.postId = postId;

            Text = "Paylaşım";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(900, 720);
            MinimumSize = new Size(700, 520);

            lblTitle = Ui.Title("");
            lblMeta = Ui.Text("");
            lblMeta.Appearance.ForeColor = Color.DimGray;

            var group = new GroupControl { Text = "İçerik", Dock = DockStyle.Fill };
            memoContent = Ui.ReadOnlyMemo();
            group.Controls.Add(memoContent);

            Controls.Add(group);
            Controls.Add(lblMeta);
            Controls.Add(lblTitle);

            LoadPost();
        }

        private void LoadPost()
        {
            using var db = new AppDbContext();
            var p = db.Posts
                .Include(x => x.Author).Include(x => x.Topic)
                .FirstOrDefault(x => x.Id == postId);

            if (p == null)
            {
                lblTitle.Text = "Paylaşım bulunamadı.";
                return;
            }

            Text = $"{PostTypes.ToText(p.Type)} — {p.Title}";
            lblTitle.Text = p.Title;

            string updated = p.UpdatedAt != null ? $"  (güncellendi: {p.UpdatedAt:dd.MM.yyyy})" : "";
            lblMeta.Text =
                $"{PostTypes.ToText(p.Type)}  •  {p.Author.FullName} ({p.Author.Title})  •  Konu: {p.Topic?.Name ?? "—"}  •  " +
                $"{p.CreatedAt:dd.MM.yyyy HH:mm}{updated}" +
                (string.IsNullOrWhiteSpace(p.Keywords) ? "" : $"\r\nAnahtar kelimeler: {p.Keywords}");

            memoContent.Text = string.IsNullOrWhiteSpace(p.Abstract)
                ? p.Content
                : "ÖZET\r\n" + p.Abstract + "\r\n\r\n" + new string('─', 50) + "\r\n\r\n" + p.Content;
        }
    }
}
