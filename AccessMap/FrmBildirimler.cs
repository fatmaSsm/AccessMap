using System.Globalization;
using AccessMap.Arayuz;
using AccessMap.Core.Models;
using AccessMap.Core.Servisler;

namespace AccessMap
{
    public partial class FrmBildirimler : TemelForm
    {
        private static readonly CultureInfo Turkce = new CultureInfo("tr-TR");

        private bool sadeceOkunmamis;
        private string? turFiltresi;

        public FrmBildirimler()
        {
            InitializeComponent();
            PencereCubugunuHazirla(pnlTitleBar, btnClose, btnMinimize, btnMaximize, label1);
        }

        private void FrmBildirimler_Load(object? sender, EventArgs e)
        {
            ListeyiYenile();
        }

        private void btnTumu_Click(object? sender, EventArgs e) => FiltreSec(btnTumu, false, null);
        private void btnOkunmadi_Click(object? sender, EventArgs e) => FiltreSec(btnOkunmadi, true, null);
        private void btnRota_Click(object? sender, EventArgs e) => FiltreSec(btnRota, false, Bildirim.TurRota);
        private void btnEngel_Click(object? sender, EventArgs e) => FiltreSec(btnEngel, false, Bildirim.TurEngel);

        private void FiltreSec(YuvarlakButon secilen, bool okunmamis, string? tur)
        {
            sadeceOkunmamis = okunmamis;
            turFiltresi = tur;

            foreach (YuvarlakButon buton in new[] { btnTumu, btnOkunmadi, btnRota, btnEngel })
            {
                buton.Secili = buton == secilen;
                buton.AccessibleDescription = buton.Secili ? "Seçili filtre" : "";
            }
            ListeyiYenile();
        }

        private void btnTumunuOkundu_Click(object? sender, EventArgs e)
        {
            UygulamaServisleri.Bildirimler.TumunuOkunduIsaretle(Oturum.KullaniciGetir().Id);
            ListeyiYenile();
        }

        private void ListeyiYenile()
        {
            Kullanici kullanici = Oturum.KullaniciGetir();
            IReadOnlyList<Bildirim> bildirimler =
                UygulamaServisleri.Bildirimler.KullaniciBildirimleri(kullanici.Id, sadeceOkunmamis, turFiltresi);

            flpBildirimler.SuspendLayout();
            while (flpBildirimler.Controls.Count > 0)
                flpBildirimler.Controls[0].Dispose(); // Dispose kontrolü listeden de çıkarır

            foreach (Bildirim bildirim in bildirimler)
                flpBildirimler.Controls.Add(KartOlustur(bildirim));
            flpBildirimler.ResumeLayout();

            lblBosDurum.Visible = bildirimler.Count == 0;
            if (lblBosDurum.Visible)
                lblBosDurum.BringToFront();

            btnTumunuOkundu.Enabled = UygulamaServisleri.Bildirimler.OkunmamisSayisi(kullanici.Id) > 0;
            kenarMenu.BildirimSayisiniGuncelle();
        }

        // Her bildirim için bir kart oluşturulur. Liste içeriği veriye bağlı olduğu için kod ile oluşturulur.
        private KartPanel KartOlustur(Bildirim bildirim)
        {
            int genislik = KartGenisligi();
            KartPanel kart = new KartPanel
            {
                Size = new Size(genislik, D(86)),
                Margin = new Padding(0, 0, 0, D(10)),
                Padding = new Padding(0),
                AccessibleRole = AccessibleRole.ListItem,
                AccessibleName = $"{bildirim.Baslik}. {bildirim.Mesaj}. {TarihMetni(bildirim.Tarih)}" +
                                 (bildirim.OkunduMu ? "" : ". Okunmadı"),
                KenarRengi = bildirim.OkunduMu ? Tema.Kenarlik : Tema.KenarlikKoyu
            };

            KartPanel ikonZemini = new KartPanel
            {
                Location = new Point(D(18), D(22)),
                Size = new Size(D(42), D(42)),
                KoseYaricapi = D(21),
                BackColor = Tema.BirincilAcik,
                KenarRengi = Color.Transparent,
                Padding = new Padding(0)
            };
            ikonZemini.Controls.Add(new Label
            {
                Dock = DockStyle.Fill,
                Text = bildirim.BildirimTuru switch
                {
                    Bildirim.TurEngel => "",
                    Bildirim.TurRota => "",
                    _ => ""
                },
                Font = new Font(Tema.IkonFontuAdi, 13F),
                ForeColor = Tema.Birincil,
                TextAlign = ContentAlignment.MiddleCenter
            });

            Label baslik = new Label
            {
                AutoSize = true,
                Location = new Point(D(76), D(12)),
                Text = bildirim.Baslik,
                Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold),
                ForeColor = Tema.Metin
            };

