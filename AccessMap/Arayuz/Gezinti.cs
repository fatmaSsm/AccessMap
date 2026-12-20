namespace AccessMap.Arayuz
{
    // Formlar arası geçiş. Uygulama tek bir ApplicationContext üzerinde çalışır:
    // yeni form açıldığında "ana form" olur, eski form kapatılır (gizlenip bellekte kalmaz).
    // Yeni form eski formun konumunu ve boyutunu devralır; böylece pencere zıplamaz.
    internal static class Gezinti
    {
        private static readonly ApplicationContext baglam = new ApplicationContext();

        public static ApplicationContext Baslat(Form ilkForm)
        {
            baglam.MainForm = ilkForm;
            return baglam;
        }

        public static void Git(Form mevcut, Form yeni)
        {
            bool buyutulmus = mevcut.WindowState == FormWindowState.Maximized;
            Rectangle sinirlar = buyutulmus ? mevcut.RestoreBounds : mevcut.Bounds;

            yeni.StartPosition = FormStartPosition.Manual;

            // Boyut, DPI ölçeklendirmesi bittikten sonra (Load anında) uygulanır
            yeni.Load += (s, e) =>
            {
                yeni.Bounds = sinirlar;
                if (buyutulmus)
                    yeni.WindowState = FormWindowState.Maximized;
            };

            baglam.MainForm = yeni;
            yeni.Show();
            mevcut.Close();
        }
    }
}
