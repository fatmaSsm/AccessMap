namespace AccessMap
{
    partial class FrmProfil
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
            pnlTitleBar = new Panel();
            label1 = new Label();
            btnMinimize = new Arayuz.YuvarlakButon();
            btnMaximize = new Arayuz.YuvarlakButon();
            btnClose = new Arayuz.YuvarlakButon();
            pnlBaslikCizgisi = new Panel();
            kenarMenu = new KenarMenu();
            pnlKaydirma = new Panel();
            tlpIcerik = new TableLayoutPanel();
            panel2 = new Arayuz.KartPanel();
            pnlBasHarf = new Arayuz.KartPanel();
            lblBasHarfler = new Label();
            lblAdSoyad = new Label();
            lblEposta = new Label();
            lblRol = new Label();
            lblKayitTarihi = new Label();
            panel3 = new Arayuz.KartPanel();
            label12 = new Label();
            chkMerdivensiz = new CheckBox();
            chkRampa = new CheckBox();
            chkAzEgim = new CheckBox();
            lblTercihNotu = new Label();
            btnTercihKaydet = new Arayuz.YuvarlakButon();
            lblTercihDurum = new Label();
            panel4 = new Arayuz.KartPanel();
            label4 = new Label();
            label5 = new Label();
            pnlAdSoyad = new Arayuz.KartPanel();
            txtAdSoyad = new TextBox();
            label6 = new Label();
            pnlEmail = new Arayuz.KartPanel();
            txtEmail = new TextBox();
            label7 = new Label();
            pnlTelefon = new Arayuz.KartPanel();
            txtTelefon = new TextBox();
            btnBilgileriGuncelle = new Arayuz.YuvarlakButon();
            lblProfilDurum = new Label();
            panel5 = new Arayuz.KartPanel();
            label13 = new Label();
            label8 = new Label();
            pnlMevcutSifre = new Arayuz.KartPanel();
            txtMevcutSifre = new TextBox();
            label15 = new Label();
            pnlYeniSifre = new Arayuz.KartPanel();
            txtYeniSifre = new TextBox();
            label17 = new Label();
            pnlYeniSifreTekrar = new Arayuz.KartPanel();
            txtYeniSifreTekrar = new TextBox();
            btnSifreDegistir = new Arayuz.YuvarlakButon();
            lblSifreDurum = new Label();
            toolTip1 = new ToolTip(components);
            pnlTitleBar.SuspendLayout();
            pnlKaydirma.SuspendLayout();
            tlpIcerik.SuspendLayout();
            panel2.SuspendLayout();
            pnlBasHarf.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            pnlAdSoyad.SuspendLayout();
            pnlEmail.SuspendLayout();
            pnlTelefon.SuspendLayout();
            panel5.SuspendLayout();
            pnlMevcutSifre.SuspendLayout();
            pnlYeniSifre.SuspendLayout();
            pnlYeniSifreTekrar.SuspendLayout();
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
            pnlTitleBar.Size = new Size(1090, 44);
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
            label1.Text = "AccessMap · Profilim";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            //
            // btnMinimize
            //
            btnMinimize.AccessibleName = "Küçült";
            btnMinimize.Dock = DockStyle.Right;
            btnMinimize.Ikon = "";
            btnMinimize.Location = new Point(952, 0);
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
            btnMaximize.Location = new Point(998, 0);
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
            btnClose.Location = new Point(1044, 0);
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
            pnlBaslikCizgisi.Size = new Size(1090, 1);
            pnlBaslikCizgisi.TabIndex = 4;
            //
            // kenarMenu
            //
            kenarMenu.AktifSayfa = MenuSayfasi.Profil;
            kenarMenu.BackColor = Color.White;
            kenarMenu.Dock = DockStyle.Left;
            kenarMenu.Font = new Font("Segoe UI", 9.75F);
            kenarMenu.Location = new Point(5, 49);
            kenarMenu.Name = "kenarMenu";
            kenarMenu.Size = new Size(230, 586);
            kenarMenu.TabIndex = 1;
            //
            // pnlKaydirma
            //
            pnlKaydirma.AutoScroll = true;
            pnlKaydirma.Controls.Add(tlpIcerik);
            pnlKaydirma.Dock = DockStyle.Fill;
            pnlKaydirma.Location = new Point(235, 49);
            pnlKaydirma.Name = "pnlKaydirma";
            pnlKaydirma.Size = new Size(860, 586);
            pnlKaydirma.TabIndex = 2;
            //
            // tlpIcerik
            //
            tlpIcerik.ColumnCount = 2;
            tlpIcerik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpIcerik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpIcerik.Controls.Add(panel2, 0, 0);
            tlpIcerik.Controls.Add(panel3, 1, 0);
            tlpIcerik.Controls.Add(panel4, 0, 1);
            tlpIcerik.Controls.Add(panel5, 1, 1);
            tlpIcerik.Dock = DockStyle.Top;
            tlpIcerik.Location = new Point(0, 0);
            tlpIcerik.Name = "tlpIcerik";
            tlpIcerik.Padding = new Padding(12);
            tlpIcerik.RowCount = 2;
            tlpIcerik.RowStyles.Add(new RowStyle(SizeType.Absolute, 284F));
            tlpIcerik.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpIcerik.Size = new Size(843, 660);
            tlpIcerik.TabIndex = 2;
            //
            // panel2
            //
            panel2.Controls.Add(pnlBasHarf);
            panel2.Controls.Add(lblAdSoyad);
            panel2.Controls.Add(lblEposta);
            panel2.Controls.Add(lblRol);
            panel2.Controls.Add(lblKayitTarihi);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(20, 20);
            panel2.Margin = new Padding(8);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(20);
            panel2.Size = new Size(402, 216);
            panel2.TabIndex = 0;
            //
            // pnlBasHarf
            //
            pnlBasHarf.BackColor = Color.FromArgb(239, 234, 252);
            pnlBasHarf.Controls.Add(lblBasHarfler);
            pnlBasHarf.KenarRengi = Color.FromArgb(200, 191, 228);
            pnlBasHarf.KoseYaricapi = 36;
            pnlBasHarf.Location = new Point(20, 24);
            pnlBasHarf.Name = "pnlBasHarf";
            pnlBasHarf.Padding = new Padding(0);
            pnlBasHarf.Size = new Size(72, 72);
            pnlBasHarf.TabIndex = 0;
            //
            // lblBasHarfler
            //
            lblBasHarfler.AccessibleRole = AccessibleRole.Graphic;
            lblBasHarfler.BackColor = Color.Transparent;
            lblBasHarfler.Dock = DockStyle.Fill;
            lblBasHarfler.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
            lblBasHarfler.ForeColor = Color.FromArgb(90, 47, 194);
            lblBasHarfler.Location = new Point(0, 0);
            lblBasHarfler.Name = "lblBasHarfler";
            lblBasHarfler.Size = new Size(72, 72);
            lblBasHarfler.TabIndex = 0;
            lblBasHarfler.Text = "?";
            lblBasHarfler.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblAdSoyad
            //
            lblAdSoyad.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblAdSoyad.AutoEllipsis = true;
            lblAdSoyad.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            lblAdSoyad.ForeColor = Color.FromArgb(30, 26, 46);
            lblAdSoyad.Location = new Point(108, 22);
            lblAdSoyad.Name = "lblAdSoyad";
            lblAdSoyad.Size = new Size(274, 32);
            lblAdSoyad.TabIndex = 1;
            lblAdSoyad.Text = "Ad Soyad";
            //
            // lblEposta
            //
            lblEposta.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblEposta.AutoEllipsis = true;
            lblEposta.ForeColor = Color.FromArgb(94, 88, 115);
            lblEposta.Location = new Point(108, 60);
            lblEposta.Name = "lblEposta";
            lblEposta.Size = new Size(274, 22);
            lblEposta.TabIndex = 2;
            lblEposta.Text = "e-posta";
            //
            // lblRol
            //
            lblRol.AutoSize = true;
            lblRol.BackColor = Color.FromArgb(239, 234, 252);
            lblRol.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblRol.ForeColor = Color.FromArgb(90, 47, 194);
            lblRol.Location = new Point(108, 90);
            lblRol.Name = "lblRol";
            lblRol.Padding = new Padding(8, 3, 8, 3);
            lblRol.Size = new Size(48, 21);
            lblRol.TabIndex = 3;
            lblRol.Text = "Rol";
            //
            // lblKayitTarihi
            //
            lblKayitTarihi.AutoSize = true;
            lblKayitTarihi.Font = new Font("Segoe UI", 9F);
            lblKayitTarihi.ForeColor = Color.FromArgb(94, 88, 115);
            lblKayitTarihi.Location = new Point(20, 130);
            lblKayitTarihi.Name = "lblKayitTarihi";
            lblKayitTarihi.Size = new Size(82, 15);
            lblKayitTarihi.TabIndex = 4;
            lblKayitTarihi.Text = "Kayıt tarihi: —";
            //
            // panel3
            //
            panel3.Controls.Add(label12);
            panel3.Controls.Add(chkMerdivensiz);
            panel3.Controls.Add(chkRampa);
            panel3.Controls.Add(chkAzEgim);
            panel3.Controls.Add(lblTercihNotu);
            panel3.Controls.Add(btnTercihKaydet);
            panel3.Controls.Add(lblTercihDurum);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(438, 20);
            panel3.Margin = new Padding(8);
            panel3.Name = "panel3";
            panel3.Padding = new Padding(20);
            panel3.Size = new Size(402, 216);
            panel3.TabIndex = 1;
            //
            // label12
            //
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label12.ForeColor = Color.FromArgb(30, 26, 46);
            label12.Location = new Point(18, 16);
            label12.Name = "label12";
            label12.Size = new Size(197, 21);
            label12.TabIndex = 0;
            label12.Text = "Erişilebilirlik Tercihleri";
            //
            // chkMerdivensiz
            //
            chkMerdivensiz.AccessibleDescription = "Seçiliyse ana sayfada Engelsiz Rota varsayılan olarak seçilir";
            chkMerdivensiz.AutoSize = true;
            chkMerdivensiz.ForeColor = Color.FromArgb(30, 26, 46);
            chkMerdivensiz.Location = new Point(20, 50);
            chkMerdivensiz.Name = "chkMerdivensiz";
            chkMerdivensiz.Size = new Size(311, 21);
            chkMerdivensiz.TabIndex = 1;
            chkMerdivensiz.Text = "&Merdivenli yollardan kaçın";
            chkMerdivensiz.UseVisualStyleBackColor = true;
            //
            // chkRampa
            //
            chkRampa.AutoSize = true;
            chkRampa.Enabled = false;
            chkRampa.Location = new Point(20, 80);
            chkRampa.Name = "chkRampa";
            chkRampa.Size = new Size(225, 21);
            chkRampa.TabIndex = 2;
            chkRampa.Text = "Rampa bulunan yolları tercih et";
            toolTip1.SetToolTip(chkRampa, "Kampüs yol verisinde rampa bilgisi bulunmadığı için kullanılamıyor.");
            chkRampa.UseVisualStyleBackColor = true;
            //
            // chkAzEgim
            //
            chkAzEgim.AutoSize = true;
            chkAzEgim.Enabled = false;
            chkAzEgim.Location = new Point(20, 110);
            chkAzEgim.Name = "chkAzEgim";
            chkAzEgim.Size = new Size(195, 21);
            chkAzEgim.TabIndex = 3;
            chkAzEgim.Text = "Az eğimli yolları tercih et";
            toolTip1.SetToolTip(chkAzEgim, "Kampüs yol verisinde eğim bilgisi bulunmadığı için kullanılamıyor.");
            chkAzEgim.UseVisualStyleBackColor = true;
            //
            // lblTercihNotu
            //
            lblTercihNotu.AutoSize = true;
            lblTercihNotu.Font = new Font("Segoe UI", 8.25F);
            lblTercihNotu.ForeColor = Color.FromArgb(94, 88, 115);
            lblTercihNotu.Location = new Point(20, 140);
            lblTercihNotu.Name = "lblTercihNotu";
            lblTercihNotu.MaximumSize = new Size(362, 0);
            lblTercihNotu.Size = new Size(355, 26);
            lblTercihNotu.TabIndex = 4;
            lblTercihNotu.Text = "ℹ Kampüs yol verisinde rampa ve eğim bilgisi olmadığı için bu iki tercih devre dışıdır.";
            //
            // btnTercihKaydet
            //
            btnTercihKaydet.Ikon = "";
            btnTercihKaydet.Location = new Point(20, 196);
            btnTercihKaydet.Name = "btnTercihKaydet";
            btnTercihKaydet.Size = new Size(170, 36);
            btnTercihKaydet.Stil = Arayuz.ButonStili.Ikincil;
            btnTercihKaydet.TabIndex = 5;
            btnTercihKaydet.Text = "Tercihi Kaydet";
            btnTercihKaydet.Click += btnTercihKaydet_Click;
            //
            // lblTercihDurum
            //
            lblTercihDurum.AutoSize = true;
            lblTercihDurum.Location = new Point(20, 238);
            lblTercihDurum.Name = "lblTercihDurum";
            lblTercihDurum.MaximumSize = new Size(362, 0);
            lblTercihDurum.Size = new Size(0, 17);
            lblTercihDurum.TabIndex = 6;
            lblTercihDurum.Visible = false;
            //
            // panel4
            //
            panel4.Controls.Add(label4);
            panel4.Controls.Add(label5);
            panel4.Controls.Add(pnlAdSoyad);
            panel4.Controls.Add(label6);
            panel4.Controls.Add(pnlEmail);
            panel4.Controls.Add(label7);
            panel4.Controls.Add(pnlTelefon);
            panel4.Controls.Add(btnBilgileriGuncelle);
            panel4.Controls.Add(lblProfilDurum);
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(20, 252);
            panel4.Margin = new Padding(8);
            panel4.Name = "panel4";
            panel4.Padding = new Padding(20);
            panel4.Size = new Size(402, 314);
            panel4.TabIndex = 2;
            //
            // label4
            //
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(30, 26, 46);
            label4.Location = new Point(18, 16);
            label4.Name = "label4";
            label4.Size = new Size(148, 21);
            label4.TabIndex = 0;
            label4.Text = "Kişisel Bilgiler";
            //
            // label5
            //
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(30, 26, 46);
            label5.Location = new Point(20, 48);
            label5.Name = "label5";
            label5.Size = new Size(59, 15);
            label5.TabIndex = 1;
            label5.Text = "&Ad Soyad";
            //
            // pnlAdSoyad
            //
            pnlAdSoyad.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlAdSoyad.Controls.Add(txtAdSoyad);
            pnlAdSoyad.KoseYaricapi = 6;
            pnlAdSoyad.Location = new Point(20, 72);
            pnlAdSoyad.Name = "pnlAdSoyad";
            pnlAdSoyad.Padding = new Padding(10, 7, 10, 4);
            pnlAdSoyad.Size = new Size(362, 34);
            pnlAdSoyad.TabIndex = 2;
            //
            // txtAdSoyad
            //
            txtAdSoyad.AccessibleName = "Ad soyad";
            txtAdSoyad.BorderStyle = BorderStyle.None;
            txtAdSoyad.Dock = DockStyle.Fill;
            txtAdSoyad.Font = new Font("Segoe UI", 10.5F);
            txtAdSoyad.Location = new Point(10, 7);
            txtAdSoyad.MaxLength = 80;
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.Size = new Size(342, 19);
            txtAdSoyad.TabIndex = 0;
            //
            // label6
            //
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(30, 26, 46);
            label6.Location = new Point(20, 114);
            label6.Name = "label6";
            label6.Size = new Size(49, 15);
            label6.TabIndex = 3;
            label6.Text = "&E-posta";
            //
            // pnlEmail
            //
            pnlEmail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlEmail.Controls.Add(txtEmail);
            pnlEmail.KoseYaricapi = 6;
            pnlEmail.Location = new Point(20, 138);
            pnlEmail.Name = "pnlEmail";
            pnlEmail.Padding = new Padding(10, 7, 10, 4);
            pnlEmail.Size = new Size(362, 34);
            pnlEmail.TabIndex = 4;
            //
            // txtEmail
            //
            txtEmail.AccessibleName = "E-posta adresi";
            txtEmail.BorderStyle = BorderStyle.None;
            txtEmail.Dock = DockStyle.Fill;
            txtEmail.Font = new Font("Segoe UI", 10.5F);
            txtEmail.Location = new Point(10, 7);
            txtEmail.MaxLength = 120;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(342, 19);
            txtEmail.TabIndex = 0;
            //
            // label7
            //
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label7.ForeColor = Color.FromArgb(30, 26, 46);
            label7.Location = new Point(20, 180);
            label7.Name = "label7";
            label7.Size = new Size(134, 15);
            label7.TabIndex = 5;
            label7.Text = "&Telefon (isteğe bağlı)";
            //
            // pnlTelefon
            //
            pnlTelefon.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlTelefon.Controls.Add(txtTelefon);
            pnlTelefon.KoseYaricapi = 6;
            pnlTelefon.Location = new Point(20, 204);
            pnlTelefon.Name = "pnlTelefon";
            pnlTelefon.Padding = new Padding(10, 7, 10, 4);
            pnlTelefon.Size = new Size(362, 34);
            pnlTelefon.TabIndex = 6;
            //
            // txtTelefon
            //
            txtTelefon.AccessibleDescription = "10 ile 16 rakam; başında + ve aralarında boşluk olabilir";
            txtTelefon.AccessibleName = "Telefon";
            txtTelefon.BorderStyle = BorderStyle.None;
            txtTelefon.Dock = DockStyle.Fill;
            txtTelefon.Font = new Font("Segoe UI", 10.5F);
            txtTelefon.Location = new Point(10, 7);
            txtTelefon.MaxLength = 16;
            txtTelefon.Name = "txtTelefon";
            txtTelefon.PlaceholderText = "05xx xxx xx xx";
            txtTelefon.Size = new Size(342, 19);
            txtTelefon.TabIndex = 0;
            //
            // btnBilgileriGuncelle
            //
            btnBilgileriGuncelle.Ikon = "";
            btnBilgileriGuncelle.Location = new Point(20, 256);
            btnBilgileriGuncelle.Name = "btnBilgileriGuncelle";
            btnBilgileriGuncelle.Size = new Size(210, 40);
            btnBilgileriGuncelle.TabIndex = 7;
            btnBilgileriGuncelle.Text = "Bilgileri Güncelle";
            btnBilgileriGuncelle.Click += btnBilgileriGuncelle_Click;
            //
            // lblProfilDurum
            //
            lblProfilDurum.AutoSize = true;
            lblProfilDurum.Font = new Font("Segoe UI", 9F);
            lblProfilDurum.Location = new Point(20, 302);
            lblProfilDurum.Name = "lblProfilDurum";
            lblProfilDurum.MaximumSize = new Size(362, 0);
            lblProfilDurum.Size = new Size(0, 15);
            lblProfilDurum.TabIndex = 8;
            lblProfilDurum.Visible = false;
            //
            // panel5
            //
            panel5.Controls.Add(label13);
            panel5.Controls.Add(label8);
            panel5.Controls.Add(pnlMevcutSifre);
            panel5.Controls.Add(label15);
            panel5.Controls.Add(pnlYeniSifre);
            panel5.Controls.Add(label17);
            panel5.Controls.Add(pnlYeniSifreTekrar);
            panel5.Controls.Add(btnSifreDegistir);
            panel5.Controls.Add(lblSifreDurum);
            panel5.Dock = DockStyle.Fill;
            panel5.Location = new Point(438, 252);
            panel5.Margin = new Padding(8);
            panel5.Name = "panel5";
            panel5.Padding = new Padding(20);
            panel5.Size = new Size(402, 314);
            panel5.TabIndex = 3;
            //
            // label13
            //
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label13.ForeColor = Color.FromArgb(30, 26, 46);
            label13.Location = new Point(18, 16);
            label13.Name = "label13";
            label13.Size = new Size(140, 21);
            label13.TabIndex = 0;
            label13.Text = "Parola Değiştir";
            //
            // label8
            //
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label8.ForeColor = Color.FromArgb(30, 26, 46);
            label8.Location = new Point(20, 48);
            label8.Name = "label8";
            label8.Size = new Size(88, 15);
            label8.TabIndex = 1;
            label8.Text = "Mevcut &parola";
            //
            // pnlMevcutSifre
            //
            pnlMevcutSifre.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlMevcutSifre.Controls.Add(txtMevcutSifre);
            pnlMevcutSifre.KoseYaricapi = 6;
            pnlMevcutSifre.Location = new Point(20, 72);
            pnlMevcutSifre.Name = "pnlMevcutSifre";
            pnlMevcutSifre.Padding = new Padding(10, 7, 10, 4);
            pnlMevcutSifre.Size = new Size(362, 34);
            pnlMevcutSifre.TabIndex = 2;
            //
            // txtMevcutSifre
            //
            txtMevcutSifre.AccessibleName = "Mevcut parola";
            txtMevcutSifre.BorderStyle = BorderStyle.None;
            txtMevcutSifre.Dock = DockStyle.Fill;
            txtMevcutSifre.Font = new Font("Segoe UI", 10.5F);
            txtMevcutSifre.Location = new Point(10, 7);
            txtMevcutSifre.MaxLength = 64;
            txtMevcutSifre.Name = "txtMevcutSifre";
            txtMevcutSifre.Size = new Size(342, 19);
            txtMevcutSifre.TabIndex = 0;
            txtMevcutSifre.UseSystemPasswordChar = true;
            //
            // label15
            //
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label15.ForeColor = Color.FromArgb(30, 26, 46);
            label15.Location = new Point(20, 114);
            label15.Name = "label15";
            label15.Size = new Size(215, 15);
            label15.TabIndex = 3;
            label15.Text = "Ye&ni parola (en az 8 karakter, harf ve rakam)";
            //
            // pnlYeniSifre
            //
            pnlYeniSifre.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlYeniSifre.Controls.Add(txtYeniSifre);
            pnlYeniSifre.KoseYaricapi = 6;
            pnlYeniSifre.Location = new Point(20, 138);
            pnlYeniSifre.Name = "pnlYeniSifre";
            pnlYeniSifre.Padding = new Padding(10, 7, 10, 4);
            pnlYeniSifre.Size = new Size(362, 34);
            pnlYeniSifre.TabIndex = 4;
            //
            // txtYeniSifre
            //
            txtYeniSifre.AccessibleDescription = "En az 8 karakter, en az bir harf ve bir rakam";
            txtYeniSifre.AccessibleName = "Yeni parola";
            txtYeniSifre.BorderStyle = BorderStyle.None;
            txtYeniSifre.Dock = DockStyle.Fill;
            txtYeniSifre.Font = new Font("Segoe UI", 10.5F);
            txtYeniSifre.Location = new Point(10, 7);
            txtYeniSifre.MaxLength = 64;
            txtYeniSifre.Name = "txtYeniSifre";
            txtYeniSifre.Size = new Size(342, 19);
            txtYeniSifre.TabIndex = 0;
            txtYeniSifre.UseSystemPasswordChar = true;
            //
            // label17
            //
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label17.ForeColor = Color.FromArgb(30, 26, 46);
            label17.Location = new Point(20, 180);
            label17.Name = "label17";
            label17.Size = new Size(108, 15);
            label17.TabIndex = 5;
            label17.Text = "Yeni parola tek&rar";
            //
            // pnlYeniSifreTekrar
            //
            pnlYeniSifreTekrar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlYeniSifreTekrar.Controls.Add(txtYeniSifreTekrar);
            pnlYeniSifreTekrar.KoseYaricapi = 6;
            pnlYeniSifreTekrar.Location = new Point(20, 204);
            pnlYeniSifreTekrar.Name = "pnlYeniSifreTekrar";
            pnlYeniSifreTekrar.Padding = new Padding(10, 7, 10, 4);
            pnlYeniSifreTekrar.Size = new Size(362, 34);
            pnlYeniSifreTekrar.TabIndex = 6;
            //
            // txtYeniSifreTekrar
            //
            txtYeniSifreTekrar.AccessibleName = "Yeni parola tekrar";
            txtYeniSifreTekrar.BorderStyle = BorderStyle.None;
            txtYeniSifreTekrar.Dock = DockStyle.Fill;
            txtYeniSifreTekrar.Font = new Font("Segoe UI", 10.5F);
            txtYeniSifreTekrar.Location = new Point(10, 7);
            txtYeniSifreTekrar.MaxLength = 64;
            txtYeniSifreTekrar.Name = "txtYeniSifreTekrar";
            txtYeniSifreTekrar.Size = new Size(342, 19);
            txtYeniSifreTekrar.TabIndex = 0;
            txtYeniSifreTekrar.UseSystemPasswordChar = true;
            //
            // btnSifreDegistir
            //
            btnSifreDegistir.Ikon = "";
            btnSifreDegistir.Location = new Point(20, 256);
            btnSifreDegistir.Name = "btnSifreDegistir";
            btnSifreDegistir.Size = new Size(210, 40);
            btnSifreDegistir.TabIndex = 7;
            btnSifreDegistir.Text = "Parolayı Değiştir";
            btnSifreDegistir.Click += btnSifreDegistir_Click;
            //
            // lblSifreDurum
            //
            lblSifreDurum.AutoSize = true;
            lblSifreDurum.Font = new Font("Segoe UI", 9F);
            lblSifreDurum.Location = new Point(20, 302);
            lblSifreDurum.Name = "lblSifreDurum";
            lblSifreDurum.MaximumSize = new Size(362, 0);
            lblSifreDurum.Size = new Size(0, 15);
            lblSifreDurum.TabIndex = 8;
            lblSifreDurum.Visible = false;
            //
            // FrmProfil
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(247, 245, 252);
            ClientSize = new Size(1100, 640);
            Controls.Add(pnlKaydirma);
            Controls.Add(kenarMenu);
            Controls.Add(pnlTitleBar);
            Font = new Font("Segoe UI", 9.75F);
            FormBorderStyle = FormBorderStyle.None;
            MinimumSize = new Size(1000, 640);
            Name = "FrmProfil";
            Padding = new Padding(5);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AccessMap – Profilim";
            Load += FrmProfil_Load;
            pnlTitleBar.ResumeLayout(false);
            pnlKaydirma.ResumeLayout(false);
            tlpIcerik.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            pnlBasHarf.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            pnlAdSoyad.ResumeLayout(false);
            pnlAdSoyad.PerformLayout();
            pnlEmail.ResumeLayout(false);
            pnlEmail.PerformLayout();
            pnlTelefon.ResumeLayout(false);
            pnlTelefon.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            pnlMevcutSifre.ResumeLayout(false);
            pnlMevcutSifre.PerformLayout();
            pnlYeniSifre.ResumeLayout(false);
            pnlYeniSifre.PerformLayout();
            pnlYeniSifreTekrar.ResumeLayout(false);
            pnlYeniSifreTekrar.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTitleBar;
        private Label label1;
        private Arayuz.YuvarlakButon btnMinimize;
        private Arayuz.YuvarlakButon btnMaximize;
        private Arayuz.YuvarlakButon btnClose;
        private Panel pnlBaslikCizgisi;
        private KenarMenu kenarMenu;
        private Panel pnlKaydirma;
        private TableLayoutPanel tlpIcerik;
        private Arayuz.KartPanel panel2;
        private Arayuz.KartPanel pnlBasHarf;
        private Label lblBasHarfler;
        private Label lblAdSoyad;
        private Label lblEposta;
        private Label lblRol;
        private Label lblKayitTarihi;
        private Arayuz.KartPanel panel3;
        private Label label12;
        private CheckBox chkMerdivensiz;
        private CheckBox chkRampa;
        private CheckBox chkAzEgim;
        private Label lblTercihNotu;
        private Arayuz.YuvarlakButon btnTercihKaydet;
        private Label lblTercihDurum;
        private Arayuz.KartPanel panel4;
        private Label label4;
        private Label label5;
        private Arayuz.KartPanel pnlAdSoyad;
        private TextBox txtAdSoyad;
        private Label label6;
        private Arayuz.KartPanel pnlEmail;
        private TextBox txtEmail;
        private Label label7;
        private Arayuz.KartPanel pnlTelefon;
        private TextBox txtTelefon;
        private Arayuz.YuvarlakButon btnBilgileriGuncelle;
        private Label lblProfilDurum;
        private Arayuz.KartPanel panel5;
        private Label label13;
        private Label label8;
        private Arayuz.KartPanel pnlMevcutSifre;
        private TextBox txtMevcutSifre;
        private Label label15;
        private Arayuz.KartPanel pnlYeniSifre;
        private TextBox txtYeniSifre;
        private Label label17;
        private Arayuz.KartPanel pnlYeniSifreTekrar;
        private TextBox txtYeniSifreTekrar;
        private Arayuz.YuvarlakButon btnSifreDegistir;
        private Label lblSifreDurum;
        private ToolTip toolTip1;
    }
}
