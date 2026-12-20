using System;
using System.Security.Cryptography;

namespace AccessMap.Core.Guvenlik
{
    // Parolalar hiçbir zaman açık metin olarak saklanmaz.
    // PBKDF2 (SHA-256, 100.000 tekrar) ve her kullanıcıya özel rastgele "tuz" kullanılır.
    // .NET'in kendi kriptografi kütüphanesi kullanıldığı için ek paket gerekmez.
    // Saklanan biçim: PBKDF2$tekrar$tuz(Base64)$ozet(Base64)
    public static class ParolaHasher
    {
        private const int TuzUzunlugu = 16;
        private const int OzetUzunlugu = 32;
        private const int TekrarSayisi = 100_000;

        public static string Hashle(string parola)
        {
            if (string.IsNullOrEmpty(parola))
                throw new ArgumentException("Parola boş olamaz.", nameof(parola));

            byte[] tuz = RandomNumberGenerator.GetBytes(TuzUzunlugu);
            byte[] ozet = Rfc2898DeriveBytes.Pbkdf2(parola, tuz, TekrarSayisi, HashAlgorithmName.SHA256, OzetUzunlugu);

            return $"PBKDF2${TekrarSayisi}${Convert.ToBase64String(tuz)}${Convert.ToBase64String(ozet)}";
        }

        public static bool Dogrula(string parola, string saklananHash)
        {
            if (string.IsNullOrEmpty(parola) || string.IsNullOrEmpty(saklananHash))
                return false;

            string[] parcalar = saklananHash.Split('$');
            if (parcalar.Length != 4 || parcalar[0] != "PBKDF2" || !int.TryParse(parcalar[1], out int tekrar))
                return false;

            try
            {
                byte[] tuz = Convert.FromBase64String(parcalar[2]);
                byte[] beklenen = Convert.FromBase64String(parcalar[3]);
                byte[] hesaplanan = Rfc2898DeriveBytes.Pbkdf2(parola, tuz, tekrar, HashAlgorithmName.SHA256, beklenen.Length);

                // Sabit süreli karşılaştırma: zamanlama saldırılarına karşı
                return CryptographicOperations.FixedTimeEquals(hesaplanan, beklenen);
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
