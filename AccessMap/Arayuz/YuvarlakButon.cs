using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace AccessMap.Arayuz
{
    public enum ButonStili
    {
        Birincil,      // dolgu mor: sayfadaki ana eylem
        Ikincil,       // beyaz, kenarlıklı: yardımcı eylem veya filtre
        Menu,          // kenar menüsü öğesi
        Tehlike,       // reddetme, silme gibi geri alınamaz eylemler
        Baglanti,      // metin bağlantısı görünümü
        Pencere,       // başlık çubuğundaki küçült/büyüt
        PencereKapat   // başlık çubuğundaki kapat
    }

    // Uygulamadaki bütün butonların temeli.
    // Button sınıfından kalıtım alır ve OnPaint metodunu ezerek (override) kendi çizimini yapar;
    // böylece köşe yuvarlaklığı, üzerine gelme, basılma, odak ve pasif durumları her yerde aynı görünür.
    public class YuvarlakButon : Button
    {
        private ButonStili stil = ButonStili.Birincil;
        private bool secili;
        private string ikon = "";
        private int koseYaricapi = 8;
        private bool fareUstunde;
        private bool basili;

        public YuvarlakButon()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            Size = new Size(160, 40);
        }

        [Category("AccessMap"), Description("Butonun görsel türü."), DefaultValue(ButonStili.Birincil)]
        public ButonStili Stil
        {
            get => stil;
            set { stil = value; Invalidate(); }
        }

        [Category("AccessMap"), Description("Aktif menü öğesi veya seçili filtre."), DefaultValue(false)]
        public bool Secili
        {
            get => secili;
            set { secili = value; Invalidate(); }
        }

        [Category("AccessMap"), Description("Segoe Fluent Icons / MDL2 karakteri (örn. \\uE80F)."), DefaultValue("")]
        public string Ikon
        {
            get => ikon;
            set { ikon = value ?? ""; Invalidate(); }
        }

        [Category("AccessMap"), DefaultValue(8)]
        public int KoseYaricapi
        {
            get => koseYaricapi;
            set { koseYaricapi = Math.Max(0, value); Invalidate(); }
        }

        protected override void OnMouseEnter(EventArgs e) { fareUstunde = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { fareUstunde = false; basili = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) { basili = true; Invalidate(); } base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { basili = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { Cursor = Enabled ? Cursors.Hand : Cursors.Default; Invalidate(); base.OnEnabledChanged(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent?.BackColor ?? Tema.ArkaPlan);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            RenkleriBelirle(out Color arkaPlan, out Color yazi, out Color kenar);

            Rectangle alan = new Rectangle(0, 0, Width - 1, Height - 1);
            int yaricap = Stil == ButonStili.Pencere || Stil == ButonStili.PencereKapat ? 0 : KoseYaricapi;

            if (arkaPlan != Color.Transparent)
            {
                using GraphicsPath yol = Tema.YuvarlakDikdortgen(alan, yaricap);
                using SolidBrush firca = new SolidBrush(arkaPlan);
                g.FillPath(firca, yol);
                if (kenar != Color.Transparent)
                {
                    using Pen kalem = new Pen(kenar);
                    g.DrawPath(kalem, yol);
                }
            }

            // Aktif menü öğesi yalnızca renkle değil, soldaki çizgi ve kalın yazıyla da belirtilir.
            if (Stil == ButonStili.Menu && Secili)
            {
                using SolidBrush cizgi = new SolidBrush(Tema.Birincil);
                g.FillRectangle(cizgi, 0, 8, 4, Height - 16);
            }

            IcerigiCiz(g, yazi);

            if (Focused && ShowFocusCues)
            {
                Rectangle odak = Rectangle.Inflate(alan, -2, -2);
                using GraphicsPath odakYolu = Tema.YuvarlakDikdortgen(odak, Math.Max(0, yaricap - 2));
                using Pen odakKalemi = new Pen(Stil == ButonStili.Birincil ? Color.White : Tema.Birincil, 2) { DashStyle = DashStyle.Solid };
                g.DrawPath(odakKalemi, odakYolu);
            }
        }

        private void IcerigiCiz(Graphics g, Color yazi)
        {
            bool kalin = Secili && (Stil == ButonStili.Menu || Stil == ButonStili.Ikincil);
            using Font yaziFontu = kalin ? new Font(Font, FontStyle.Bold) : (Font)Font.Clone();
            using Font ikonFontu = new Font(Tema.IkonFontuAdi, Font.SizeInPoints + 1, FontStyle.Regular, GraphicsUnit.Point);

            const TextFormatFlags bicim = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine |
                                          TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis;

            // Ölçüm EndEllipsis olmadan yapılır; aksi halde sınırsız alanda genişlik yanlış (çok küçük) hesaplanır
            const TextFormatFlags olcum = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine;
            Size ikonBoyutu = Ikon.Length > 0 ? TextRenderer.MeasureText(g, Ikon, ikonFontu, Size.Empty, olcum) : Size.Empty;
            Size yaziBoyutu = Text.Length > 0 ? TextRenderer.MeasureText(g, Text, yaziFontu, Size.Empty, olcum) : Size.Empty;
            int bosluk = Ikon.Length > 0 && Text.Length > 0 ? 10 : 0;
            int toplam = ikonBoyutu.Width + bosluk + yaziBoyutu.Width;

            int x = Stil == ButonStili.Menu
                ? 16
                : Math.Max(Padding.Left, (Width - toplam) / 2);

            if (Ikon.Length > 0)
            {
                Rectangle ikonAlani = new Rectangle(x, 0, ikonBoyutu.Width, Height);
                TextRenderer.DrawText(g, Ikon, ikonFontu, ikonAlani, yazi, bicim);
                x += ikonBoyutu.Width + bosluk;
            }

            if (Text.Length > 0)
            {
                Rectangle yaziAlani = new Rectangle(x, 0, Math.Max(0, Width - x - 8), Height);
                TextRenderer.DrawText(g, Text, yaziFontu, yaziAlani, yazi, bicim);
            }
        }

        private void RenkleriBelirle(out Color arkaPlan, out Color yazi, out Color kenar)
        {
            kenar = Color.Transparent;

            if (!Enabled)
            {
                arkaPlan = Stil == ButonStili.Menu || Stil == ButonStili.Baglanti ? Color.Transparent : Tema.PasifArkaPlan;
                yazi = Tema.PasifMetin;
                return;
            }

            switch (Stil)
            {
                case ButonStili.Birincil:
                    arkaPlan = basili ? Tema.BirincilBasili : fareUstunde ? Tema.BirincilHover : Tema.Birincil;
                    yazi = Color.White;
                    break;

                case ButonStili.Ikincil:
                    arkaPlan = basili ? Tema.BirincilAcikHover : (fareUstunde || Secili) ? Tema.BirincilAcik : Tema.Kart;
                    yazi = Tema.Birincil;
                    kenar = Secili ? Tema.Birincil : Tema.KenarlikKoyu;
                    break;

                case ButonStili.Menu:
                    arkaPlan = basili ? Tema.BirincilAcikHover : (fareUstunde || Secili) ? Tema.BirincilAcik : Color.Transparent;
                    yazi = Secili ? Tema.Birincil : Tema.Metin;
                    break;

                case ButonStili.Tehlike:
                    arkaPlan = basili || fareUstunde ? Tema.HataAcik : Tema.Kart;
                    yazi = Tema.Hata;
                    kenar = Color.FromArgb(232, 180, 175);
                    break;

                case ButonStili.Baglanti:
                    arkaPlan = basili || fareUstunde ? Tema.BirincilAcik : Color.Transparent;
                    yazi = Tema.Birincil;
                    break;

                case ButonStili.PencereKapat:
                    arkaPlan = basili || fareUstunde ? Tema.KapatHover : Color.Transparent;
                    yazi = basili || fareUstunde ? Color.White : Tema.Metin;
                    break;

                default: // Pencere
                    arkaPlan = basili ? Tema.BirincilAcikHover : fareUstunde ? Tema.BirincilAcik : Color.Transparent;
                    yazi = Tema.Metin;
                    break;
            }
        }
    }
}
