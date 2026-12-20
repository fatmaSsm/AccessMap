using System.Diagnostics;
using System.Globalization;
using AccessMap.Arayuz;
using AccessMap.Core.Harita;
using AccessMap.Core.Models;
using AccessMap.Core.Servisler;

namespace AccessMap
{
    public partial class FrmYoneticiPaneli : TemelForm
    {
        private const string FiltreTumu = "Tümü";
        // Onaylanmış ve hâlâ rotaları etkileyen engeller: giderildi olarak işaretlenecekleri bulmak için
        private const string FiltreAktifEngel = "Aktif engeller";
        private static readonly CultureInfo Turkce = new CultureInfo("tr-TR");

        public FrmYoneticiPaneli()
        {
            InitializeComponent();
            PencereCubugunuHazirla(pnlTitleBar, btnClose, btnMinimize, btnMaximize, label1);
            TabloyuBicimle(dgvBildirimler);
            TabloyuBicimle(dgvKullanicilar);

            cmbDurumFiltre.Items.AddRange(new object[]
            {
                FiltreTumu, EngelBildirimi.DurumBekliyor, EngelBildirimi.DurumOnaylandi, FiltreAktifEngel,
                EngelBildirimi.DurumReddedildi
            });
        }

        private void FrmYoneticiPaneli_Load(object? sender, EventArgs e)
        {
            // Yetki kontrolü: menüde buton gizli olsa bile form doğrudan açılırsa engellenir
            Kullanici? kullanici = Oturum.AktifKullanici;
            if (kullanici == null || !kullanici.BildirimIncelemeYetkisiVarMi())
            {
                Mesaj.Goster(this, "Bu sayfayı yalnızca yetkili yöneticiler görüntüleyebilir.", MesajTuru.Uyari);
                Form hedef = kullanici == null ? new FrmGiris() : new FrmAnaSayfa();
                BeginInvoke(() => Gezinti.Git(this, hedef));
                return;
            }

            lblKullaniciAdi.Text = kullanici.AdSoyad;
            lblKullaniciRol.Text = kullanici.RolAdi;
            toolTip1.SetToolTip(lblKullaniciAdi, kullanici.AdSoyad + " (" + kullanici.Email + ")");

            cmbDurumFiltre.SelectedItem = FiltreTumu; // listeyi de doldurur
        }

        // DataGridView görünümü tema renkleriyle uyumlu hale getirilir
        private void TabloyuBicimle(DataGridView tablo)
        {
            tablo.EnableHeadersVisualStyles = false;
            tablo.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            tablo.ColumnHeadersHeight = LogicalToDeviceUnits(40); // kodla verilen ölçüler DPI'a çevrilir
            tablo.ColumnHeadersDefaultCellStyle.BackColor = Tema.BirincilAcik;
            tablo.ColumnHeadersDefaultCellStyle.ForeColor = Tema.Metin;
            tablo.ColumnHeadersDefaultCellStyle.SelectionBackColor = Tema.BirincilAcik;
            tablo.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            tablo.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            tablo.DefaultCellStyle.ForeColor = Tema.Metin;
            tablo.DefaultCellStyle.SelectionBackColor = Tema.Birincil;
            tablo.DefaultCellStyle.SelectionForeColor = Color.White;
            tablo.DefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            tablo.AlternatingRowsDefaultCellStyle.BackColor = Tema.ArkaPlan;
            tablo.GridColor = Tema.Kenarlik;
            tablo.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            tablo.RowTemplate.Height = LogicalToDeviceUnits(36);
        }

        // ---------- Menü ----------

        private void MenuSec(YuvarlakButon secilen)
        {
            foreach (YuvarlakButon buton in new[] { btnGenelBakis, btnEngelBildirimleri, btnKullanicilar })
                buton.Secili = buton == secilen;
        }

        private void BildirimGorunumu(bool goster)
        {
            dgvBildirimler.Visible = goster;
            dgvKullanicilar.Visible = !goster;
            pnlAraclar.Visible = goster;
            pnlDetay.Visible = goster;
        }

        private void btnGenelBakis_Click(object? sender, EventArgs e)
        {
            MenuSec(btnGenelBakis);
            label3.Text = "Genel Bakış";
            label9.Text = "Kullanıcıların gönderdiği engel bildirimlerini inceleyin ve yönetin.";
            BildirimGorunumu(true);
            cmbDurumFiltre.SelectedItem = FiltreTumu;
            BildirimleriYukle();
        }

