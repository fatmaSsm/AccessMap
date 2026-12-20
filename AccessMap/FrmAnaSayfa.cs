using System.Text.Json;
using AccessMap.Arayuz;
using AccessMap.Core.Harita;
using AccessMap.Core.Models;
using AccessMap.Core.RotaYontemleri;
using AccessMap.Core.Servisler;
using Microsoft.Web.WebView2.Core;

namespace AccessMap
{
    public partial class FrmAnaSayfa : TemelForm
    {
        // ComboBox'a rota yöntemi nesnelerinin kendisi eklenir.
        // Seçilen nesne IRotaYontemi olarak kullanılır; hangi sınıf olduğunu bilmeye gerek yoktur.
        private readonly List<IRotaYontemi> rotaYontemleri = new List<IRotaYontemi>
        {
            new EnKisaRotaYontemi(),
            new EngelsizRotaYontemi(),
            new AracYolundanUzakRotaYontemi(),
            new KayitliYolRotaYontemi()
        };

        private bool haritaHazir;
        private Rota? sonRota;
        private Konum? sonBaslangic;
        private Konum? sonHedef;

        public FrmAnaSayfa()
        {
            InitializeComponent();
            PencereCubugunuHazirla(pnlTitleBar, btnClose, btnMinimize, btnMaximize, label1);

            lblAramaIkonu.Font = new Font(Tema.IkonFontuAdi, 12F);

            KonumlariYukle();
            RotaYontemleriniYukle();
        }

        private void KonumlariYukle()
        {
            Konum[] konumlar = KampusKonumlari.Tumu.ToArray();
            cmbBaslangic.Items.Clear();
            cmbHedef.Items.Clear();
            cmbBaslangic.Items.AddRange(konumlar);
            cmbHedef.Items.AddRange(konumlar);

            // Varsayılan konumlar
            cmbBaslangic.SelectedItem = KampusKonumlari.Bul(1);  // Teknoloji Fakültesi
            cmbHedef.SelectedItem = KampusKonumlari.Bul(22);     // Kütüphane
        }

        private void RotaYontemleriniYukle()
        {
            cmbRotaTercihi.Items.Clear();
            foreach (IRotaYontemi yontem in rotaYontemleri)
                cmbRotaTercihi.Items.Add(yontem); // listede ToString() (yani Ad) görünür

            // Profilde "merdivenli rotalardan kaçın" seçiliyse varsayılan Engelsiz Rota (En Kısa) olur
            bool merdivensiz = Oturum.AktifKullanici?.MerdivensizRota == true;
            cmbRotaTercihi.SelectedIndex = merdivensiz ? 1 : 0;
            cmbRotaTercihi.DropDownWidth = Math.Max(cmbRotaTercihi.Width, LogicalToDeviceUnits(300));
        }

