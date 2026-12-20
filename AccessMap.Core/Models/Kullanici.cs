using System;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace AccessMap.Core.Models
{
    // Kullanici ve Yonetici aynı listede dosyaya yazılır; "tur" alanı hangi sınıftan
    // nesne oluşturulacağını belirler (kalıtımın kayıt dosyasındaki karşılığı).
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "tur")]
    [JsonDerivedType(typeof(Kullanici), "Kullanici")]
    [JsonDerivedType(typeof(Yonetici), "Yonetici")]
    public class Kullanici
    {
        private static readonly Regex EpostaDeseni = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        private static readonly Regex TelefonDeseni = new Regex(@"^\+?[0-9 ]{10,16}$");

        private string adSoyad = "";
        private string email = "";
        private string telefon = "";

        public int Id { get; private set; }
        public string AdSoyad
        {
            get => adSoyad;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 3)
                    throw new ArgumentException("Ad soyad en az 3 karakter olmalıdır.");
                adSoyad = value.Trim();
            }
        }
        public string Email
        {
            get => email;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || !EpostaDeseni.IsMatch(value.Trim()))
                    throw new ArgumentException("Geçerli bir e-posta adresi giriniz.");
                email = value.Trim().ToLowerInvariant();
            }
        }

        // Parolanın kendisi değil, PBKDF2 ile üretilmiş özeti saklanır (bkz. ParolaHasher).
        [JsonInclude]
        public string SifreHash { get; private set; } = "";

        public string Telefon
        {
            get => telefon;
            set
            {
                string temiz = (value ?? "").Trim();
                if (temiz.Length > 0 && !TelefonDeseni.IsMatch(temiz))
                    throw new ArgumentException("Telefon numarası 10-16 rakamdan oluşmalıdır (örn. 05xx xxx xx xx).");
                telefon = temiz;
            }
        }

        [JsonIgnore]
        public string Rol { get; protected set; } = "Kullanici";

        [JsonInclude]
        public DateTime KayitTarihi { get; private set; }

        public bool RampaTercihi { get; set; }
        public bool MerdivensizRota { get; set; }
        public bool AzEgimliRota { get; set; }

        // Arayüzde gösterilecek rol adı. Yonetici sınıfı bu metodu ezer (override).
        [JsonIgnore]
        public virtual string RolAdi => "Standart Kullanıcı";

        public Kullanici(int id, string adSoyad, string email, string sifreHash)
        {
            if (id < 0) throw new ArgumentOutOfRangeException(nameof(id));

            Id = id;
            AdSoyad = adSoyad;
            Email = email;
            SifreHashAta(sifreHash);

            KayitTarihi = DateTime.Now;
        }

        // Standart kullanıcı engel bildirimlerini inceleyemez.
        // Yetki kontrolü bu sanal metot üzerinden yapılır; Yonetici kendi kuralını yazar.
        public virtual bool BildirimIncelemeYetkisiVarMi()
        {
            return false;
        }

        public void SifreDegistir(string yeniSifreHash)
        {
            SifreHashAta(yeniSifreHash);
        }

        private void SifreHashAta(string sifreHash)
        {
            SifreHash = !string.IsNullOrWhiteSpace(sifreHash)
                ? sifreHash
                : throw new ArgumentException("Parola hash değeri boş olamaz.");
        }
    }
}