        private void btnEngelBildirimleri_Click(object? sender, EventArgs e)
        {
            MenuSec(btnEngelBildirimleri);
            label3.Text = "Bekleyen Bildirimler";
            label9.Text = "Onay veya ret bekleyen engel bildirimleri.";
            BildirimGorunumu(true);
            cmbDurumFiltre.SelectedItem = EngelBildirimi.DurumBekliyor;
            BildirimleriYukle();
        }

        private void btnKullanicilar_Click(object? sender, EventArgs e)
        {
            MenuSec(btnKullanicilar);
            label3.Text = "Kullanıcılar";
            label9.Text = "Sistemde kayıtlı kullanıcılar (salt okunur).";
            BildirimGorunumu(false);
            KullanicilariYukle();
        }

        private void btnHaritayaDon_Click(object? sender, EventArgs e)
        {
            Gezinti.Git(this, new FrmAnaSayfa());
        }

        private void btnCikisYap_Click(object? sender, EventArgs e)
        {
            if (!Mesaj.Onayla(this, "Oturumu kapatmak istediğinize emin misiniz?"))
                return;

            Oturum.Kapat();
            Gezinti.Git(this, new FrmGiris());
        }

        // ---------- Veriler ----------

        private void IstatistikleriGuncelle()
        {
            IReadOnlyList<EngelBildirimi> tumu = UygulamaServisleri.EngelBildirimleri.Listele(null);
            lblToplamBildirim.Text = tumu.Count.ToString();
            lblBekleyenBildirim.Text = tumu.Count(b => b.BekliyorMu).ToString();
            lblOnaylananBildirim.Text = tumu.Count(b => b.Durum == EngelBildirimi.DurumOnaylandi).ToString();
        }

        private void cmbDurumFiltre_SelectedIndexChanged(object? sender, EventArgs e)
        {
            BildirimleriYukle();
        }

        private void BildirimleriYukle()
        {
            int? seciliId = SeciliBildirim()?.Id;
            string? durum = cmbDurumFiltre.SelectedItem as string;
            IReadOnlyList<EngelBildirimi> bildirimler;
            if (durum == FiltreAktifEngel)
            {
                DateTime simdi = DateTime.Now;
                bildirimler = UygulamaServisleri.EngelBildirimleri.Listele(EngelBildirimi.DurumOnaylandi)
                    .Where(b => UygulamaServisleri.EngelBildirimleri.BildirimeAitEngel(b.Id)?.GecerliMi(simdi) == true)
                    .ToList();
            }
            else
            {
                bildirimler = UygulamaServisleri.EngelBildirimleri.Listele(durum == FiltreTumu ? null : durum);
            }

            dgvBildirimler.Rows.Clear();
            foreach (EngelBildirimi b in bildirimler)
            {
                string konum = KampusKonumlari.Bul(b.KonumId)?.KonumAdi ?? "—";
                string bildiren = UygulamaServisleri.Kullanicilar.IdIleBul(b.KullaniciId)?.AdSoyad ?? "Silinmiş kullanıcı";
                int satir = dgvBildirimler.Rows.Add(b.Id, b.EngelTuru, konum, b.Aciliyet, bildiren,
                    b.BildirimTarihi.ToString("dd.MM.yy HH:mm", Turkce),
                    UygulamaServisleri.EngelBildirimleri.DurumMetni(b));
                dgvBildirimler.Rows[satir].Tag = b;
                if (b.Id == seciliId)
                    dgvBildirimler.Rows[satir].Selected = true;
            }

            if (seciliId == null)
                dgvBildirimler.ClearSelection();

            IstatistikleriGuncelle();
            DetayiGuncelle();
        }

