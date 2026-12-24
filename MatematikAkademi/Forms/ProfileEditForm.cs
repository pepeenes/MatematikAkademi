using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout;
using MatematikAkademi.Data;
using MatematikAkademi.Helpers;
using MatematikAkademi.Services;
using InsertType = DevExpress.XtraLayout.Utils.InsertType;

namespace MatematikAkademi.Forms
{
    /// <summary>Profil bilgilerini ve (isteğe bağlı) şifreyi güncelleme formu.</summary>
    public class ProfileEditForm : XtraForm
    {
        private readonly TextEdit txtFullName = new();
        private readonly TextEdit txtEmail = new();
        private readonly ComboBoxEdit cmbTitle = new();
        private readonly MemoEdit memoBio = new();
        private readonly TextEdit txtOldPassword = new();
        private readonly TextEdit txtNewPassword = new();
        private readonly TextEdit txtNewPassword2 = new();

        public ProfileEditForm()
        {
            Text = "Profili Düzenle";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            ClientSize = new Size(520, 560);

            cmbTitle.Properties.Items.AddRange(new object[]
                { "Öğrenci", "Öğretmen", "Araştırmacı", "Akademisyen", "Mühendis", "Matematik Meraklısı" });
            cmbTitle.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;

            foreach (var t in new[] { txtOldPassword, txtNewPassword, txtNewPassword2 })
                t.Properties.UseSystemPasswordChar = true;
            txtNewPassword.Properties.NullValuePrompt = "Değiştirmeyecekseniz boş bırakın";

            var u = Session.CurrentUser;
            txtFullName.Text = u.FullName;
            txtEmail.Text = u.Email;
            cmbTitle.Text = u.Title;
            memoBio.Text = u.Bio;

            var layout = new LayoutControl { Dock = DockStyle.Fill };
            Controls.Add(layout);

            layout.Root.AddItem("Ad Soyad *", txtFullName);
            layout.Root.AddItem("E-posta", txtEmail);
            layout.Root.AddItem("Unvan", cmbTitle);
            layout.Root.AddItem("Hakkımda", memoBio);
            layout.Root.AddItem("Mevcut Şifre", txtOldPassword);
            layout.Root.AddItem("Yeni Şifre", txtNewPassword);
            layout.Root.AddItem("Yeni Şifre (Tekrar)", txtNewPassword2);

            var btnSave = new SimpleButton { Text = "Kaydet", Height = 34 };
            var btnCancel = new SimpleButton { Text = "İptal", Height = 34 };
            btnSave.Click += (_, _) => Save();
            btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
            var saveItem = layout.Root.AddItem(string.Empty, btnSave);
            saveItem.TextVisible = false;
            layout.Root.AddItem(string.Empty, btnCancel, saveItem, InsertType.Right).TextVisible = false;
            CancelButton = btnCancel;
        }

        private void Save()
        {
            if (txtFullName.Text.Trim().Length < 3) { Ui.Warn("Lütfen adınızı ve soyadınızı girin."); return; }

            using var db = new AppDbContext();
            var u = db.Users.Find(Session.UserId);

            bool changePassword = !string.IsNullOrEmpty(txtNewPassword.Text);
            if (changePassword)
            {
                if (!PasswordHasher.Verify(txtOldPassword.Text, u.PasswordHash, u.PasswordSalt))
                { Ui.Warn("Mevcut şifreniz hatalı."); return; }
                if (txtNewPassword.Text.Length < 6 || !txtNewPassword.Text.Any(char.IsDigit) || !txtNewPassword.Text.Any(char.IsLetter))
                { Ui.Warn("Yeni şifre en az 6 karakter olmalı, harf ve rakam içermelidir."); return; }
                if (txtNewPassword.Text != txtNewPassword2.Text)
                { Ui.Warn("Yeni şifreler eşleşmiyor."); return; }

                var (hash, salt) = PasswordHasher.Hash(txtNewPassword.Text);
                u.PasswordHash = hash;
                u.PasswordSalt = salt;
            }

            u.FullName = txtFullName.Text.Trim();
            u.Email = txtEmail.Text.Trim();
            u.Title = cmbTitle.Text;
            u.Bio = memoBio.Text.Trim();
            db.SaveChanges();

            Session.CurrentUser = u;
            Ui.Info(changePassword ? "Profiliniz ve şifreniz güncellendi." : "Profiliniz güncellendi.");
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
