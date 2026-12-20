using System.Text.Json;
using AccessMap.Arayuz;
using AccessMap.Core.Harita;
using AccessMap.Core.Models;
using AccessMap.Core.Servisler;
using Microsoft.Web.WebView2.Core;

namespace AccessMap
{
    public partial class FrmEngelBildir : TemelForm
    {
        private Koordinat? secilenNokta;
        private string? secilenFotografYolu;
        private bool haritaHazir;

        public FrmEngelBildir()
        {
            InitializeComponent();
            PencereCubugunuHazirla(pnlTitleBar, btnClose, btnMinimize, btnMaximize, label2);
            ListeleriDoldur();
        }

        private void ListeleriDoldur()
        {
            cmbEngelTuru.Items.AddRange(EngelBildirimServisi.EngelTurleri);
            cmbAciliyet.Items.AddRange(EngelBildirimServisi.AciliyetSeviyeleri);
            cmbKonum.Items.AddRange(KampusKonumlari.Tumu.ToArray());

            cmbAciliyet.SelectedItem = "Normal";
        }

        private async void FrmEngelBildir_Shown(object? sender, EventArgs e)
        {
            cmbEngelTuru.Focus();
            try
            {
                haritaSecim.WebMessageReceived += HaritaSecim_WebMessageReceived;
                await HaritaYardimcisi.BaslatAsync(haritaSecim);
            }
            catch (WebView2RuntimeNotFoundException)
            {
                HaritaDurumuGoster("Konum seçimi için Microsoft Edge WebView2 Runtime gereklidir.");
            }
            catch (Exception ex) when (!IsDisposed)
            {
                HaritaDurumuGoster("Harita başlatılamadı: " + ex.Message);
            }
        }

        private void HaritaDurumuGoster(string metin)
        {
            if (IsDisposed) return;
            lblHaritaDurumu.Text = "⚠ " + metin;
            lblHaritaDurumu.Visible = true;
            lblHaritaDurumu.BringToFront();
        }

        private async void HaritaSecim_WebMessageReceived(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            try
            {
                using JsonDocument belge = JsonDocument.Parse(e.WebMessageAsJson);
                JsonElement mesaj = belge.RootElement;

                switch (HaritaYardimcisi.MesajTuru(mesaj))
                {
                    case "hazir":
                        haritaHazir = true;
                        lblHaritaDurumu.Visible = false;
                        await HaritaYardimcisi.KonumlariGonderAsync(haritaSecim);
                        await HaritaYardimcisi.EngelleriGonderAsync(haritaSecim, UygulamaServisleri.EngelBildirimleri.AktifEngeller());
                        await HaritaYardimcisi.CagirAsync(haritaSecim, "secimModunuAc");
                        break;

                    case "noktaSecildi":
                        NoktaSecildi(new Koordinat(mesaj.GetProperty("enlem").GetDouble(), mesaj.GetProperty("boylam").GetDouble()));
                        break;

                    case "konumTiklandi":
                        cmbKonum.SelectedItem = KampusKonumlari.Bul(mesaj.GetProperty("id").GetInt32());
                        break;

                    case "hata":
                        HaritaDurumuGoster(mesaj.TryGetProperty("mesaj", out JsonElement m) ? m.GetString() ?? "" : "Harita yüklenemedi.");
                        break;
                }
            }
            catch (Exception ex) when (ex is JsonException || ex is InvalidOperationException || ex is ObjectDisposedException)
            {
                // Form kapanırken gelen veya bozuk mesajlar yok sayılır
            }
        }

        private void NoktaSecildi(Koordinat nokta)
        {
            secilenNokta = nokta;

            // En yakın kampüs konumu otomatik önerilir; kullanıcı isterse değiştirebilir
            Konum enYakin = KampusKonumlari.EnYakin(nokta);
            cmbKonum.SelectedItem = enYakin;

            lblSecilenNokta.ForeColor = Tema.Basari;
            lblSecilenNokta.Text = $"✓ İşaretlenen nokta: {nokta}  ({enYakin.KonumAdi} yakını)";
        }

