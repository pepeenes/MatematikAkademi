using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Localization;
using MatematikAkademi.Data;
using MatematikAkademi.Forms;
using MatematikAkademi.Helpers;

namespace MatematikAkademi
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // DevExpress görünüm ayarları (WXI = Windows 11 tarzı tema)
            WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 10f);
            UserLookAndFeel.Default.SkinName = "WXI";

            // DevExpress'in kendi yazılarını (Evet/Hayır, Ara...) Türkçeleştir
            DevExpress.XtraEditors.Controls.Localizer.Active = new TurkishEditorsLocalizer();
            GridLocalizer.Active = new TurkishGridLocalizer();

            // Veritabanı yoksa oluştur ve örnek verilerle doldur
            try
            {
                AppDbContext.EnsureDatabase();
                using var db = new AppDbContext();
                SeedData.Initialize(db);
                SeedContent.Initialize(db);
            }
            catch (Exception ex)
            {
                Ui.Error("Veritabanı oluşturulamadı:\n" + ex.Message);
                return;
            }

            // Giriş → Ana form → (Çıkış yapılırsa tekrar giriş)
            while (true)
            {
                using (var login = new LoginForm())
                {
                    if (login.ShowDialog() != DialogResult.OK) break;
                }

                var main = new MainForm();
                Application.Run(main);
                if (!main.LogoutRequested) break;
            }
        }
    }
}
