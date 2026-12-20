using System.Globalization;
using AccessMap.Arayuz;
using AccessMap.Core.Models;
using AccessMap.Core.Servisler;

namespace AccessMap
{
    public partial class FrmProfil : TemelForm
    {
        public FrmProfil()
        {
            InitializeComponent();
            PencereCubugunuHazirla(pnlTitleBar, btnClose, btnMinimize, btnMaximize, label1);
        }

        private void FrmProfil_Load(object? sender, EventArgs e)
        {
            Kullanici kullanici = Oturum.KullaniciGetir();
            txtAdSoyad.Text = kullanici.AdSoyad;
            txtEmail.Text = kullanici.Email;
            txtTelefon.Text = kullanici.Telefon;
            chkMerdivensiz.Checked = kullanici.MerdivensizRota;
            chkRampa.Checked = kullanici.RampaTercihi;
            chkAzEgim.Checked = kullanici.AzEgimliRota;
            OzetiGoster(kullanici);
        }

        private void OzetiGoster(Kullanici kullanici)
        {
            lblBasHarfler.Text = BasHarfler(kullanici.AdSoyad);
            lblAdSoyad.Text = kullanici.AdSoyad;
            lblEposta.Text = kullanici.Email;
            lblRol.Text = kullanici.RolAdi; // Yonetici sınıfında override edilmiş özellik
            lblKayitTarihi.Text = "Kayıt tarihi: " +
                                  kullanici.KayitTarihi.ToString("d MMMM yyyy", new CultureInfo("tr-TR"));
            toolTip1.SetToolTip(lblAdSoyad, kullanici.AdSoyad);
        }

        private static string BasHarfler(string adSoyad)
        {
            string[] parcalar = adSoyad.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parcalar.Length == 0) return "?";
            CultureInfo tr = new CultureInfo("tr-TR");
            string ilk = parcalar[0][..1].ToUpper(tr);
            string son = parcalar.Length > 1 ? parcalar[^1][..1].ToUpper(tr) : "";
            return ilk + son;
        }

        private void btnBilgileriGuncelle_Click(object? sender, EventArgs e)
        {
            Kullanici kullanici = Oturum.KullaniciGetir();
            try
            {
                UygulamaServisleri.Kullanicilar.ProfilGuncelle(kullanici, txtAdSoyad.Text, txtEmail.Text, txtTelefon.Text);
            }
            catch (DogrulamaHatasi ex)
            {
                Mesaj.EtiketeYaz(lblProfilDurum, ex.Message, MesajTuru.Hata);
                return;
            }

            Mesaj.EtiketeYaz(lblProfilDurum, "Bilgileriniz güncellendi.", MesajTuru.Basari);
            OzetiGoster(kullanici);
            kenarMenu.KullaniciBilgileriniGoster();
        }

        private void btnTercihKaydet_Click(object? sender, EventArgs e)
        {
            UygulamaServisleri.Kullanicilar.TercihleriKaydet(Oturum.KullaniciGetir(), chkMerdivensiz.Checked);
            Mesaj.EtiketeYaz(lblTercihDurum, "Tercihiniz kaydedildi.", MesajTuru.Basari);
        }

        private void btnSifreDegistir_Click(object? sender, EventArgs e)
        {
            try
            {
                UygulamaServisleri.Kullanicilar.ParolaDegistir(Oturum.KullaniciGetir(),
                    txtMevcutSifre.Text, txtYeniSifre.Text, txtYeniSifreTekrar.Text);
            }
            catch (DogrulamaHatasi ex)
            {
                Mesaj.EtiketeYaz(lblSifreDurum, ex.Message, MesajTuru.Hata);
                return;
            }

            txtMevcutSifre.Clear();
            txtYeniSifre.Clear();
            txtYeniSifreTekrar.Clear();
            Mesaj.EtiketeYaz(lblSifreDurum, "Parolanız değiştirildi.", MesajTuru.Basari);
        }
    }
}
