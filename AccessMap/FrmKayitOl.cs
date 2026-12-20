using AccessMap.Arayuz;
using AccessMap.Core.Models;
using AccessMap.Core.Servisler;

namespace AccessMap
{
    public partial class FrmKayitOl : TemelForm
    {
        public FrmKayitOl()
        {
            InitializeComponent();
            PencereCubugunuHazirla(pnlTitleBar, btnClose, btnMinimize, btnMaximize, label2);
        }

        private void btnKayitOl_Click(object? sender, EventArgs e)
        {
            Mesaj.EtiketiTemizle(lblHata);
            try
            {
                Kullanici yeni = UygulamaServisleri.Kullanicilar.KayitOl(
                    txtAdSoyad.Text, txtEmail.Text, txtSifre.Text, txtSifreTekrar.Text);

                Mesaj.Goster(this, $"Hoş geldiniz, {yeni.AdSoyad}! Hesabınız oluşturuldu.", MesajTuru.Basari);
                Oturum.Baslat(yeni);
                Gezinti.Git(this, new FrmAnaSayfa());
            }
            catch (DogrulamaHatasi ex)
            {
                Mesaj.EtiketeYaz(lblHata, ex.Message, MesajTuru.Hata);
            }
        }

        private void btnGirisDon_Click(object? sender, EventArgs e)
        {
            Gezinti.Git(this, new FrmGiris());
        }
    }
}