        private void cmbRotaTercihi_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbRotaTercihi.SelectedItem is IRotaYontemi yontem)
            {
                // Polimorfizm: her yöntem kendi açıklamasını döndürür
                lblYontemAciklama.Text = yontem.AciklamaGetir();
            }
        }

        private async void FrmAnaSayfa_Shown(object? sender, EventArgs e)
        {
            cmbBaslangic.Focus();
            try
            {
                harita.WebMessageReceived += Harita_WebMessageReceived;
                await HaritaYardimcisi.BaslatAsync(harita);
            }
            catch (WebView2RuntimeNotFoundException)
            {
                HaritaDurumuGoster("Haritayı göstermek için Microsoft Edge WebView2 Runtime gereklidir.\n" +
                                   "Rota hesaplama ve özet bilgileri haritasız da çalışır.");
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

        private async void Harita_WebMessageReceived(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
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
                        await HaritaYardimcisi.KonumlariGonderAsync(harita);
                        await HaritaYardimcisi.EngelleriGonderAsync(harita, UygulamaServisleri.EngelBildirimleri.AktifEngeller());
                        if (sonRota != null && sonBaslangic != null && sonHedef != null)
                            await HaritaYardimcisi.RotaCizAsync(harita, sonRota, sonBaslangic, sonHedef);
                        break;

                    case "konumTiklandi":
                        Konum? konum = KampusKonumlari.Bul(mesaj.GetProperty("id").GetInt32());
                        if (konum != null)
                        {
                            cmbHedef.SelectedItem = konum;
                            Mesaj.EtiketeYaz(lblDurum, $"Hedef olarak \"{konum.KonumAdi}\" seçildi.", MesajTuru.Bilgi);
                        }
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

        private void txtArama_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                KonumAra();
            }
        }

        private void btnAra_Click(object? sender, EventArgs e)
        {
            KonumAra();
        }

        private async void KonumAra()
        {
            string aranan = txtArama.Text.Trim();
            if (aranan.Length == 0)
            {
                Mesaj.EtiketeYaz(lblDurum, "Aramak için bir konum adı yazın.", MesajTuru.Uyari);
                txtArama.Focus();
                return;
            }

            List<Konum> sonuclar = KampusKonumlari.Ara(aranan);
            if (sonuclar.Count == 0)
            {
                Mesaj.EtiketeYaz(lblDurum, $"\"{aranan}\" ile eşleşen bir kampüs konumu bulunamadı.", MesajTuru.Uyari);
                return;
            }

            Konum bulunan = sonuclar[0];
            cmbHedef.SelectedItem = bulunan;
            string ek = sonuclar.Count > 1 ? $" ({sonuclar.Count} sonuçtan ilki)" : "";
            Mesaj.EtiketeYaz(lblDurum, $"\"{bulunan.KonumAdi}\" hedef olarak seçildi{ek}.", MesajTuru.Bilgi);

            if (haritaHazir)
                await HaritaYardimcisi.CagirAsync(harita, "konumaOdaklan", bulunan.Id);
        }

        private async void btnRotaOlustur_Click(object? sender, EventArgs e)
        {
            // Girdi kontrolleri
            if (cmbBaslangic.SelectedItem is not Konum baslangic)
            {
                Mesaj.EtiketeYaz(lblDurum, "Lütfen bir başlangıç noktası seçin.", MesajTuru.Uyari);
                cmbBaslangic.Focus();
                return;
            }
            if (cmbHedef.SelectedItem is not Konum hedef)
            {
                Mesaj.EtiketeYaz(lblDurum, "Lütfen bir hedef noktası seçin.", MesajTuru.Uyari);
                cmbHedef.Focus();
                return;
            }
            if (baslangic.Id == hedef.Id)
            {
                Mesaj.EtiketeYaz(lblDurum, "Başlangıç ve hedef aynı olamaz. Lütfen farklı bir hedef seçin.", MesajTuru.Uyari);
                cmbHedef.Focus();
                return;
            }
            if (cmbRotaTercihi.SelectedItem is not IRotaYontemi yontem)
            {
                Mesaj.EtiketeYaz(lblDurum, "Lütfen bir rota tercihi seçin.", MesajTuru.Uyari);
                cmbRotaTercihi.Focus();
                return;
            }

            Rota? rota;
            try
            {
                Cursor = Cursors.WaitCursor;

                // Polimorfizm: seçilen nesne EnKisaRotaYontemi de olsa EngelsizRotaYontemi de olsa
                // aynı satır çalışır; hangi yolların kullanılacağına alt sınıf karar verir.
                rota = yontem.RotaOlustur(UygulamaServisleri.YolAgi, baslangic, hedef,
                                          UygulamaServisleri.EngelBildirimleri.AktifEngeller());
            }
            catch (Exception ex)
            {
                Mesaj.Goster(this, "Rota hesaplanırken bir hata oluştu:\n" + ex.Message, MesajTuru.Hata);
                return;
            }
            finally
            {
                Cursor = Cursors.Default;
            }

            if (rota == null)
            {
                await RotayiTemizleAsync();
                // Hangi açıklamanın gösterileceğine yöntemin kendisi karar verir (polimorfizm)
                Mesaj.EtiketeYaz(lblDurum, yontem.BulunamadiMesajiGetir(), MesajTuru.Uyari);
                return;
            }

            sonRota = rota;
            sonBaslangic = baslangic;
            sonHedef = hedef;
            RotaOzetiniGoster(rota, yontem, baslangic, hedef);

            if (haritaHazir)
                await HaritaYardimcisi.RotaCizAsync(harita, rota, baslangic, hedef);

            RotaGecmisineEkle(rota, yontem, baslangic, hedef);
        }

        private void RotaOzetiniGoster(Rota rota, IRotaYontemi yontem, Konum baslangic, Konum hedef)
        {
            Mesaj.EtiketeYaz(lblDurum, $"{baslangic.KonumAdi} → {hedef.KonumAdi} ({yontem.Ad})", MesajTuru.Basari);

            lblMesafe.Text = "Mesafe: " + MesafeMetni(rota.MesafeMetre);
            lblSure.Text = $"Tahmini süre: {Math.Max(1, Math.Ceiling(rota.TahminiSureDakika)):0} dk";
            toolTip1.SetToolTip(lblSure, $"Ortalama {yontem.YurumeHiziMetreDakika:0} m/dk hız varsayımıyla hesaplanmıştır.");

            lblErisilebilirlik.Text = (rota.MerdivenIceriyorMu ? "⚠ Merdiven: Var" : "✓ Merdiven: Yok") +
                                      $"\nMerdivensiz ve kaplamalı yol oranı: %{rota.ErisilebilirlikPuani:0}";

            List<string> uyarilar = new List<string>(rota.Uyarilar) { yontem.UyariGetir() };
            uyarilar.Add("Kesikli çizgiler bina merkezi ile en yakın yol arasındaki yaklaşık bağlantıdır.");
            lblUyarilar.Text = string.Join("\n", uyarilar.Select(u => "• " + u));

            btnRotaTemizle.Enabled = true;

            // Küçük pencerelerde özet bölümü aşağıda kalabilir; görünür alana kaydırılır
            flpRota.ScrollControlIntoView(lblIpucu);
        }

        private void RotaGecmisineEkle(Rota rota, IRotaYontemi yontem, Konum baslangic, Konum hedef)
        {
            Kullanici? kullanici = Oturum.AktifKullanici;
            if (kullanici == null) return;

            try
            {
                UygulamaServisleri.Bildirimler.Olustur(kullanici.Id, "Rota oluşturuldu",
                    $"{baslangic.KonumAdi} → {hedef.KonumAdi} · {yontem.Ad} · {MesafeMetni(rota.MesafeMetre)}",
                    Bildirim.TurRota, okunmusOlarak: true);
            }
            catch (IOException)
            {
                // Geçmiş kaydı yazılamazsa rota yine de gösterilir
            }
        }

        private async void btnRotaTemizle_Click(object? sender, EventArgs e)
        {
            await RotayiTemizleAsync();
            Mesaj.EtiketeYaz(lblDurum, "Rota temizlendi.", MesajTuru.Bilgi);
            btnRotaOlustur.Focus();
        }

        private async Task RotayiTemizleAsync()
        {
            sonRota = null;
            sonBaslangic = null;
            sonHedef = null;
            lblMesafe.Text = "Mesafe: —";
            lblSure.Text = "Tahmini süre: —";
            lblErisilebilirlik.Text = "Merdiven: —";
            lblUyarilar.Text = "";
            btnRotaTemizle.Enabled = false;

            if (haritaHazir)
                await HaritaYardimcisi.CagirAsync(harita, "rotaTemizle");
        }

        private static string MesafeMetni(double metre)
        {
            return metre >= 1000 ? $"{metre / 1000:0.0} km" : $"{metre:0} m";
        }
    }
}
