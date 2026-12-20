using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace AccessMap.Arayuz
{
    // Uygulamanın renk paleti ve ortak görsel yardımcıları.
    // Renkler logodaki mor tonlardan türetildi; metin/arka plan kontrastı WCAG AA (≥ 4.5:1) sağlar.
    internal static class Tema
    {
        public static readonly Color Birincil = Color.FromArgb(90, 47, 194);         // beyaz üzerinde 8:1
        public static readonly Color BirincilHover = Color.FromArgb(75, 35, 168);
        public static readonly Color BirincilBasili = Color.FromArgb(62, 28, 140);
        public static readonly Color BirincilAcik = Color.FromArgb(239, 234, 252);
        public static readonly Color BirincilAcikHover = Color.FromArgb(228, 220, 250);

        public static readonly Color ArkaPlan = Color.FromArgb(247, 245, 252);
        public static readonly Color Kart = Color.White;
        public static readonly Color Kenarlik = Color.FromArgb(227, 221, 242);
        public static readonly Color KenarlikKoyu = Color.FromArgb(200, 191, 228);
        public static readonly Color OdakArkaPlan = Color.FromArgb(250, 248, 255);

        public static readonly Color Metin = Color.FromArgb(30, 26, 46);
        public static readonly Color IkincilMetin = Color.FromArgb(94, 88, 115);      // beyaz üzerinde 6.6:1
        public static readonly Color PasifArkaPlan = Color.FromArgb(236, 234, 242);
        public static readonly Color PasifMetin = Color.FromArgb(118, 113, 134);

        public static readonly Color Basari = Color.FromArgb(27, 122, 70);
        public static readonly Color Hata = Color.FromArgb(180, 35, 24);
        public static readonly Color HataAcik = Color.FromArgb(253, 236, 234);
        public static readonly Color Uyari = Color.FromArgb(138, 83, 0);
        public static readonly Color KapatHover = Color.FromArgb(196, 43, 28);

        private static string? ikonFontuAdi;

        // Windows 11'de "Segoe Fluent Icons", Windows 10'da "Segoe MDL2 Assets" bulunur.
        public static string IkonFontuAdi
        {
            get
            {
                if (ikonFontuAdi == null)
                {
                    using InstalledFontCollection fontlar = new InstalledFontCollection();
                    bool fluentVar = fontlar.Families.Any(f => f.Name == "Segoe Fluent Icons");
                    ikonFontuAdi = fluentVar ? "Segoe Fluent Icons" : "Segoe MDL2 Assets";
                }
                return ikonFontuAdi;
            }
        }

        public static GraphicsPath YuvarlakDikdortgen(Rectangle alan, int yaricap)
        {
            GraphicsPath yol = new GraphicsPath();
            int cap = Math.Min(yaricap * 2, Math.Min(alan.Width, alan.Height));
            if (cap <= 1)
            {
                yol.AddRectangle(alan);
                return yol;
            }

            yol.AddArc(alan.X, alan.Y, cap, cap, 180, 90);
            yol.AddArc(alan.Right - cap, alan.Y, cap, cap, 270, 90);
            yol.AddArc(alan.Right - cap, alan.Bottom - cap, cap, cap, 0, 90);
            yol.AddArc(alan.X, alan.Bottom - cap, cap, cap, 90, 90);
            yol.CloseFigure();
            return yol;
        }

        // Metin kutularına odaklanınca hafif arka plan değişimi: klavye kullanıcısı nerede olduğunu görür.
        public static void GirisAlanlariniHazirla(Control kok)
        {
            foreach (Control kontrol in kok.Controls)
            {
                if (kontrol is TextBox || kontrol is RichTextBox || kontrol is ComboBox)
                {
                    kontrol.Enter += (s, e) => { if (kontrol.Enabled) kontrol.BackColor = OdakArkaPlan; };
                    kontrol.Leave += (s, e) => kontrol.BackColor = Kart;
                }

                if (kontrol.HasChildren)
                    GirisAlanlariniHazirla(kontrol);
            }
        }
    }
}