            Label mesaj = new Label
            {
                AutoEllipsis = true,
                Location = new Point(D(76), D(36)),
                Size = new Size(genislik - D(270), D(22)),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Text = bildirim.Mesaj,
                ForeColor = Tema.Metin
            };

            Label tarih = new Label
            {
                AutoSize = true,
                Location = new Point(D(76), D(60)),
                Text = TarihMetni(bildirim.Tarih),
                Font = new Font("Segoe UI", 8.25F),
                ForeColor = Tema.IkincilMetin
            };

            toolTip1.SetToolTip(mesaj, bildirim.Mesaj); // kısaltılan uzun mesajın tamamı

            kart.Controls.Add(ikonZemini);
            kart.Controls.Add(baslik);
            kart.Controls.Add(mesaj);
            kart.Controls.Add(tarih);

            if (!bildirim.OkunduMu)
            {
                // "Yeni" durumu yalnızca renkle değil, metinle de gösterilir
                Label yeni = new Label
                {
                    AutoSize = true,
                    Text = "● Yeni",
                    Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold),
                    ForeColor = Tema.Birincil
                };
                kart.Controls.Add(yeni);
                baslik.SizeChanged += (s, e) => yeni.Location = new Point(baslik.Right + D(8), D(16));
                yeni.Location = new Point(baslik.Right + D(8), D(16));

                YuvarlakButon okundu = new YuvarlakButon
                {
                    Stil = ButonStili.Baglanti,
                    Text = "Okundu işaretle",
                    Ikon = "",
                    Size = new Size(D(170), D(34)),
                    Location = new Point(genislik - D(186), D(26)),
                    Anchor = AnchorStyles.Top | AnchorStyles.Right,
                    AccessibleName = "Okundu işaretle: " + bildirim.Baslik
                };
                okundu.Click += (s, e) =>
                {
                    UygulamaServisleri.Bildirimler.OkunduIsaretle(bildirim);
                    BeginInvoke(ListeyiYenile); // olay bitince liste yeniden çizilir
                };
                kart.Controls.Add(okundu);
            }

            return kart;
        }

        private int KartGenisligi()
        {
            return Math.Max(D(400), flpBildirimler.ClientSize.Width - SystemInformation.GetVerticalScrollBarWidthForDpi(DeviceDpi) - D(4));
        }

        private void flpBildirimler_Resize(object? sender, EventArgs e)
        {
            int genislik = KartGenisligi();
            foreach (Control kart in flpBildirimler.Controls)
                kart.Width = genislik;
        }

        // Kodla oluşturulan kontroller otomatik ölçeklenmez; 96 DPI'a göre verilen ölçü ekran DPI'ına çevrilir.
        private int D(int deger) => LogicalToDeviceUnits(deger);

        private static string TarihMetni(DateTime tarih)
        {
            if (tarih.Date == DateTime.Today)
                return "Bugün · " + tarih.ToString("HH:mm", Turkce);
            if (tarih.Date == DateTime.Today.AddDays(-1))
                return "Dün · " + tarih.ToString("HH:mm", Turkce);
            return tarih.ToString("d MMMM yyyy · HH:mm", Turkce);
        }
    }
}
