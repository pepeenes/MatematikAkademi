using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout;
using DevExpress.XtraTab;
using MatematikAkademi.Data;
using MatematikAkademi.Helpers;
using MatematikAkademi.Models;
using MatematikAkademi.Services;
using Microsoft.EntityFrameworkCore;

namespace MatematikAkademi.Forms
{
    /// <summary>
    /// Paylaşımın okunması ve hakem usulü değerlendirilmesi.
    /// Değerlendirme ölçütleri: Doğruluk, Özgünlük, Açıklık (her biri 1-5 yıldız) + yorum.
    /// </summary>
    public class PostDetailForm : XtraForm
    {
        private readonly int postId;
        private int authorId;

        private readonly LabelControl lblTitle;
        private readonly LabelControl lblMeta;
        private readonly LabelControl lblScore;
        private readonly MemoEdit memoContent;
        private readonly GridControl gridReviews;
        private readonly GridView viewReviews;

        private readonly RatingControl rateAccuracy = new();
        private readonly RatingControl rateOriginality = new();
        private readonly RatingControl rateClarity = new();
        private readonly MemoEdit memoComment = new();
        private readonly SimpleButton btnSaveReview = new();
        private readonly LabelControl lblReviewInfo = new();

        public PostDetailForm(int postId)
        {
            this.postId = postId;

            Text = "Paylaşım";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(940, 780);
            MinimumSize = new Size(720, 560);

            lblTitle = Ui.Title("");
            lblMeta = Ui.Text("");
            lblMeta.Appearance.ForeColor = Color.DimGray;
            lblScore = Ui.Text("", font: Ui.SubTitleFont);

            var tabs = new XtraTabControl { Dock = DockStyle.Fill };

            // ---- 1) İçerik ----
            var tabContent = new XtraTabPage { Text = "İçerik", Padding = new Padding(6) };
            memoContent = Ui.ReadOnlyMemo();
            tabContent.Controls.Add(memoContent);

            // ---- 2) Değerlendirmeler ----
            var tabReviews = new XtraTabPage { Text = "Değerlendirmeler", Padding = new Padding(6) };
            gridReviews = Ui.Grid(out viewReviews);
            viewReviews.OptionsView.RowAutoHeight = true;
            tabReviews.Controls.Add(gridReviews);

            // ---- 3) Değerlendir ----
            var tabRate = new XtraTabPage { Text = "Değerlendir", Padding = new Padding(6) };
            tabRate.Controls.Add(BuildReviewLayout());

            tabs.TabPages.AddRange(new[] { tabContent, tabReviews, tabRate });

            Controls.Add(tabs);
            Controls.Add(lblScore);
            Controls.Add(lblMeta);
            Controls.Add(lblTitle);

            LoadPost();
        }

        private Control BuildReviewLayout()
        {
            var layout = new LayoutControl { Dock = DockStyle.Fill };

            lblReviewInfo.AutoSizeMode = LabelAutoSizeMode.Vertical;
            lblReviewInfo.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
            lblReviewInfo.Appearance.ForeColor = Color.SteelBlue;
            lblReviewInfo.Text =
                "Bu paylaşımı bir hakem gibi değerlendirin. Her ölçüt için 1-5 yıldız verin:\r\n" +
                "• Doğruluk: İddialar ve kanıt/akıl yürütme matematiksel olarak doğru mu?\r\n" +
                "• Özgünlük: Yeni bir fikir, yaklaşım veya bakış açısı sunuyor mu?\r\n" +
                "• Açıklık: Açık, düzenli ve anlaşılır yazılmış mı?";

            foreach (var r in new[] { rateAccuracy, rateOriginality, rateClarity })
                r.EditValue = 0m;

            memoComment.Properties.NullValuePrompt = "Yorumunuz, önerileriniz veya bulduğunuz hatalar...";

            btnSaveReview.Text = "Değerlendirmeyi Kaydet";
            btnSaveReview.Height = 34;
            btnSaveReview.Click += (_, _) => SaveReview();

            layout.Root.AddItem(string.Empty, lblReviewInfo).TextVisible = false;
            layout.Root.AddItem("Doğruluk", rateAccuracy);
            layout.Root.AddItem("Özgünlük", rateOriginality);
            layout.Root.AddItem("Açıklık", rateClarity);
            layout.Root.AddItem("Yorum", memoComment);
            layout.Root.AddItem(string.Empty, btnSaveReview).TextVisible = false;
            return layout;
        }

