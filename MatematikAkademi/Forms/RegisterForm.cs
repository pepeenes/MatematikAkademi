using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout;
using MatematikAkademi.Helpers;
using MatematikAkademi.Services;
using InsertType = DevExpress.XtraLayout.Utils.InsertType;

namespace MatematikAkademi.Forms
{
    public class RegisterForm : XtraForm
    {
        private readonly TextEdit txtUserName = new();
        private readonly TextEdit txtFullName = new();
        private readonly TextEdit txtEmail = new();
        private readonly ComboBoxEdit cmbTitle = new();
        private readonly MemoEdit memoBio = new();
        private readonly TextEdit txtPassword = new();
        private readonly TextEdit txtPassword2 = new();

        public string RegisteredUserName { get; private set; }

        public RegisterForm()
        {
            Text = "Yeni Hesap Oluştur";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(520, 560);

            cmbTitle.Properties.Items.AddRange(new object[]
            {
                "Öğrenci", "Öğretmen", "Araştırmacı", "Akademisyen", "Mühendis", "Matematik Meraklısı"
            });
            cmbTitle.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            cmbTitle.SelectedIndex = 0;

            txtPassword.Properties.UseSystemPasswordChar = true;
            txtPassword2.Properties.UseSystemPasswordChar = true;
            txtPassword.Properties.NullValuePrompt = "En az 6 karakter, harf ve rakam";
            memoBio.Properties.NullValuePrompt = "İlgi alanlarınızdan kısaca bahsedin (isteğe bağlı)";

            var layout = new LayoutControl { Dock = DockStyle.Fill };
            Controls.Add(layout);

            layout.Root.AddItem("Kullanıcı Adı *", txtUserName);
            layout.Root.AddItem("Ad Soyad *", txtFullName);
            layout.Root.AddItem("E-posta", txtEmail);
            layout.Root.AddItem("Unvan", cmbTitle);
            var bioItem = layout.Root.AddItem("Hakkımda", memoBio);
            bioItem.SizeConstraintsType = SizeConstraintsType.Custom;
            bioItem.MinSize = new Size(100, 90);
            bioItem.MaxSize = new Size(0, 90);
            layout.Root.AddItem("Şifre *", txtPassword);
            layout.Root.AddItem("Şifre (Tekrar) *", txtPassword2);

            var btnSave = new SimpleButton { Text = "Kayıt Ol", Height = 34 };
            var btnCancel = new SimpleButton { Text = "Vazgeç", Height = 34 };
            btnSave.Click += (_, _) => Save();
            btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

            var saveItem = layout.Root.AddItem(string.Empty, btnSave);
            saveItem.TextVisible = false;
            var cancelItem = layout.Root.AddItem(string.Empty, btnCancel, saveItem, InsertType.Right);
            cancelItem.TextVisible = false;

            AcceptButton = btnSave;
            CancelButton = btnCancel;
        }

        private void Save()
        {
            string error = AuthService.Register(
                txtUserName.Text, txtFullName.Text, txtEmail.Text, cmbTitle.Text, memoBio.Text,
                txtPassword.Text, txtPassword2.Text);

            if (error != null)
            {
                Ui.Warn(error);
                return;
            }

            RegisteredUserName = txtUserName.Text.Trim();
            Ui.Info("Kaydınız oluşturuldu. Şimdi giriş yapabilirsiniz.");
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
