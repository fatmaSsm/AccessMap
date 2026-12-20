using System.ComponentModel;
using AccessMap.Arayuz;
using AccessMap.Core.Models;
using AccessMap.Core.Servisler;

namespace AccessMap
{
    public enum MenuSayfasi { AnaSayfa, EngelBildir, Bildirimler, Profil }

    // Kullanıcı ekranlarının ortak sol menüsü.
    // Önceden her formda aynı butonlar ayrı ayrı vardı; tek bir UserControl'de toplandı.
    public partial class KenarMenu : UserControl
    {
        // Not: Önceden "Rota Planla" adlı ayrı bir menü öğesi vardı; Ana Sayfa ile aynı ekrana gittiği için kaldırıldı.
        // Rota planlama Ana Sayfa'daki paneldedir.
        private MenuSayfasi aktifSayfa = MenuSayfasi.AnaSayfa;

        public KenarMenu()
        {
            InitializeComponent();
            AktifButonuIsaretle();
        }

        [Category("AccessMap"), Description("Menüde vurgulanacak sayfa."), DefaultValue(MenuSayfasi.AnaSayfa)]
        public MenuSayfasi AktifSayfa
        {
            get => aktifSayfa;
            set
            {
                aktifSayfa = value;
                AktifButonuIsaretle();
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!DesignMode)
                KullaniciBilgileriniGoster();
        }

        public void KullaniciBilgileriniGoster()
        {
            Kullanici? kullanici = Oturum.AktifKullanici;
            if (kullanici == null)
                return;

            lblKullaniciAdi.Text = kullanici.AdSoyad;
            lblKullaniciRol.Text = kullanici.RolAdi;
            toolTip1.SetToolTip(lblKullaniciAdi, kullanici.AdSoyad + " (" + kullanici.Email + ")");

            // Polimorfizm: Kullanici için false, Yonetici için true döner.
            btnYoneticiPaneli.Visible = kullanici.BildirimIncelemeYetkisiVarMi();
            BildirimSayisiniGuncelle();
        }

        public void BildirimSayisiniGuncelle()
        {
            Kullanici? kullanici = Oturum.AktifKullanici;
            if (kullanici == null)
                return;

            int sayi = UygulamaServisleri.Bildirimler.OkunmamisSayisi(kullanici.Id);
            btnBildirimler.Text = sayi > 0 ? $"Bildirimler ({sayi})" : "Bildirimler";
            btnBildirimler.AccessibleName = sayi > 0 ? $"Bildirimler, {sayi} okunmamış" : "Bildirimler";
        }

        private void AktifButonuIsaretle()
        {
            btnAnaSayfa.Secili = aktifSayfa == MenuSayfasi.AnaSayfa;
            btnEngelBildir.Secili = aktifSayfa == MenuSayfasi.EngelBildir;
            btnBildirimler.Secili = aktifSayfa == MenuSayfasi.Bildirimler;
            btnProfil.Secili = aktifSayfa == MenuSayfasi.Profil;
        }

        private void Git(Form yeniForm)
        {
            Form? mevcut = FindForm();
            if (mevcut != null)
                Gezinti.Git(mevcut, yeniForm);
        }

        private void btnAnaSayfa_Click(object? sender, EventArgs e)
        {
            if (aktifSayfa != MenuSayfasi.AnaSayfa)
                Git(new FrmAnaSayfa());
        }

        private void btnEngelBildir_Click(object? sender, EventArgs e)
        {
            if (aktifSayfa != MenuSayfasi.EngelBildir)
                Git(new FrmEngelBildir());
        }

        private void btnBildirimler_Click(object? sender, EventArgs e)
        {
            if (aktifSayfa != MenuSayfasi.Bildirimler)
                Git(new FrmBildirimler());
        }

        private void btnProfil_Click(object? sender, EventArgs e)
        {
            if (aktifSayfa != MenuSayfasi.Profil)
                Git(new FrmProfil());
        }

        private void btnYoneticiPaneli_Click(object? sender, EventArgs e)
        {
            // Buton gizli olsa bile yetki burada tekrar kontrol edilir
            if (Oturum.AktifKullanici?.BildirimIncelemeYetkisiVarMi() == true)
                Git(new FrmYoneticiPaneli());
        }

        private void btnCikisYap_Click(object? sender, EventArgs e)
        {
            if (!Mesaj.Onayla(FindForm(), "Oturumu kapatmak istediğinize emin misiniz?"))
                return;

            Oturum.Kapat();
            Git(new FrmGiris());
        }
    }
}
