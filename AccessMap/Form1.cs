using AccessMap.Arayuz;
using AccessMap.Core.Models;
using AccessMap.Core.Servisler;

namespace AccessMap
{
    public partial class FrmGiris : TemelForm
    {
        public FrmGiris()
        {
            InitializeComponent();
            PencereCubugunuHazirla(pnlTitleBar, btnClose, btnMinimize, btnMaximize, label2);
        }

        private void btnGiris_Click(object? sender, EventArgs e)
        {
            Mesaj.EtiketiTemizle(lblHata);
            try
            {
                Kullanici kullanici = UygulamaServisleri.Kullanicilar.GirisYap(txtEmail.Text, txtSifre.Text);
                Oturum.Baslat(kullanici);
                Gezinti.Git(this, new FrmAnaSayfa());
            }
            catch (DogrulamaHatasi ex)
            {
                Mesaj.EtiketeYaz(lblHata, ex.Message, MesajTuru.Hata);
                txtSifre.SelectAll();
                txtSifre.Focus();
            }
        }

        private void btnHesapOlustur_Click(object? sender, EventArgs e)
        {
            Gezinti.Git(this, new FrmKayitOl());
        }

        private void chkSifreGoster_CheckedChanged(object? sender, EventArgs e)
        {
            txtSifre.UseSystemPasswordChar = !chkSifreGoster.Checked;
        }
    }
}