        private async void cmbKonum_SelectedIndexChanged(object? sender, EventArgs e)
        {
            // Henüz nokta işaretlenmediyse seçilen konuma yakınlaşarak kullanıcıya yardımcı olunur
            if (haritaHazir && secilenNokta == null && cmbKonum.SelectedItem is Konum konum)
                await HaritaYardimcisi.CagirAsync(haritaSecim, "konumaOdaklan", konum.Id);
        }

        private void richTextBox1_TextChanged(object? sender, EventArgs e)
        {
            int uzunluk = richTextBox1.Text.Trim().Length;
            lblKarakter.Text = $"{uzunluk} / 300 karakter (en az 10)";
            lblKarakter.ForeColor = uzunluk is > 0 and < 10 ? Tema.Uyari : Tema.IkincilMetin;
        }

        private void btnFotografSec_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog dosya = new OpenFileDialog
            {
                Title = "Engel Fotoğrafı Seç",
                Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png"
            };

            if (dosya.ShowDialog(this) != DialogResult.OK)
                return;

            FileInfo bilgi = new FileInfo(dosya.FileName);
            if (bilgi.Length > EngelBildirimServisi.EnBuyukFotografBoyutu)
            {
                Mesaj.Goster(this, "Fotoğraf en fazla 5 MB olabilir.", MesajTuru.Uyari);
                return;
            }

            try
            {
                // Dosya kilitli kalmasın diye görüntünün kopyası kullanılır
                using (Image resim = Image.FromFile(dosya.FileName))
                {
                    Image? eskiResim = picFotograf.Image;
                    picFotograf.Image = new Bitmap(resim);
                    eskiResim?.Dispose();
                }
                secilenFotografYolu = dosya.FileName;
                btnFotografSil.Enabled = true;
            }
            catch (Exception ex) when (ex is OutOfMemoryException || ex is ArgumentException)
            {
                Mesaj.Goster(this, "Seçilen dosya geçerli bir resim değil.", MesajTuru.Uyari);
            }
        }

        private void btnFotografSil_Click(object? sender, EventArgs e)
        {
            FotografiKaldir();
            btnFotografSec.Focus();
        }

        private void FotografiKaldir()
        {
            picFotograf.Image?.Dispose();
            picFotograf.Image = null;
            secilenFotografYolu = null;
            btnFotografSil.Enabled = false;
        }

        private async void btnGonder_Click(object? sender, EventArgs e)
        {
            Mesaj.EtiketiTemizle(lblHata);
            try
            {
                UygulamaServisleri.EngelBildirimleri.BildirimGonder(
                    Oturum.KullaniciGetir(),
                    cmbKonum.SelectedItem as Konum,
                    secilenNokta,
                    cmbEngelTuru.SelectedItem as string,
                    cmbAciliyet.SelectedItem as string,
                    richTextBox1.Text,
                    secilenFotografYolu);
            }
            catch (DogrulamaHatasi ex)
            {
                Mesaj.EtiketeYaz(lblHata, ex.Message, MesajTuru.Hata);
                return;
            }
            catch (IOException ex)
            {
                Mesaj.Goster(this, "Bildirim kaydedilemedi:\n" + ex.Message, MesajTuru.Hata);
                return;
            }

            Mesaj.Goster(this, "Engel bildiriminiz alındı. Yönetici incelemesinden sonra size bildirim gönderilecek.", MesajTuru.Basari);
            await FormuTemizleAsync();
            kenarMenu.BildirimSayisiniGuncelle();
        }

        private async Task FormuTemizleAsync()
        {
            cmbEngelTuru.SelectedIndex = -1;
            cmbAciliyet.SelectedItem = "Normal";
            cmbKonum.SelectedIndex = -1;
            richTextBox1.Clear();
            FotografiKaldir();

            secilenNokta = null;
            lblSecilenNokta.ForeColor = Tema.Uyari;
            lblSecilenNokta.Text = "⚠ Haritaya tıklayarak engelin yerini işaretleyin.";
            await HaritaYardimcisi.CagirAsync(haritaSecim, "secimiTemizle");
            cmbEngelTuru.Focus();
        }

        private void FrmEngelBildir_FormClosed(object? sender, FormClosedEventArgs e)
        {
            picFotograf.Image?.Dispose();
        }
    }
}