        private void KullanicilariYukle()
        {
            dgvKullanicilar.Rows.Clear();
            try
            {
                foreach (Kullanici k in UygulamaServisleri.Kullanicilar.TumKullanicilar(Oturum.KullaniciGetir()))
                {
                    // RolAdi polimorfik: Yonetici nesneleri için "Yönetici" döner
                    dgvKullanicilar.Rows.Add(k.Id, k.AdSoyad, k.Email, k.RolAdi,
                        k.KayitTarihi.ToString("dd.MM.yyyy", Turkce));
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                Mesaj.Goster(this, ex.Message, MesajTuru.Hata);
            }
        }

        private EngelBildirimi? SeciliBildirim()
        {
            return dgvBildirimler.SelectedRows.Count > 0
                ? dgvBildirimler.SelectedRows[0].Tag as EngelBildirimi
                : null;
        }

        private void dgvBildirimler_SelectionChanged(object? sender, EventArgs e)
        {
            DetayiGuncelle();
        }

        // Butonlar seçili bildirimin durumuna göre etkinleştirilir
        private void DetayiGuncelle()
        {
            EngelBildirimi? b = SeciliBildirim();
            btnOnayla.Enabled = b?.BekliyorMu == true;
            btnReddet.Enabled = b?.BekliyorMu == true;
            Engel? engel = b == null ? null : UygulamaServisleri.EngelBildirimleri.BildirimeAitEngel(b.Id);
            btnGiderildi.Enabled = engel?.GecerliMi(DateTime.Now) == true;
            btnFotografAc.Enabled = b != null && !string.IsNullOrEmpty(b.FotografYolu) && File.Exists(b.FotografYolu);

            if (b == null)
            {
                lblDetay.Text = "Ayrıntıları görmek için tablodan bir bildirim seçin.";
                return;
            }

            string foto = string.IsNullOrEmpty(b.FotografYolu) ? "Fotoğraf yok" : "Fotoğraf var";
            string sure = engel == null ? ""
                : engel.BitisTarihi == null ? " · Süresiz engel"
                : $" · Bitiş: {engel.BitisTarihi.Value.ToString("dd.MM.yyyy HH:mm", Turkce)}";
            lblDetay.Text = $"#{b.Id} · {b.EngelTuru} · {b.Aciliyet} aciliyet · {foto}{sure}\n" +
                            $"Açıklama: {b.Aciklama}\n" +
                            $"Konum: {b.Enlem.ToString("0.00000", CultureInfo.InvariantCulture)}, " +
                            $"{b.Boylam.ToString("0.00000", CultureInfo.InvariantCulture)}";
            toolTip1.SetToolTip(lblDetay, b.Aciklama);
        }

        // ---------- İşlemler ----------

        private void btnOnayla_Click(object? sender, EventArgs e) => Incele(true);

        private void btnReddet_Click(object? sender, EventArgs e)
        {
            if (Mesaj.Onayla(this, "Seçili bildirimi reddetmek istediğinize emin misiniz?"))
                Incele(false);
        }

        private void Incele(bool onayla)
        {
            EngelBildirimi? b = SeciliBildirim();
            if (b == null) return;

            TimeSpan? sure = null;
            if (onayla)
            {
                string konum = KampusKonumlari.Bul(b.KonumId)?.KonumAdi ?? "Kampüs";
                if (!EngelSuresiPenceresi.Sor(this, $"#{b.Id} · {b.EngelTuru} · {konum}", out sure))
                    return;
            }

            string basari = !onayla ? "Bildirim reddedildi."
                : sure == null ? "Bildirim onaylandı. Engel haritaya ve rota hesabına eklendi (süresiz)."
                : $"Bildirim onaylandı. Engel {(DateTime.Now + sure.Value).ToString("dd.MM.yyyy HH:mm", Turkce)} tarihine kadar rotalarda dikkate alınacak.";
            IslemYap(() => UygulamaServisleri.EngelBildirimleri.Incele(Oturum.KullaniciGetir(), b.Id, onayla, sure), basari);
        }

        private void btnGiderildi_Click(object? sender, EventArgs e)
        {
            EngelBildirimi? b = SeciliBildirim();
            if (b == null) return;
            if (!Mesaj.Onayla(this, "Bu engelin giderildiğini onaylıyor musunuz? Engel rotalardan kaldırılacak."))
                return;

            IslemYap(() => UygulamaServisleri.EngelBildirimleri.EngelGiderildi(Oturum.KullaniciGetir(), b.Id),
                     "Engel giderildi olarak işaretlendi.");
        }

        private void IslemYap(Action islem, string basariMesaji)
        {
            try
            {
                islem();
            }
            catch (Exception ex) when (ex is DogrulamaHatasi || ex is UnauthorizedAccessException || ex is IOException)
            {
                Mesaj.Goster(this, ex.Message, MesajTuru.Hata);
                return;
            }

            BildirimleriYukle();
            Mesaj.Goster(this, basariMesaji, MesajTuru.Basari);
        }

        private void btnFotografAc_Click(object? sender, EventArgs e)
        {
            EngelBildirimi? b = SeciliBildirim();
            if (b == null || !File.Exists(b.FotografYolu))
            {
                Mesaj.Goster(this, "Fotoğraf dosyası bulunamadı.", MesajTuru.Uyari);
                return;
            }

            try
            {
                Process.Start(new ProcessStartInfo(b.FotografYolu) { UseShellExecute = true });
            }
            catch (Exception ex) when (ex is System.ComponentModel.Win32Exception || ex is InvalidOperationException)
            {
                Mesaj.Goster(this, "Fotoğraf açılamadı: " + ex.Message, MesajTuru.Hata);
            }
        }
    }
}