        private void LoadPost()
        {
            using var db = new AppDbContext();
            var p = db.Posts
                .Include(x => x.Author).Include(x => x.Topic)
                .Include(x => x.Reviews).ThenInclude(r => r.Reviewer)
                .FirstOrDefault(x => x.Id == postId);

            if (p == null)
            {
                lblTitle.Text = "Paylaşım bulunamadı.";
                return;
            }

            authorId = p.AuthorId;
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

            // Puan özeti
            if (p.Reviews.Count == 0)
            {
                lblScore.Text = "Henüz değerlendirilmedi.";
            }
            else
            {
                double avg(Func<Review, int> f) => Math.Round(p.Reviews.Average(f), 1);
                lblScore.Text =
                    $"★ {Math.Round(p.Reviews.Average(r => r.Average), 2)} / 5   ({p.Reviews.Count} değerlendirme)     " +
                    $"Doğruluk {avg(r => r.Accuracy)}  •  Özgünlük {avg(r => r.Originality)}  •  Açıklık {avg(r => r.Clarity)}";
            }

            var rows = p.Reviews.OrderByDescending(r => r.CreatedAt).Select(r => new ReviewRow
            {
                Reviewer = r.Reviewer.FullName,
                Accuracy = r.Accuracy,
                Originality = r.Originality,
                Clarity = r.Clarity,
                Average = r.Average,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt
            }).ToList();
            Ui.Bind(gridReviews, viewReviews, rows);

            // Uzun yorumlar birden çok satırda görünsün
            var colComment = viewReviews.Columns.ColumnByFieldName(nameof(ReviewRow.Comment));
            if (colComment != null && colComment.ColumnEdit == null)
            {
                var memo = new RepositoryItemMemoEdit();
                gridReviews.RepositoryItems.Add(memo);
                colComment.ColumnEdit = memo;
                colComment.MinWidth = 300;
            }

            // Değerlendirme sekmesi: kendi paylaşımını değerlendiremez
            bool isAuthor = p.AuthorId == Session.UserId;
            var mine = p.Reviews.FirstOrDefault(r => r.ReviewerId == Session.UserId);

            if (isAuthor)
            {
                lblReviewInfo.Text = "Bu sizin paylaşımınız. Kendi paylaşımınızı değerlendiremezsiniz; diğer kullanıcıların değerlendirmelerini 'Değerlendirmeler' sekmesinde görebilirsiniz.";
                foreach (Control c in new Control[] { rateAccuracy, rateOriginality, rateClarity, memoComment, btnSaveReview })
                    c.Enabled = false;
            }
            else if (mine != null)
            {
                rateAccuracy.EditValue = (decimal)mine.Accuracy;
                rateOriginality.EditValue = (decimal)mine.Originality;
                rateClarity.EditValue = (decimal)mine.Clarity;
                memoComment.Text = mine.Comment;
                btnSaveReview.Text = "Değerlendirmemi Güncelle";
            }
        }

        private static int Stars(RatingControl r) =>
            (int)Math.Round(Convert.ToDecimal(r.EditValue ?? 0m));

        private void SaveReview()
        {
            if (authorId == Session.UserId) return;

            int a = Stars(rateAccuracy), o = Stars(rateOriginality), c = Stars(rateClarity);
            if (a < 1 || o < 1 || c < 1)
            {
                Ui.Warn("Lütfen üç ölçütün hepsi için en az 1 yıldız verin.");
                return;
            }

            using var db = new AppDbContext();
            var review = db.Reviews.FirstOrDefault(r => r.PostId == postId && r.ReviewerId == Session.UserId);
            if (review == null)
            {
                review = new Review { PostId = postId, ReviewerId = Session.UserId };
                db.Reviews.Add(review);
            }

            review.Accuracy = a;
            review.Originality = o;
            review.Clarity = c;
            review.Comment = memoComment.Text.Trim();
            review.CreatedAt = DateTime.Now;
            db.SaveChanges();

            Ui.Info("Değerlendirmeniz kaydedildi. Teşekkürler!");
            LoadPost();
        }
    }
}
