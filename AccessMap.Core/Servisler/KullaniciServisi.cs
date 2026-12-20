using System;
using System.Collections.Generic;
using System.Linq;
using AccessMap.Core.Guvenlik;
using AccessMap.Core.Models;

namespace AccessMap.Core.Servisler
{
    // Kayıt, giriş, profil ve parola işlemleri. Kurallar arayüzde değil burada kontrol edilir.
    public class KullaniciServisi
    {
        public const int EnKisaParolaUzunlugu = 8;

        // İlk çalıştırmada yönetici işlemlerini deneyebilmek için oluşturulan hesap.
        // Giriş yaptıktan sonra Profil ekranından parolanın değiştirilmesi önerilir.
        public const string VarsayilanYoneticiEposta = "yonetici@accessmap.local";
        public const string VarsayilanYoneticiParola = "Yonetici2026";

        private readonly VeriDeposu depo;

        public KullaniciServisi(VeriDeposu depo)
        {
            this.depo = depo ?? throw new ArgumentNullException(nameof(depo));
        }

        public bool VarsayilanYoneticiyiOlustur()
        {
            if (depo.Kullanicilar.OfType<Yonetici>().Any())
                return false;

            Yonetici yonetici = new Yonetici(depo.YeniKullaniciId(), "Sistem Yöneticisi",
                VarsayilanYoneticiEposta, ParolaHasher.Hashle(VarsayilanYoneticiParola));
            yonetici.GorevAlani = "Engel bildirimlerinin incelenmesi";
            depo.Kullanicilar.Add(yonetici);
            depo.Kaydet();
            return true;
        }

        public Kullanici KayitOl(string adSoyad, string email, string parola, string parolaTekrar)
        {
            if (string.IsNullOrWhiteSpace(adSoyad) || string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrEmpty(parola) || string.IsNullOrEmpty(parolaTekrar))
                throw new DogrulamaHatasi("Lütfen bütün alanları doldurun.");

            ParolaKurallariniKontrolEt(parola);
            if (parola != parolaTekrar)
                throw new DogrulamaHatasi("Girdiğiniz parolalar birbiriyle aynı değil.");

            EpostaKullanilabilirMi(email, haricKullaniciId: null);

            try
            {
                Kullanici yeni = new Kullanici(depo.YeniKullaniciId(), adSoyad, email, ParolaHasher.Hashle(parola));
                depo.Kullanicilar.Add(yeni);
                depo.Kaydet();
                return yeni;
            }
            catch (ArgumentException ex)
            {
                // Model sınıfındaki doğrulama mesajını kullanıcıya aynen iletir
                throw new DogrulamaHatasi(ex.Message);
            }
        }

        public Kullanici GirisYap(string email, string parola)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(parola))
                throw new DogrulamaHatasi("E-posta ve parola alanlarını doldurun.");

            Kullanici? kullanici = EpostaIleBul(email);

            // Güvenlik: e-postanın mı parolanın mı yanlış olduğu söylenmez.
            if (kullanici == null || !ParolaHasher.Dogrula(parola, kullanici.SifreHash))
                throw new DogrulamaHatasi("E-posta veya parola hatalı.");

            return kullanici;
        }

        public void ProfilGuncelle(Kullanici kullanici, string adSoyad, string email, string telefon)
        {
            if (kullanici == null) throw new ArgumentNullException(nameof(kullanici));
            EpostaKullanilabilirMi(email, kullanici.Id);

            // Önce bütün değerler doğrulanır, sonra atanır; böylece yarım güncelleme olmaz.
            string eskiAd = kullanici.AdSoyad, eskiEposta = kullanici.Email, eskiTelefon = kullanici.Telefon;
            try
            {
                kullanici.AdSoyad = adSoyad;
                kullanici.Email = email;
                kullanici.Telefon = telefon;
            }
            catch (ArgumentException ex)
            {
                kullanici.AdSoyad = eskiAd;
                kullanici.Email = eskiEposta;
                kullanici.Telefon = eskiTelefon;
                throw new DogrulamaHatasi(ex.Message);
            }
            depo.Kaydet();
        }

        public void TercihleriKaydet(Kullanici kullanici, bool merdivensizRota)
        {
            if (kullanici == null) throw new ArgumentNullException(nameof(kullanici));
            kullanici.MerdivensizRota = merdivensizRota;
            depo.Kaydet();
        }

        public void ParolaDegistir(Kullanici kullanici, string mevcutParola, string yeniParola, string yeniParolaTekrar)
        {
            if (kullanici == null) throw new ArgumentNullException(nameof(kullanici));
            if (string.IsNullOrEmpty(mevcutParola) || string.IsNullOrEmpty(yeniParola) || string.IsNullOrEmpty(yeniParolaTekrar))
                throw new DogrulamaHatasi("Parola değiştirmek için üç alanı da doldurun.");
            if (!ParolaHasher.Dogrula(mevcutParola, kullanici.SifreHash))
                throw new DogrulamaHatasi("Mevcut parolanız hatalı.");

            ParolaKurallariniKontrolEt(yeniParola);
            if (yeniParola != yeniParolaTekrar)
                throw new DogrulamaHatasi("Yeni parolalar birbiriyle aynı değil.");
            if (yeniParola == mevcutParola)
                throw new DogrulamaHatasi("Yeni parola mevcut paroladan farklı olmalıdır.");

            kullanici.SifreDegistir(ParolaHasher.Hashle(yeniParola));
            depo.Kaydet();
        }

        // Kullanıcı listesini yalnızca yetkili kişiler görebilir.
        public IReadOnlyList<Kullanici> TumKullanicilar(Kullanici isteyen)
        {
            if (isteyen == null || !isteyen.BildirimIncelemeYetkisiVarMi())
                throw new UnauthorizedAccessException("Kullanıcı listesini görüntüleme yetkiniz yok.");

            return depo.Kullanicilar.OrderBy(k => k.KayitTarihi).ToList();
        }

        public Kullanici? IdIleBul(int id)
        {
            return depo.Kullanicilar.FirstOrDefault(k => k.Id == id);
        }

        public static void ParolaKurallariniKontrolEt(string parola)
        {
            if (parola.Length < EnKisaParolaUzunlugu)
                throw new DogrulamaHatasi($"Parola en az {EnKisaParolaUzunlugu} karakter olmalıdır.");
            if (!parola.Any(char.IsLetter) || !parola.Any(char.IsDigit))
                throw new DogrulamaHatasi("Parola en az bir harf ve bir rakam içermelidir.");
        }

        private Kullanici? EpostaIleBul(string email)
        {
            string aranan = email.Trim();
            return depo.Kullanicilar.FirstOrDefault(
                k => string.Equals(k.Email, aranan, StringComparison.OrdinalIgnoreCase));
        }

        private void EpostaKullanilabilirMi(string email, int? haricKullaniciId)
        {
            Kullanici? mevcut = EpostaIleBul(email ?? "");
            if (mevcut != null && mevcut.Id != haricKullaniciId)
                throw new DogrulamaHatasi("Bu e-posta adresiyle kayıtlı bir hesap zaten var.");
        }
    }
}
