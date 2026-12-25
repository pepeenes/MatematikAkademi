using System.Drawing.Text;
using DevExpress.Utils;
using DevExpress.XtraEditors;

namespace MatematikAkademi.Helpers
{
    /// <summary>
    /// Uygulamanın resmî görünümü: kurum renkleri (lacivert + altın), simgeler ve ortak başlık bileşenleri.
    /// </summary>
    public static class Theme
    {
        // ---------------- Kurum renkleri ----------------
        public static readonly Color Navy = ColorTranslator.FromHtml("#1B365D");
        public static readonly Color NavyDark = ColorTranslator.FromHtml("#132845");
        public static readonly Color Gold = ColorTranslator.FromHtml("#C8A24A");
        public static readonly Color Teal = ColorTranslator.FromHtml("#2A6F97");
        public static readonly Color TextDark = ColorTranslator.FromHtml("#1F2937");
        public static readonly Color Muted = ColorTranslator.FromHtml("#6B7280");
        public static readonly Color OnDark = ColorTranslator.FromHtml("#D6DEE8");
        public static readonly Color Success = ColorTranslator.FromHtml("#2E7D32");
        public static readonly Color Warning = ColorTranslator.FromHtml("#B26A00");
        public static readonly Color Danger = ColorTranslator.FromHtml("#B3261E");

        /// <summary>Kutucuklar için ağırbaşlı renk paleti.</summary>
        private static readonly Color[] Palette =
        {
            ColorTranslator.FromHtml("#1B365D"), ColorTranslator.FromHtml("#2A6F97"), ColorTranslator.FromHtml("#3D5A80"),
            ColorTranslator.FromHtml("#2F5D50"), ColorTranslator.FromHtml("#7A3E48"), ColorTranslator.FromHtml("#5B4B8A"),
            ColorTranslator.FromHtml("#8A6D3B"), ColorTranslator.FromHtml("#46637F"), ColorTranslator.FromHtml("#4E5D6C")
        };

        public static Color PaletteAt(int i) => Palette[((i % Palette.Length) + Palette.Length) % Palette.Length];

        // ---------------- Ekran ölçeği (yüksek DPI ekranlar için) ----------------
        private static float? scale;

        public static int Px(int value)
        {
            if (scale == null)
            {
                using var g = Graphics.FromHwnd(IntPtr.Zero);
                scale = g.DpiX / 96f;
            }
            return (int)Math.Round(value * scale.Value);
        }

        // ---------------- Simgeler (Windows'taki Segoe MDL2 Assets yazı tipinden) ----------------
        public const char IconHome = '\uE80F';
        public const char IconHistory = '\uE81C';
        public const char IconGlobe = '\uE774';
        public const char IconPeople = '\uE716';
        public const char IconVideo = '\uE714';
        public const char IconLibrary = '\uE8F1';
        public const char IconTest = '\uE73A';
        public const char IconStar = '\uE734';
        public const char IconChat = '\uE8F2';
        public const char IconEducation = '\uE7BE';
        public const char IconContact = '\uE77B';
        public const char IconPower = '\uE7E8';

        public static Image Icon(char glyph, Color color, int size = 24)
        {
            var bmp = new Bitmap(size, size);
            using (var g = Graphics.FromImage(bmp))
            using (var font = new Font("Segoe MDL2 Assets", size * 0.72f, FontStyle.Regular, GraphicsUnit.Pixel))
            using (var brush = new SolidBrush(color))
            using (var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.TextRenderingHint = TextRenderingHint.AntiAlias;
                g.DrawString(glyph.ToString(), font, brush, new RectangleF(0, 0, size, size), format);
            }
            return bmp;
        }

        // ---------------- Koyu bant üzerinde kullanılan etiket ----------------
        public static LabelControl BandLabel(string text, float size, Color color, bool bold = false, DockStyle dock = DockStyle.Top)
        {
            var lbl = new LabelControl
            {
                Text = text,
                Dock = dock,
                AutoSizeMode = LabelAutoSizeMode.Vertical,
                Padding = new Padding(0, 1, 0, 3)
            };
            lbl.Appearance.BackColor = Color.Transparent;
            lbl.Appearance.Font = new Font(bold ? "Segoe UI Semibold" : "Segoe UI", size);
            lbl.Appearance.ForeColor = color;
            lbl.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
            return lbl;
        }

        /// <summary>Her sayfanın üstündeki resmî başlık: büyük başlık, altın çizgi ve açıklama.</summary>
        public static Control PageHeader(string title, string subtitle)
        {
            var host = new Panel { Dock = DockStyle.Top, Height = Px(108), Padding = new Padding(Px(2), 0, Px(2), Px(10)) };

            var lblTitle = new LabelControl { Text = title, Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.Vertical };
            lblTitle.Appearance.Font = new Font("Segoe UI Semibold", 19f);
            lblTitle.Appearance.ForeColor = Navy;

            var lineHost = new Panel { Dock = DockStyle.Top, Height = Px(12) };
            lineHost.Controls.Add(new Panel { BackColor = Gold, Location = new Point(Px(2), Px(4)), Size = new Size(Px(72), Px(3)) });

            var lblSub = new LabelControl { Text = subtitle, Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.Vertical };
            lblSub.Appearance.Font = new Font("Segoe UI", 10f);
            lblSub.Appearance.ForeColor = Muted;
            lblSub.Appearance.TextOptions.WordWrap = WordWrap.Wrap;

            // Dock sırası: en son eklenen en üste yerleşir
            host.Controls.Add(lblSub);
            host.Controls.Add(lineHost);
            host.Controls.Add(lblTitle);
            return host;
        }

        /// <summary>Sayfa içindeki bölüm başlığı (ör. "Hızlı Erişim").</summary>
        public static LabelControl SectionTitle(string text)
        {
            var lbl = new LabelControl
            {
                Text = text,
                Dock = DockStyle.Top,
                AutoSizeMode = LabelAutoSizeMode.Vertical,
                Padding = new Padding(Px(2), Px(14), 0, Px(6))
            };
            lbl.Appearance.Font = new Font("Segoe UI Semibold", 12.5f);
            lbl.Appearance.ForeColor = Navy;
            return lbl;
        }

        /// <summary>Önemli işlemler için lacivert dolgulu buton.</summary>
        public static SimpleButton PrimaryButton(string text, EventHandler onClick, int width = 170)
        {
            var btn = new SimpleButton { Text = text, Width = Px(width), Height = Px(34), Margin = new Padding(Px(4)) };
            btn.Appearance.BackColor = Navy;
            btn.Appearance.ForeColor = Color.White;
            btn.Appearance.Font = new Font("Segoe UI Semibold", 10f);
            btn.Appearance.Options.UseBackColor = true;
            btn.Appearance.Options.UseForeColor = true;
            if (onClick != null) btn.Click += onClick;
            return btn;
        }
    }

    /// <summary>Matematikçi profilindeki baş harfli yuvarlak avatar.</summary>
    public class AvatarCircle : Control
    {
        private string initials = "";

        public AvatarCircle()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public string Initials
        {
            get => initials;
            set { initials = value ?? ""; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            int d = Math.Min(Width, Height) - 2;
            var rect = new Rectangle((Width - d) / 2, (Height - d) / 2, d, d);
            using (var fill = new SolidBrush(Theme.Gold)) e.Graphics.FillEllipse(fill, rect);
            using var font = new Font("Segoe UI Semibold", d * 0.32f, FontStyle.Regular, GraphicsUnit.Pixel);
            TextRenderer.DrawText(e.Graphics, initials, font, rect, Theme.NavyDark,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}
