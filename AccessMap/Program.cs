using AccessMap.Arayuz;

namespace AccessMap
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            try
            {
                UygulamaServisleri.Baslat();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Uygulama verileri yüklenemedi:\n" + ex.Message,
                    "AccessMap", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (UygulamaServisleri.Depo.BozukDosyaYedegi != null)
            {
                MessageBox.Show("Veri dosyası okunamadığı için yeni bir dosya oluşturuldu.\n" +
                                "Eski dosya silinmedi, şu adla saklandı:\n" + UygulamaServisleri.Depo.BozukDosyaYedegi,
                    "AccessMap", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            Application.Run(Gezinti.Baslat(new FrmGiris()));
        }
    }
}
