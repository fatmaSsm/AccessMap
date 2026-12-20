using System;
using AccessMap.Core.Models;

namespace AccessMap.Core.Servisler
{
    // Uygulamada o anda giriş yapmış kullanıcıyı tutar.
    public static class Oturum
    {
        public static Kullanici? AktifKullanici { get; private set; }

        public static bool AcikMi => AktifKullanici != null;

        public static void Baslat(Kullanici kullanici)
        {
            AktifKullanici = kullanici ?? throw new ArgumentNullException(nameof(kullanici));
        }

        public static void Kapat()
        {
            AktifKullanici = null;
        }

        // Oturum açık değilse anlaşılır bir hata verir.
        public static Kullanici KullaniciGetir()
        {
            return AktifKullanici ?? throw new InvalidOperationException("Bu işlem için giriş yapmanız gerekir.");
        }
    }
}
