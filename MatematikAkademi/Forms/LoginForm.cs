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
            ClientSize = new Size(440, 400);

            var layout = new LayoutControl { Dock = DockStyle.Fill };
            Controls.Add(layout);

            var lblLogo = new LabelControl { Text = "∑  Matematik Akademi", AutoSizeMode = LabelAutoSizeMode.None, Height = 50 };
            lblLogo.Appearance.Font = new Font("Segoe UI Semibold", 20f);
            lblLogo.Appearance.TextOptions.HAlignment = HorzAlignment.Center;

            var lblSub = new LabelControl { Text = "Matematiği öğren, paylaş, tartış.", AutoSizeMode = LabelAutoSizeMode.None, Height = 26 };
            lblSub.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
            lblSub.Appearance.ForeColor = Color.Gray;

            txtUserName.Properties.NullValuePrompt = "Kullanıcı adı";
            txtPassword.Properties.NullValuePrompt = "Şifre";
            txtPassword.Properties.UseSystemPasswordChar = true;

            var btnLogin = new SimpleButton { Text = "Giriş Yap", Height = 36 };
            btnLogin.Appearance.Font = new Font("Segoe UI Semibold", 11f);
            btnLogin.Click += (_, _) => DoLogin();

            var btnRegister = new SimpleButton { Text = "Hesabın yok mu? Kayıt Ol", Height = 32 };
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
                Text = "Deneme hesabı →  kullanıcı: demo   şifre: Demo123!",
                AutoSizeMode = LabelAutoSizeMode.None, Height = 24
            };
            lblDemo.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
            lblDemo.Appearance.ForeColor = Color.Gray;

            AddNoText(layout, lblLogo);
            AddNoText(layout, lblSub);
            layout.Root.AddItem("Kullanıcı Adı", txtUserName).TextLocation = Locations.Top;
            layout.Root.AddItem("Şifre", txtPassword).TextLocation = Locations.Top;
            AddNoText(layout, btnLogin);
            AddNoText(layout, btnRegister);
            AddNoText(layout, lblDemo);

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
