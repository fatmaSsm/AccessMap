namespace AccessMap
{
    partial class FrmYoneticiPaneli
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmYoneticiPaneli));
            pnlTitleBar = new Panel();
            label1 = new Label();
            btnMinimize = new Arayuz.YuvarlakButon();
            btnMaximize = new Arayuz.YuvarlakButon();
            btnClose = new Arayuz.YuvarlakButon();
            pnlBaslikCizgisi = new Panel();
            panel1 = new Panel();
            flpMenu = new FlowLayoutPanel();
            label2 = new Label();
            btnGenelBakis = new Arayuz.YuvarlakButon();
            btnEngelBildirimleri = new Arayuz.YuvarlakButon();
            btnKullanicilar = new Arayuz.YuvarlakButon();
            btnHaritayaDon = new Arayuz.YuvarlakButon();
            pnlMarka = new Panel();
            pictureBox2 = new PictureBox();
            pnlKullanici = new Panel();
            lblKullaniciRol = new Label();
            lblKullaniciAdi = new Label();
            pnlAyrac = new Panel();
            btnCikisYap = new Arayuz.YuvarlakButon();
            pnlSagCizgi = new Panel();
            pnlIcerik = new Panel();
            panel5 = new Arayuz.KartPanel();
            dgvBildirimler = new DataGridView();
            BildirimId = new DataGridViewTextBoxColumn();
            EngelTuru = new DataGridViewTextBoxColumn();
            Konum = new DataGridViewTextBoxColumn();
            Aciliyet = new DataGridViewTextBoxColumn();
            Bildiren = new DataGridViewTextBoxColumn();
            Tarih = new DataGridViewTextBoxColumn();
            Durum = new DataGridViewTextBoxColumn();
            dgvKullanicilar = new DataGridView();
            KullaniciId = new DataGridViewTextBoxColumn();
            AdSoyad = new DataGridViewTextBoxColumn();
            Eposta = new DataGridViewTextBoxColumn();
            Rol = new DataGridViewTextBoxColumn();
            KayitTarihi = new DataGridViewTextBoxColumn();
            pnlDetay = new Arayuz.KartPanel();
            lblDetay = new Label();
            btnFotografAc = new Arayuz.YuvarlakButon();
            pnlAraclar = new Panel();
            label10 = new Label();
            cmbDurumFiltre = new ComboBox();
            btnOnayla = new Arayuz.YuvarlakButon();
            btnReddet = new Arayuz.YuvarlakButon();
            btnGiderildi = new Arayuz.YuvarlakButon();
            tlpIstatistik = new TableLayoutPanel();
            panel2 = new Arayuz.KartPanel();
            lblToplamBildirim = new Label();
            label4 = new Label();
            panel3 = new Arayuz.KartPanel();
            lblBekleyenBildirim = new Label();
            label5 = new Label();
            panel4 = new Arayuz.KartPanel();
            lblOnaylananBildirim = new Label();
            label6 = new Label();
            pnlUst = new Panel();
            label3 = new Label();
            label9 = new Label();
            toolTip1 = new ToolTip(components);
            pnlTitleBar.SuspendLayout();
            panel1.SuspendLayout();
            flpMenu.SuspendLayout();
            pnlMarka.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            pnlKullanici.SuspendLayout();
            pnlIcerik.SuspendLayout();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBildirimler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvKullanicilar).BeginInit();
            pnlDetay.SuspendLayout();
            pnlAraclar.SuspendLayout();
            tlpIstatistik.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            pnlUst.SuspendLayout();
            SuspendLayout();
            //
            // pnlTitleBar
            //
            pnlTitleBar.BackColor = Color.White;
            pnlTitleBar.Controls.Add(label1);
            pnlTitleBar.Controls.Add(btnMinimize);
            pnlTitleBar.Controls.Add(btnMaximize);
            pnlTitleBar.Controls.Add(btnClose);
            pnlTitleBar.Controls.Add(pnlBaslikCizgisi);
            pnlTitleBar.Dock = DockStyle.Top;
            pnlTitleBar.Location = new Point(5, 5);
            pnlTitleBar.Name = "pnlTitleBar";
            pnlTitleBar.Size = new Size(1150, 44);
            pnlTitleBar.TabIndex = 0;
            //
            // label1
            //
            label1.Dock = DockStyle.Left;
            label1.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(90, 47, 194);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Padding = new Padding(16, 0, 0, 0);
            label1.Size = new Size(320, 43);
            label1.TabIndex = 0;
            label1.Text = "AccessMap · Yönetici Paneli";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            //
            // btnMinimize
            //
            btnMinimize.AccessibleName = "Küçült";
            btnMinimize.Dock = DockStyle.Right;
            btnMinimize.Ikon = "";
            btnMinimize.Location = new Point(1012, 0);
            btnMinimize.Name = "btnMinimize";
            btnMinimize.Size = new Size(46, 43);
            btnMinimize.Stil = Arayuz.ButonStili.Pencere;
            btnMinimize.TabIndex = 1;
            btnMinimize.TabStop = false;
            toolTip1.SetToolTip(btnMinimize, "Küçült");
            //
            // btnMaximize
            //
            btnMaximize.AccessibleName = "Ekranı kapla";
            btnMaximize.Dock = DockStyle.Right;
            btnMaximize.Ikon = "";
            btnMaximize.Location = new Point(1058, 0);
            btnMaximize.Name = "btnMaximize";
            btnMaximize.Size = new Size(46, 43);
            btnMaximize.Stil = Arayuz.ButonStili.Pencere;
            btnMaximize.TabIndex = 2;
            btnMaximize.TabStop = false;
            toolTip1.SetToolTip(btnMaximize, "Ekranı kapla / önceki boyut");
            //
            // btnClose
            //
            btnClose.AccessibleName = "Kapat";
            btnClose.Dock = DockStyle.Right;
            btnClose.Ikon = "";
            btnClose.Location = new Point(1104, 0);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(46, 43);
            btnClose.Stil = Arayuz.ButonStili.PencereKapat;
            btnClose.TabIndex = 3;
            btnClose.TabStop = false;
            toolTip1.SetToolTip(btnClose, "Kapat");
            //
            // pnlBaslikCizgisi
            //
            pnlBaslikCizgisi.BackColor = Color.FromArgb(227, 221, 242);
            pnlBaslikCizgisi.Dock = DockStyle.Bottom;
            pnlBaslikCizgisi.Location = new Point(0, 43);
            pnlBaslikCizgisi.Name = "pnlBaslikCizgisi";
            pnlBaslikCizgisi.Size = new Size(1150, 1);
            pnlBaslikCizgisi.TabIndex = 4;
            //
            // panel1
            //
            panel1.BackColor = Color.White;
            panel1.Controls.Add(flpMenu);
            panel1.Controls.Add(pnlMarka);
            panel1.Controls.Add(pnlKullanici);
            panel1.Controls.Add(pnlSagCizgi);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(5, 49);
            panel1.Name = "panel1";
            panel1.Size = new Size(230, 646);
            panel1.TabIndex = 1;
            //
            // flpMenu
            //
            flpMenu.Controls.Add(label2);
            flpMenu.Controls.Add(btnGenelBakis);
            flpMenu.Controls.Add(btnEngelBildirimleri);
            flpMenu.Controls.Add(btnKullanicilar);
            flpMenu.Controls.Add(btnHaritayaDon);
            flpMenu.Dock = DockStyle.Fill;
            flpMenu.FlowDirection = FlowDirection.TopDown;
            flpMenu.Location = new Point(0, 112);
            flpMenu.Name = "flpMenu";
            flpMenu.Padding = new Padding(12, 4, 0, 0);
            flpMenu.Size = new Size(229, 414);
            flpMenu.TabIndex = 0;
            flpMenu.WrapContents = false;
            //
            // label2
            //
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(94, 88, 115);
            label2.Location = new Point(16, 4);
            label2.Margin = new Padding(4, 0, 0, 6);
            label2.Name = "label2";
            label2.Size = new Size(64, 13);
            label2.TabIndex = 0;
            label2.Text = "YÖNETİCİ";
            //
            // btnGenelBakis
            //
            btnGenelBakis.Ikon = "";
            btnGenelBakis.Location = new Point(12, 23);
            btnGenelBakis.Margin = new Padding(0, 0, 0, 4);
            btnGenelBakis.Name = "btnGenelBakis";
            btnGenelBakis.Secili = true;
            btnGenelBakis.Size = new Size(205, 44);
            btnGenelBakis.Stil = Arayuz.ButonStili.Menu;
            btnGenelBakis.TabIndex = 1;
            btnGenelBakis.Text = "Genel Bakış";
            btnGenelBakis.Click += btnGenelBakis_Click;
            //
            // btnEngelBildirimleri
            //
            btnEngelBildirimleri.Ikon = "";
            btnEngelBildirimleri.Location = new Point(12, 71);
            btnEngelBildirimleri.Margin = new Padding(0, 0, 0, 4);
            btnEngelBildirimleri.AccessibleName = "Bekleyen engel bildirimleri";
            btnEngelBildirimleri.Name = "btnEngelBildirimleri";
            btnEngelBildirimleri.Size = new Size(205, 44);
            btnEngelBildirimleri.Stil = Arayuz.ButonStili.Menu;
            btnEngelBildirimleri.TabIndex = 2;
            toolTip1.SetToolTip(btnEngelBildirimleri, "İnceleme bekleyen engel bildirimleri");
            btnEngelBildirimleri.Text = "Bekleyenler";
            btnEngelBildirimleri.Click += btnEngelBildirimleri_Click;
            //
            // btnKullanicilar
            //
            btnKullanicilar.Ikon = "";
            btnKullanicilar.Location = new Point(12, 119);
            btnKullanicilar.Margin = new Padding(0, 0, 0, 4);
            btnKullanicilar.Name = "btnKullanicilar";
            btnKullanicilar.Size = new Size(205, 44);
            btnKullanicilar.Stil = Arayuz.ButonStili.Menu;
            btnKullanicilar.TabIndex = 3;
            btnKullanicilar.Text = "Kullanıcılar";
            btnKullanicilar.Click += btnKullanicilar_Click;
            //
            // btnHaritayaDon
            //
            btnHaritayaDon.Ikon = "";
            btnHaritayaDon.Location = new Point(12, 167);
            btnHaritayaDon.Margin = new Padding(0, 0, 0, 4);
            btnHaritayaDon.Name = "btnHaritayaDon";
            btnHaritayaDon.Size = new Size(205, 44);
            btnHaritayaDon.Stil = Arayuz.ButonStili.Menu;
            btnHaritayaDon.TabIndex = 4;
            btnHaritayaDon.Text = "Haritaya Dön";
            toolTip1.SetToolTip(btnHaritayaDon, "Kullanıcı ekranındaki kampüs haritasına dön");
            btnHaritayaDon.Click += btnHaritayaDon_Click;
            //
            // pnlMarka
            //
            pnlMarka.Controls.Add(pictureBox2);
            pnlMarka.Dock = DockStyle.Top;
            pnlMarka.Location = new Point(0, 0);
            pnlMarka.Name = "pnlMarka";
            pnlMarka.Padding = new Padding(20, 16, 20, 8);
            pnlMarka.Size = new Size(229, 112);
            pnlMarka.TabIndex = 1;
            //
            // pictureBox2
            //
            pictureBox2.AccessibleName = "AccessMap logosu";
            pictureBox2.Dock = DockStyle.Fill;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(20, 16);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(189, 88);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 0;
            pictureBox2.TabStop = false;
            //
            // pnlKullanici
            //
            pnlKullanici.Controls.Add(lblKullaniciRol);
            pnlKullanici.Controls.Add(lblKullaniciAdi);
            pnlKullanici.Controls.Add(pnlAyrac);
            pnlKullanici.Controls.Add(btnCikisYap);
            pnlKullanici.Dock = DockStyle.Bottom;
            pnlKullanici.Location = new Point(0, 526);
            pnlKullanici.Name = "pnlKullanici";
            pnlKullanici.Size = new Size(229, 120);
            pnlKullanici.TabIndex = 2;
            //
            // lblKullaniciRol
            //
            lblKullaniciRol.AutoEllipsis = true;
            lblKullaniciRol.Font = new Font("Segoe UI", 8.25F);
            lblKullaniciRol.ForeColor = Color.FromArgb(94, 88, 115);
            lblKullaniciRol.Location = new Point(18, 36);
            lblKullaniciRol.Name = "lblKullaniciRol";
            lblKullaniciRol.Size = new Size(199, 22);
            lblKullaniciRol.TabIndex = 1;
            lblKullaniciRol.Text = "Yönetici";
            //
            // lblKullaniciAdi
            //
            lblKullaniciAdi.AutoEllipsis = true;
            lblKullaniciAdi.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lblKullaniciAdi.ForeColor = Color.FromArgb(30, 26, 46);
            lblKullaniciAdi.Location = new Point(18, 10);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.Size = new Size(199, 24);
            lblKullaniciAdi.TabIndex = 0;
            lblKullaniciAdi.Text = "Yönetici";
            //
            // pnlAyrac
            //
            pnlAyrac.BackColor = Color.FromArgb(227, 221, 242);
            pnlAyrac.Dock = DockStyle.Top;
            pnlAyrac.Location = new Point(0, 0);
            pnlAyrac.Name = "pnlAyrac";
            pnlAyrac.Size = new Size(229, 1);
            pnlAyrac.TabIndex = 2;
            //
            // btnCikisYap
            //
            btnCikisYap.Ikon = "";
            btnCikisYap.Location = new Point(12, 64);
            btnCikisYap.Name = "btnCikisYap";
            btnCikisYap.Size = new Size(205, 40);
            btnCikisYap.Stil = Arayuz.ButonStili.Tehlike;
            btnCikisYap.TabIndex = 3;
            btnCikisYap.Text = "Çıkış Yap";
            btnCikisYap.Click += btnCikisYap_Click;
            //
            // pnlSagCizgi
            //
            pnlSagCizgi.BackColor = Color.FromArgb(227, 221, 242);
            pnlSagCizgi.Dock = DockStyle.Right;
            pnlSagCizgi.Location = new Point(229, 0);
            pnlSagCizgi.Name = "pnlSagCizgi";
            pnlSagCizgi.Size = new Size(1, 646);
            pnlSagCizgi.TabIndex = 3;
            //
            // pnlIcerik
            //
            pnlIcerik.Controls.Add(panel5);
            pnlIcerik.Controls.Add(pnlDetay);
            pnlIcerik.Controls.Add(pnlAraclar);
            pnlIcerik.Controls.Add(tlpIstatistik);
            pnlIcerik.Controls.Add(pnlUst);
            pnlIcerik.Dock = DockStyle.Fill;
            pnlIcerik.Location = new Point(235, 49);
            pnlIcerik.Name = "pnlIcerik";
            pnlIcerik.Padding = new Padding(24, 16, 24, 16);
            pnlIcerik.Size = new Size(920, 646);
            pnlIcerik.TabIndex = 2;
            //
            // panel5
            //
            panel5.Controls.Add(dgvBildirimler);
            panel5.Controls.Add(dgvKullanicilar);
            panel5.Dock = DockStyle.Fill;
            panel5.KoseYaricapi = 8;
            panel5.Location = new Point(24, 236);
            panel5.Name = "panel5";
            panel5.Padding = new Padding(2);
            panel5.Size = new Size(872, 318);
            panel5.TabIndex = 3;
            //
            // dgvBildirimler
            //
            dgvBildirimler.AccessibleName = "Engel bildirimleri tablosu";
            dgvBildirimler.AllowUserToAddRows = false;
            dgvBildirimler.AllowUserToDeleteRows = false;
            dgvBildirimler.AllowUserToResizeRows = false;
            dgvBildirimler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBildirimler.BackgroundColor = Color.White;
            dgvBildirimler.BorderStyle = BorderStyle.None;
            dgvBildirimler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvBildirimler.Columns.AddRange(new DataGridViewColumn[] { BildirimId, EngelTuru, Konum, Aciliyet, Bildiren, Tarih, Durum });
            dgvBildirimler.Dock = DockStyle.Fill;
            dgvBildirimler.Location = new Point(2, 2);
            dgvBildirimler.MultiSelect = false;
            dgvBildirimler.Name = "dgvBildirimler";
            dgvBildirimler.ReadOnly = true;
            dgvBildirimler.RowHeadersVisible = false;
            dgvBildirimler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBildirimler.Size = new Size(868, 314);
            dgvBildirimler.StandardTab = true;
            dgvBildirimler.TabIndex = 0;
            dgvBildirimler.SelectionChanged += dgvBildirimler_SelectionChanged;
            //
            // BildirimId
            //
            BildirimId.FillWeight = 32F;
            BildirimId.HeaderText = "No";
            BildirimId.MinimumWidth = 48;
            BildirimId.Name = "BildirimId";
            BildirimId.ReadOnly = true;
            //
            // EngelTuru
            //
            EngelTuru.FillWeight = 120F;
            EngelTuru.HeaderText = "Engel Türü";
            EngelTuru.Name = "EngelTuru";
            EngelTuru.ReadOnly = true;
            //
            // Konum
            //
            Konum.FillWeight = 130F;
            Konum.HeaderText = "Konum";
            Konum.Name = "Konum";
            Konum.ReadOnly = true;
            //
            // Aciliyet
            //
            Aciliyet.FillWeight = 75F;
            Aciliyet.HeaderText = "Aciliyet";
            Aciliyet.Name = "Aciliyet";
            Aciliyet.ReadOnly = true;
            //
            // Bildiren
            //
            Bildiren.HeaderText = "Bildiren";
            Bildiren.Name = "Bildiren";
            Bildiren.ReadOnly = true;
            //
            // Tarih
            //
            Tarih.FillWeight = 90F;
            Tarih.HeaderText = "Tarih";
            Tarih.Name = "Tarih";
            Tarih.ReadOnly = true;
            //
            // Durum
            //
            Durum.FillWeight = 120F;
            Durum.HeaderText = "Durum";
            Durum.Name = "Durum";
            Durum.ReadOnly = true;
            //
            // dgvKullanicilar
            //
            dgvKullanicilar.AccessibleName = "Kullanıcılar tablosu";
            dgvKullanicilar.AllowUserToAddRows = false;
            dgvKullanicilar.AllowUserToDeleteRows = false;
            dgvKullanicilar.AllowUserToResizeRows = false;
            dgvKullanicilar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKullanicilar.BackgroundColor = Color.White;
            dgvKullanicilar.BorderStyle = BorderStyle.None;
            dgvKullanicilar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvKullanicilar.Columns.AddRange(new DataGridViewColumn[] { KullaniciId, AdSoyad, Eposta, Rol, KayitTarihi });
            dgvKullanicilar.Dock = DockStyle.Fill;
            dgvKullanicilar.Location = new Point(2, 2);
            dgvKullanicilar.MultiSelect = false;
            dgvKullanicilar.Name = "dgvKullanicilar";
            dgvKullanicilar.ReadOnly = true;
            dgvKullanicilar.RowHeadersVisible = false;
            dgvKullanicilar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKullanicilar.Size = new Size(868, 314);
            dgvKullanicilar.StandardTab = true;
            dgvKullanicilar.TabIndex = 1;
            dgvKullanicilar.Visible = false;
            //
            // KullaniciId
            //
            KullaniciId.FillWeight = 35F;
            KullaniciId.HeaderText = "No";
            KullaniciId.MinimumWidth = 48;
            KullaniciId.Name = "KullaniciId";
            KullaniciId.ReadOnly = true;
            //
            // AdSoyad
            //
            AdSoyad.FillWeight = 120F;
            AdSoyad.HeaderText = "Ad Soyad";
            AdSoyad.Name = "AdSoyad";
            AdSoyad.ReadOnly = true;
            //
            // Eposta
            //
            Eposta.FillWeight = 150F;
            Eposta.HeaderText = "E-posta";
            Eposta.Name = "Eposta";
            Eposta.ReadOnly = true;
            //
            // Rol
            //
            Rol.FillWeight = 90F;
            Rol.HeaderText = "Rol";
            Rol.Name = "Rol";
            Rol.ReadOnly = true;
            //
            // KayitTarihi
            //
            KayitTarihi.FillWeight = 90F;
            KayitTarihi.HeaderText = "Kayıt Tarihi";
            KayitTarihi.Name = "KayitTarihi";
            KayitTarihi.ReadOnly = true;
            //
            // pnlDetay
            //
            pnlDetay.Controls.Add(lblDetay);
            pnlDetay.Controls.Add(btnFotografAc);
            pnlDetay.Dock = DockStyle.Bottom;
            pnlDetay.KoseYaricapi = 8;
            pnlDetay.Location = new Point(24, 554);
            pnlDetay.Name = "pnlDetay";
            pnlDetay.Padding = new Padding(16, 8, 12, 8);
            pnlDetay.Size = new Size(872, 86);
            pnlDetay.TabIndex = 4;
            //
            // lblDetay
            //
            lblDetay.AutoEllipsis = true;
            lblDetay.Dock = DockStyle.Fill;
            lblDetay.ForeColor = Color.FromArgb(30, 26, 46);
            lblDetay.Location = new Point(16, 8);
            lblDetay.Name = "lblDetay";
            lblDetay.Size = new Size(684, 60);
            lblDetay.TabIndex = 0;
            lblDetay.Text = "Ayrıntıları görmek için tablodan bir bildirim seçin.";
            lblDetay.TextAlign = ContentAlignment.MiddleLeft;
            //
            // btnFotografAc
            //
            btnFotografAc.Dock = DockStyle.Right;
            btnFotografAc.Enabled = false;
            btnFotografAc.Ikon = "";
            btnFotografAc.Location = new Point(700, 8);
            btnFotografAc.Name = "btnFotografAc";
            btnFotografAc.Size = new Size(160, 60);
            btnFotografAc.Stil = Arayuz.ButonStili.Ikincil;
            btnFotografAc.TabIndex = 1;
            btnFotografAc.Text = "Fotoğrafı Aç";
            btnFotografAc.Click += btnFotografAc_Click;
            //
            // pnlAraclar
            //
            pnlAraclar.Controls.Add(label10);
            pnlAraclar.Controls.Add(cmbDurumFiltre);
            pnlAraclar.Controls.Add(btnOnayla);
            pnlAraclar.Controls.Add(btnReddet);
            pnlAraclar.Controls.Add(btnGiderildi);
            pnlAraclar.Dock = DockStyle.Top;
            pnlAraclar.Location = new Point(24, 184);
            pnlAraclar.Name = "pnlAraclar";
            pnlAraclar.Size = new Size(872, 52);
            pnlAraclar.TabIndex = 2;
            //
            // label10
            //
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label10.ForeColor = Color.FromArgb(30, 26, 46);
            label10.Location = new Point(0, 15);
            label10.Name = "label10";
            label10.Size = new Size(49, 17);
            label10.TabIndex = 0;
            label10.Text = "&Durum:";
            //
            // cmbDurumFiltre
            //
            cmbDurumFiltre.AccessibleName = "Durum filtresi";
            cmbDurumFiltre.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDurumFiltre.Location = new Point(76, 11);
            cmbDurumFiltre.Name = "cmbDurumFiltre";
            cmbDurumFiltre.Size = new Size(160, 25);
            cmbDurumFiltre.TabIndex = 1;
            cmbDurumFiltre.SelectedIndexChanged += cmbDurumFiltre_SelectedIndexChanged;
            //
            // btnOnayla
            //
            btnOnayla.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnOnayla.Enabled = false;
            btnOnayla.Ikon = "";
            btnOnayla.Location = new Point(382, 6);
            btnOnayla.Name = "btnOnayla";
            btnOnayla.Size = new Size(140, 38);
            btnOnayla.TabIndex = 2;
            btnOnayla.Text = "Onayla";
            toolTip1.SetToolTip(btnOnayla, "Bildirimi onayla: engel haritaya ve rota hesabına eklenir");
            btnOnayla.Click += btnOnayla_Click;
            //
            // btnReddet
            //
            btnReddet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnReddet.Enabled = false;
            btnReddet.Ikon = "";
            btnReddet.Location = new Point(530, 6);
            btnReddet.Name = "btnReddet";
            btnReddet.Size = new Size(140, 38);
            btnReddet.Stil = Arayuz.ButonStili.Tehlike;
            btnReddet.TabIndex = 3;
            btnReddet.Text = "Reddet";
            btnReddet.Click += btnReddet_Click;
            //
            // btnGiderildi
            //
            btnGiderildi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnGiderildi.Enabled = false;
            btnGiderildi.Ikon = "";
            btnGiderildi.Location = new Point(678, 6);
            btnGiderildi.Name = "btnGiderildi";
            btnGiderildi.Size = new Size(194, 38);
            btnGiderildi.Stil = Arayuz.ButonStili.Ikincil;
            btnGiderildi.TabIndex = 4;
            btnGiderildi.Text = "Engel Giderildi";
            toolTip1.SetToolTip(btnGiderildi, "Onaylanmış engel ortadan kalktıysa rotalardan çıkarır");
            btnGiderildi.Click += btnGiderildi_Click;
            //
            // tlpIstatistik
            //
            tlpIstatistik.ColumnCount = 3;
            tlpIstatistik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333F));
            tlpIstatistik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333F));
            tlpIstatistik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333F));
            tlpIstatistik.Controls.Add(panel2, 0, 0);
            tlpIstatistik.Controls.Add(panel3, 1, 0);
            tlpIstatistik.Controls.Add(panel4, 2, 0);
            tlpIstatistik.Dock = DockStyle.Top;
            tlpIstatistik.Location = new Point(24, 84);
            tlpIstatistik.Name = "tlpIstatistik";
            tlpIstatistik.RowCount = 1;
            tlpIstatistik.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpIstatistik.Size = new Size(872, 112);
            tlpIstatistik.TabIndex = 1;
            //
            // panel2
            //
            panel2.Controls.Add(lblToplamBildirim);
            panel2.Controls.Add(label4);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 0);
            panel2.Margin = new Padding(0, 0, 12, 12);
            panel2.Name = "panel2";
            panel2.Size = new Size(278, 88);
            panel2.TabIndex = 0;
            //
            // lblToplamBildirim
            //
            lblToplamBildirim.AutoSize = true;
            lblToplamBildirim.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            lblToplamBildirim.ForeColor = Color.FromArgb(90, 47, 194);
            lblToplamBildirim.Location = new Point(16, 40);
            lblToplamBildirim.Name = "lblToplamBildirim";
            lblToplamBildirim.Size = new Size(33, 37);
            lblToplamBildirim.TabIndex = 1;
            lblToplamBildirim.Text = "0";
            //
            // label4
            //
            label4.AutoSize = true;
            label4.ForeColor = Color.FromArgb(94, 88, 115);
            label4.Location = new Point(18, 12);
            label4.Name = "label4";
            label4.Size = new Size(104, 17);
            label4.TabIndex = 0;
            label4.Text = "Toplam bildirim";
            //
            // panel3
            //
            panel3.Controls.Add(lblBekleyenBildirim);
            panel3.Controls.Add(label5);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(290, 0);
            panel3.Margin = new Padding(0, 0, 12, 12);
            panel3.Name = "panel3";
            panel3.Size = new Size(278, 88);
            panel3.TabIndex = 1;
            //
            // lblBekleyenBildirim
            //
            lblBekleyenBildirim.AutoSize = true;
            lblBekleyenBildirim.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            lblBekleyenBildirim.ForeColor = Color.FromArgb(138, 83, 0);
            lblBekleyenBildirim.Location = new Point(16, 40);
            lblBekleyenBildirim.Name = "lblBekleyenBildirim";
            lblBekleyenBildirim.Size = new Size(33, 37);
            lblBekleyenBildirim.TabIndex = 1;
            lblBekleyenBildirim.Text = "0";
            //
            // label5
            //
            label5.AutoSize = true;
            label5.ForeColor = Color.FromArgb(94, 88, 115);
            label5.Location = new Point(18, 12);
            label5.Name = "label5";
            label5.Size = new Size(115, 17);
            label5.TabIndex = 0;
            label5.Text = "⏳ İnceleme bekliyor";
            //
            // panel4
            //
            panel4.Controls.Add(lblOnaylananBildirim);
            panel4.Controls.Add(label6);
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(580, 0);
            panel4.Margin = new Padding(0, 0, 0, 12);
            panel4.Name = "panel4";
            panel4.Size = new Size(292, 88);
            panel4.TabIndex = 2;
            //
            // lblOnaylananBildirim
            //
            lblOnaylananBildirim.AutoSize = true;
            lblOnaylananBildirim.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            lblOnaylananBildirim.ForeColor = Color.FromArgb(27, 122, 70);
            lblOnaylananBildirim.Location = new Point(16, 40);
            lblOnaylananBildirim.Name = "lblOnaylananBildirim";
            lblOnaylananBildirim.Size = new Size(33, 37);
            lblOnaylananBildirim.TabIndex = 1;
            lblOnaylananBildirim.Text = "0";
            //
            // label6
            //
            label6.AutoSize = true;
            label6.ForeColor = Color.FromArgb(94, 88, 115);
            label6.Location = new Point(18, 12);
            label6.Name = "label6";
            label6.Size = new Size(136, 17);
            label6.TabIndex = 0;
            label6.Text = "✓ Onaylanan bildirim";
            //
            // pnlUst
            //
            pnlUst.Controls.Add(label3);
            pnlUst.Controls.Add(label9);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Location = new Point(24, 16);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new Size(872, 72);
            pnlUst.TabIndex = 0;
            //
            // label3
            //
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(30, 26, 46);
            label3.Location = new Point(-3, 0);
            label3.Name = "label3";
            label3.Size = new Size(134, 30);
            label3.TabIndex = 0;
            label3.Text = "Genel Bakış";
            //
            // label9
            //
            label9.AutoSize = true;
            label9.ForeColor = Color.FromArgb(94, 88, 115);
            label9.Location = new Point(0, 40);
            label9.Name = "label9";
            label9.Size = new Size(390, 17);
            label9.TabIndex = 1;
            label9.Text = "Kullanıcıların gönderdiği engel bildirimlerini inceleyin ve yönetin.";
            //
            // FrmYoneticiPaneli
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(247, 245, 252);
            ClientSize = new Size(1160, 700);
            Controls.Add(pnlIcerik);
            Controls.Add(panel1);
            Controls.Add(pnlTitleBar);
            Font = new Font("Segoe UI", 9.75F);
            FormBorderStyle = FormBorderStyle.None;
            MinimumSize = new Size(1000, 640);
            Name = "FrmYoneticiPaneli";
            Padding = new Padding(5);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AccessMap – Yönetici Paneli";
            Load += FrmYoneticiPaneli_Load;
            pnlTitleBar.ResumeLayout(false);
            panel1.ResumeLayout(false);
            flpMenu.ResumeLayout(false);
            flpMenu.PerformLayout();
            pnlMarka.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            pnlKullanici.ResumeLayout(false);
            pnlIcerik.ResumeLayout(false);
            panel5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBildirimler).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvKullanicilar).EndInit();
            pnlDetay.ResumeLayout(false);
            pnlAraclar.ResumeLayout(false);
            pnlAraclar.PerformLayout();
            tlpIstatistik.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTitleBar;
        private Label label1;
        private Arayuz.YuvarlakButon btnMinimize;
        private Arayuz.YuvarlakButon btnMaximize;
        private Arayuz.YuvarlakButon btnClose;
        private Panel pnlBaslikCizgisi;
        private Panel panel1;
        private FlowLayoutPanel flpMenu;
        private Label label2;
        private Arayuz.YuvarlakButon btnGenelBakis;
        private Arayuz.YuvarlakButon btnEngelBildirimleri;
        private Arayuz.YuvarlakButon btnKullanicilar;
        private Arayuz.YuvarlakButon btnHaritayaDon;
        private Panel pnlMarka;
        private PictureBox pictureBox2;
        private Panel pnlKullanici;
        private Label lblKullaniciRol;
        private Label lblKullaniciAdi;
        private Panel pnlAyrac;
        private Arayuz.YuvarlakButon btnCikisYap;
        private Panel pnlSagCizgi;
        private Panel pnlIcerik;
        private Arayuz.KartPanel panel5;
        private DataGridView dgvBildirimler;
        private DataGridViewTextBoxColumn BildirimId;
        private DataGridViewTextBoxColumn EngelTuru;
        private DataGridViewTextBoxColumn Konum;
        private DataGridViewTextBoxColumn Aciliyet;
        private DataGridViewTextBoxColumn Bildiren;
        private DataGridViewTextBoxColumn Tarih;
        private DataGridViewTextBoxColumn Durum;
        private DataGridView dgvKullanicilar;
        private DataGridViewTextBoxColumn KullaniciId;
        private DataGridViewTextBoxColumn AdSoyad;
        private DataGridViewTextBoxColumn Eposta;
        private DataGridViewTextBoxColumn Rol;
        private DataGridViewTextBoxColumn KayitTarihi;
        private Arayuz.KartPanel pnlDetay;
        private Label lblDetay;
        private Arayuz.YuvarlakButon btnFotografAc;
        private Panel pnlAraclar;
        private Label label10;
        private ComboBox cmbDurumFiltre;
        private Arayuz.YuvarlakButon btnOnayla;
        private Arayuz.YuvarlakButon btnReddet;
        private Arayuz.YuvarlakButon btnGiderildi;
        private TableLayoutPanel tlpIstatistik;
        private Arayuz.KartPanel panel2;
        private Label lblToplamBildirim;
        private Label label4;
        private Arayuz.KartPanel panel3;
        private Label lblBekleyenBildirim;
        private Label label5;
        private Arayuz.KartPanel panel4;
        private Label lblOnaylananBildirim;
        private Label label6;
        private Panel pnlUst;
        private Label label3;
        private Label label9;
        private ToolTip toolTip1;
    }
}
