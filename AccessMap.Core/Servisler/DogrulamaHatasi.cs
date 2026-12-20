using System;

namespace AccessMap.Core.Servisler
{
    // Kullanıcının düzeltebileceği hatalar için (eksik alan, yanlış parola, kayıtlı e-posta...).
    // Exception sınıfından kalıtım alır; arayüz bu türü yakalayıp mesajı doğrudan kullanıcıya gösterir.
    public class DogrulamaHatasi : Exception
    {
        public DogrulamaHatasi(string mesaj) : base(mesaj)
        {
        }
    }
}
