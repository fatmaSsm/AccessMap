using AccessMap.Core.Harita;
using AccessMap.Core.Servisler;

namespace AccessMap.Arayuz
{
    // Formların ortak kullandığı Core nesneleri uygulama açılırken bir kez oluşturulur.
    internal static class UygulamaServisleri
    {
        private static VeriDeposu? depo;
        private static KullaniciServisi? kullanicilar;
        private static BildirimServisi? bildirimler;
        private static EngelBildirimServisi? engelBildirimleri;
        private static YolAgi? yolAgi;

        public static VeriDeposu Depo => depo ?? throw BaslatilmadiHatasi();
        public static KullaniciServisi Kullanicilar => kullanicilar ?? throw BaslatilmadiHatasi();
        public static BildirimServisi Bildirimler => bildirimler ?? throw BaslatilmadiHatasi();
        public static EngelBildirimServisi EngelBildirimleri => engelBildirimleri ?? throw BaslatilmadiHatasi();

        // Yol ağı ilk rota isteğinde yüklenir
        public static YolAgi YolAgi => yolAgi ??= YolAgi.KampusAginiYukle();

        public static bool BaslatildiMi => depo != null;

        public static void Baslat()
        {
            depo = new VeriDeposu(VeriDeposu.VarsayilanDosyaYolu());
            depo.Yukle();

            kullanicilar = new KullaniciServisi(depo);
            bildirimler = new BildirimServisi(depo);
            engelBildirimleri = new EngelBildirimServisi(depo, bildirimler);

            kullanicilar.VarsayilanYoneticiyiOlustur();

            // Yöneticinin süre verdiği ve süresi dolan engeller kapatılır, bildirenlere haber verilir.
            // (Rota hesabı süresi dolan engeli bu adım olmadan da dikkate almaz.)
            try
            {
                engelBildirimleri.SuresiDolanEngelleriKapat();
            }
            catch (IOException)
            {
                // Kayıt yazılamazsa bir sonraki açılışta yeniden denenir
            }
        }

        private static InvalidOperationException BaslatilmadiHatasi()
        {
            return new InvalidOperationException("Uygulama servisleri başlatılmadı.");
        }
    }
}
