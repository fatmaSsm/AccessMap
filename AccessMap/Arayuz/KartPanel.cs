using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace AccessMap.Arayuz
{
    // Köşeleri yuvarlatılmış, ince kenarlıklı beyaz içerik kartı.
    // Panel sınıfından kalıtım alır; arka plan çizimini (OnPaintBackground) ezer.
    public class KartPanel : Panel
    {
        private int koseYaricapi = 12;
        private Color kenarRengi = Tema.Kenarlik;

        public KartPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Tema.Kart;
            Padding = new Padding(16);
        }

        [Category("AccessMap"), DefaultValue(12)]
        public int KoseYaricapi
        {
            get => koseYaricapi;
            set { koseYaricapi = Math.Max(0, value); Invalidate(); }
        }

        [Category("AccessMap")]
        public Color KenarRengi
        {
            get => kenarRengi;
            set { kenarRengi = value; Invalidate(); }
        }

        private bool ShouldSerializeKenarRengi() => kenarRengi != Tema.Kenarlik;
        private void ResetKenarRengi() => KenarRengi = Tema.Kenarlik;

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent?.BackColor ?? Tema.ArkaPlan);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle alan = new Rectangle(0, 0, Width - 1, Height - 1);
            using GraphicsPath yol = Tema.YuvarlakDikdortgen(alan, KoseYaricapi);
            using SolidBrush firca = new SolidBrush(BackColor);
            g.FillPath(firca, yol);

            if (KenarRengi != Color.Transparent)
            {
                using Pen kalem = new Pen(KenarRengi);
                g.DrawPath(kalem, yol);
            }
        }
    }
}
