using System.ComponentModel;
using System.Runtime.InteropServices;

namespace AccessMap.Arayuz
{
    // Bütün AccessMap pencerelerinin ortak üst sınıfı.
    // Windows'un standart çerçevesi kaldırıldığı için (FormBorderStyle.None) sürükleme, büyütme,
    // kenarlardan boyutlandırma ve görev çubuğundan küçültme davranışları burada bir kez yazılır.
    public class TemelForm : Form
    {
        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int WM_NCHITTEST = 0x84;
        private const int HTCLIENT = 1, HTCAPTION = 2;
        private const int HTLEFT = 10, HTRIGHT = 11, HTTOP = 12, HTTOPLEFT = 13, HTTOPRIGHT = 14;
        private const int HTBOTTOM = 15, HTBOTTOMLEFT = 16, HTBOTTOMRIGHT = 17;
        private const int WS_MINIMIZEBOX = 0x20000;
        private const int CS_DROPSHADOW = 0x20000;

        private const int KenarKalinligi = 5;

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        private YuvarlakButon? buyutButonu;

        public TemelForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            DoubleBuffered = true;
            BackColor = Tema.ArkaPlan;
            Padding = new Padding(KenarKalinligi);
        }

        // Çerçevesiz pencerenin görev çubuğundan küçültülebilmesi ve gölge alması için
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams parametreler = base.CreateParams;
                parametreler.Style |= WS_MINIMIZEBOX;
                parametreler.ClassStyle |= CS_DROPSHADOW;
                return parametreler;
            }
        }

        // Başlık çubuğunu ve pencere butonlarını bağlar. Her form kurucusunda bir kez çağrılır.
        protected void PencereCubugunuHazirla(Control cubuk, YuvarlakButon kapat, YuvarlakButon kucult,
                                               YuvarlakButon buyut, params Control[] digerSuruklemeAlanlari)
        {
            cubuk.MouseDown += CubukFareBasildi;
            foreach (Control alan in digerSuruklemeAlanlari)
                alan.MouseDown += CubukFareBasildi;

            kapat.Click += (s, e) => Close();
            kucult.Click += (s, e) => WindowState = FormWindowState.Minimized;
            buyut.Click += (s, e) => BuyutVeyaGeriAl();

            buyutButonu = buyut;
            BuyutButonunuGuncelle();
        }

        protected void BuyutVeyaGeriAl()
        {
            WindowState = WindowState == FormWindowState.Maximized
                ? FormWindowState.Normal
                : FormWindowState.Maximized;
        }

        private void CubukFareBasildi(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            if (e.Clicks == 2)
            {
                BuyutVeyaGeriAl();
                return;
            }

            // Windows'a "başlık çubuğu sürükleniyor" mesajı gönderilir; böylece ekran kenarına
            // yapıştırma (Aero Snap) gibi standart davranışlar da çalışır.
            ReleaseCapture();
            SendMessage(Handle, WM_NCLBUTTONDOWN, (IntPtr)HTCAPTION, IntPtr.Zero);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode)
                return;

            // Küçük ekranlarda pencere çalışma alanından taşmasın
            Rectangle calismaAlani = Screen.FromControl(this).WorkingArea;
            if (Width > calismaAlani.Width || Height > calismaAlani.Height)
            {
                Size = new Size(Math.Min(Width, calismaAlani.Width), Math.Min(Height, calismaAlani.Height));
                Location = calismaAlani.Location;
            }

            Tema.GirisAlanlariniHazirla(this);
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            // Büyütülmüş pencere görev çubuğunun üstüne taşmasın
            Screen ekran = Screen.FromControl(this);
            MaximizedBounds = new Rectangle(
                ekran.WorkingArea.X - ekran.Bounds.X, ekran.WorkingArea.Y - ekran.Bounds.Y,
                ekran.WorkingArea.Width, ekran.WorkingArea.Height);

            // Normal boyutta kenarlardan boyutlandırma için ince bir çerçeve bırakılır
            Padding = WindowState == FormWindowState.Maximized
                ? Padding.Empty
                : new Padding(LogicalToDeviceUnits(KenarKalinligi));

            BuyutButonunuGuncelle();
            base.OnSizeChanged(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (WindowState != FormWindowState.Maximized)
            {
                using Pen kalem = new Pen(Tema.KenarlikKoyu);
                e.Graphics.DrawRectangle(kalem, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1);
            }
        }

        // Fare pencere kenarına geldiğinde Windows'a "burası boyutlandırma kenarı" denir.
        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            if (m.Msg != WM_NCHITTEST || (int)m.Result != HTCLIENT || WindowState != FormWindowState.Normal)
                return;

            Point nokta = PointToClient(Cursor.Position);
            int kenar = Math.Max(Padding.Left, 4);
            bool sol = nokta.X < kenar;
            bool sag = nokta.X >= ClientSize.Width - kenar;
            bool ust = nokta.Y < kenar;
            bool alt = nokta.Y >= ClientSize.Height - kenar;

            if (ust && sol) m.Result = (IntPtr)HTTOPLEFT;
            else if (ust && sag) m.Result = (IntPtr)HTTOPRIGHT;
            else if (alt && sol) m.Result = (IntPtr)HTBOTTOMLEFT;
            else if (alt && sag) m.Result = (IntPtr)HTBOTTOMRIGHT;
            else if (sol) m.Result = (IntPtr)HTLEFT;
            else if (sag) m.Result = (IntPtr)HTRIGHT;
            else if (ust) m.Result = (IntPtr)HTTOP;
            else if (alt) m.Result = (IntPtr)HTBOTTOM;
        }

        private void BuyutButonunuGuncelle()
        {
            if (buyutButonu == null)
                return;

            bool buyuk = WindowState == FormWindowState.Maximized;
            buyutButonu.Ikon = buyuk ? "" : "";
            buyutButonu.AccessibleName = buyuk ? "Önceki boyuta döndür" : "Ekranı kapla";
        }
    }
}
