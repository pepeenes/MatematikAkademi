using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout;
using MatematikAkademi.Data;
using MatematikAkademi.Helpers;
using MatematikAkademi.Services;
using InsertType = DevExpress.XtraLayout.Utils.InsertType;

namespace MatematikAkademi.Forms
{
    /// <summary>Yeni paylaşım ekleme veya mevcut paylaşımı düzenleme formu.</summary>
    public class PostEditForm : XtraForm
    {
        private readonly int? postId;

        private readonly TextEdit txtTitle = new();
        private readonly ComboBoxEdit cmbType = new();
        private readonly LookUpEdit lookTopic;
        private readonly LabelControl lblHint = new();
        private readonly MemoEdit memoAbstract = new();
        private readonly MemoEdit memoContent = new();
        private readonly TextEdit txtKeywords = new();

        private static readonly string[] Hints =
        {
            "Blog yazısı: Matematikle ilgili düşüncelerinizi, deneyimlerinizi veya bir konuyu serbest biçimde anlatın.",
            "Teorem: Önce teoremin ifadesini, ardından kanıtını adım adım yazın. Kullandığınız tanım ve önceki sonuçları belirtin.",
            "Hipotez: Önermenizi açıkça yazın, sizi bu hipoteze götüren gözlemleri/örnekleri ve neden doğru olabileceğini düşündüğünüzü açıklayın.",
            "Çalışma / Makale: Amaç, yöntem, bulgular ve sonuç bölümlerini içerecek şekilde yazın; varsa kaynakları ekleyin."
        };

        public PostEditForm(int? postId)
        {
            this.postId = postId;

            Text = postId == null ? "Yeni Paylaşım" : "Paylaşımı Düzenle";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(860, 760);
            MinimumSize = new Size(700, 600);

            cmbType.Properties.Items.AddRange(PostTypes.Names);
            cmbType.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            cmbType.SelectedIndexChanged += (_, _) =>
                lblHint.Text = cmbType.SelectedIndex >= 0 ? Hints[cmbType.SelectedIndex] : "";
            cmbType.SelectedIndex = 0;

            lookTopic = Ui.TopicLookUp();

            lblHint.AutoSizeMode = LabelAutoSizeMode.Vertical;
            lblHint.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
            lblHint.Appearance.ForeColor = Color.SteelBlue;

            memoAbstract.Properties.NullValuePrompt = "2-3 cümlelik kısa özet";
            memoContent.Properties.NullValuePrompt = "Paylaşımınızın tam metni";
            memoContent.Properties.Appearance.Font = Ui.ContentFont;
            txtKeywords.Properties.NullValuePrompt = "Virgülle ayırın: ör. asal sayılar, Öklid";

            var layout = new LayoutControl { Dock = DockStyle.Fill };
            Controls.Add(layout);

            layout.Root.AddItem("Başlık *", txtTitle);
            var typeItem = layout.Root.AddItem("Tür *", cmbType);
            layout.Root.AddItem("Konu", lookTopic, typeItem, InsertType.Right);
            var hintItem = layout.Root.AddItem(string.Empty, lblHint);
            hintItem.TextVisible = false;

            var absItem = layout.Root.AddItem("Özet", memoAbstract);
            absItem.SizeConstraintsType = SizeConstraintsType.Custom;
            absItem.MinSize = new Size(100, 70);
            absItem.MaxSize = new Size(0, 70);

            layout.Root.AddItem("İçerik *", memoContent);
            layout.Root.AddItem("Anahtar Kelimeler", txtKeywords);

            var btnSave = new SimpleButton { Text = "Kaydet", Height = 34 };
            var btnCancel = new SimpleButton { Text = "İptal", Height = 34 };
            btnSave.Click += (_, _) => Save();
            btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
            var saveItem = layout.Root.AddItem(string.Empty, btnSave);
            saveItem.TextVisible = false;
            layout.Root.AddItem(string.Empty, btnCancel, saveItem, InsertType.Right).TextVisible = false;

            CancelButton = btnCancel;

            if (postId != null) LoadPost();
        }

        private void LoadPost()
        {
            using var db = new AppDbContext();
            var p = db.Posts.Find(postId.Value);
            if (p == null) return;

            txtTitle.Text = p.Title;
            cmbType.SelectedIndex = (int)p.Type;
            lookTopic.EditValue = p.TopicId;
            memoAbstract.Text = p.Abstract;
            memoContent.Text = p.Content;
            txtKeywords.Text = p.Keywords;
        }

        private void Save()
        {
            string title = txtTitle.Text.Trim();
            string content = memoContent.Text.Trim();

            if (title.Length < 5)
            {
                Ui.Warn("Başlık en az 5 karakter olmalıdır.");
                txtTitle.Focus();
                return;
            }
            if (content.Length < 30)
            {
                Ui.Warn("İçerik en az 30 karakter olmalıdır.");
                memoContent.Focus();
                return;
            }

            using var db = new AppDbContext();
            Post p;
            if (postId == null)
            {
                p = new Post { AuthorId = Session.UserId, CreatedAt = DateTime.Now };
                db.Posts.Add(p);
            }
            else
            {
                p = db.Posts.Find(postId.Value);
                if (p == null || p.AuthorId != Session.UserId)
                {
                    Ui.Error("Bu paylaşımı düzenleme yetkiniz yok.");
                    return;
                }
                p.UpdatedAt = DateTime.Now;
            }

            p.Title = title;
            p.Type = (PostType)cmbType.SelectedIndex;
            p.TopicId = lookTopic.EditValue is int id ? id : null;
            p.Abstract = memoAbstract.Text.Trim();
            p.Content = content;
            p.Keywords = txtKeywords.Text.Trim();
            db.SaveChanges();

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
