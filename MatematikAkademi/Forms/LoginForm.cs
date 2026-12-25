using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using MatematikAkademi.Helpers;
using MatematikAkademi.Services;

namespace MatematikAkademi.Forms
{
    public class LoginForm : XtraForm
    {
        private readonly TextEdit txtUserName = new();
        private readonly TextEdit txtPassword = new();

        public LoginForm()
        {
            Text = "Matematik Akademi — Giriş";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(Theme.Px(460), Theme.Px(470));

            // ---- Üst kurum bandı ----
            var band = new Panel
            {
                Dock = DockStyle.Top,
                Height = Theme.Px(118),
                BackColor = Theme.Navy,
                Padding = new Padding(Theme.Px(26), Theme.Px(18), Theme.Px(26), Theme.Px(14))
            };
            band.Controls.Add(Theme.BandLabel("Matematik Eğitim ve Araştırma Platformu", 9.5f, Theme.OnDark));
            band.Controls.Add(Theme.BandLabel("∑  Matematik Akademi", 20f, Color.White, bold: true));
            band.Controls.Add(Theme.BandLabel("HOŞ GELDİNİZ", 8.5f, Theme.Gold, bold: true));

            // ---- Giriş alanları ----
            var layout = new LayoutControl { Dock = DockStyle.Fill };
            layout.Root.Padding = new DevExpress.XtraLayout.Utils.Padding(Theme.Px(18));

            txtUserName.Properties.NullValuePrompt = "Kullanıcı adınız";
            txtPassword.Properties.NullValuePrompt = "Şifreniz";
            txtPassword.Properties.UseSystemPasswordChar = true;

            var btnLogin = Theme.PrimaryButton("Giriş Yap", (_, _) => DoLogin());
            btnLogin.Height = Theme.Px(38);

            var btnRegister = new SimpleButton { Text = "Hesabınız yok mu? Kayıt olun", Height = Theme.Px(32) };
            btnRegister.Click += (_, _) =>
            {
                using var f = new RegisterForm();
                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    txtUserName.Text = f.RegisteredUserName;
                    txtPassword.Focus();
                }
            };

            var lblDemo = new LabelControl
            {
                Text = "Deneme hesabı  →  kullanıcı: demo   şifre: Demo123!",
                AutoSizeMode = LabelAutoSizeMode.None, Height = Theme.Px(24)
            };
            lblDemo.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
            lblDemo.Appearance.ForeColor = Theme.Muted;

            layout.Root.AddItem("Kullanıcı Adı", txtUserName).TextLocation = Locations.Top;
            layout.Root.AddItem("Şifre", txtPassword).TextLocation = Locations.Top;
            AddNoText(layout, btnLogin);
            AddNoText(layout, btnRegister);
            AddNoText(layout, lblDemo);

            Controls.Add(layout);
            Controls.Add(new Panel { Dock = DockStyle.Top, Height = Theme.Px(3), BackColor = Theme.Gold });
            Controls.Add(band);

            AcceptButton = btnLogin;
        }

        private static void AddNoText(LayoutControl layout, Control control)
        {
            var item = layout.Root.AddItem(string.Empty, control);
            item.TextVisible = false;
        }

        private void DoLogin()
        {
            var user = AuthService.Login(txtUserName.Text, txtPassword.Text);
            if (user == null)
            {
                Ui.Warn("Kullanıcı adı veya şifre hatalı.");
                txtPassword.Text = "";
                txtPassword.Focus();
                return;
            }

            Session.CurrentUser = user;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
