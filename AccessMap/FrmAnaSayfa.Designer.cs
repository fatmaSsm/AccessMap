namespace AccessMap
{
    partial class FrmAnaSayfa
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
            tlpIcerik = new TableLayoutPanel();
            panel2 = new Arayuz.KartPanel();
            lblAramaIkonu = new Label();
            txtArama = new TextBox();
            btnAra = new Arayuz.YuvarlakButon();
            panel3 = new Arayuz.KartPanel();
            lblHaritaDurumu = new Label();
            harita = new Microsoft.Web.WebView2.WinForms.WebView2();
            panel4 = new Arayuz.KartPanel();
            flpRota = new FlowLayoutPanel();
            label17 = new Label();
            label9 = new Label();
            cmbBaslangic = new ComboBox();
            label10 = new Label();
            cmbHedef = new ComboBox();
            label11 = new Label();
            cmbRotaTercihi = new ComboBox();
            lblYontemAciklama = new Label();
            btnRotaOlustur = new Arayuz.YuvarlakButon();
            btnRotaTemizle = new Arayuz.YuvarlakButon();
            pnlAyrac = new Panel();
            lblOzetBaslik = new Label();
            lblDurum = new Label();
            lblMesafe = new Label();
            lblSure = new Label();
            lblErisilebilirlik = new Label();
            lblUyarilar = new Label();
            lblIpucu = new Label();
            toolTip1 = new ToolTip(components);
            pnlTitleBar.SuspendLayout();
            tlpIcerik.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)harita).BeginInit();
            panel4.SuspendLayout();
            flpRota.SuspendLayout();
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
            label1.Text = "AccessMap · Kampüs Haritası";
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
            kenarMenu.AktifSayfa = MenuSayfasi.AnaSayfa;
            kenarMenu.BackColor = Color.White;
            kenarMenu.Dock = DockStyle.Left;
            kenarMenu.Font = new Font("Segoe UI", 9.75F);
            kenarMenu.Location = new Point(5, 49);
            kenarMenu.Name = "kenarMenu";
            kenarMenu.Size = new Size(230, 586);
            kenarMenu.TabIndex = 1;
            //
            // tlpIcerik
            //
            tlpIcerik.ColumnCount = 2;
            tlpIcerik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpIcerik.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 340F));
            tlpIcerik.Controls.Add(panel2, 0, 0);
            tlpIcerik.Controls.Add(panel3, 0, 1);
            tlpIcerik.Controls.Add(panel4, 1, 0);
            tlpIcerik.Dock = DockStyle.Fill;
            tlpIcerik.Location = new Point(235, 49);
            tlpIcerik.Name = "tlpIcerik";
            tlpIcerik.Padding = new Padding(12);
            tlpIcerik.RowCount = 2;
            tlpIcerik.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            tlpIcerik.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpIcerik.SetRowSpan(panel4, 2);
            tlpIcerik.Size = new Size(860, 586);
            tlpIcerik.TabIndex = 2;
            //
            // panel2
            //
            panel2.Controls.Add(lblAramaIkonu);
            panel2.Controls.Add(txtArama);
            panel2.Controls.Add(btnAra);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(20, 20);
            panel2.Margin = new Padding(8);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(8);
            panel2.Size = new Size(492, 48);
            panel2.TabIndex = 0;
            //
            // lblAramaIkonu
            //
            lblAramaIkonu.Font = new Font("Segoe Fluent Icons", 12F);
            lblAramaIkonu.ForeColor = Color.FromArgb(94, 88, 115);
            lblAramaIkonu.Location = new Point(10, 12);
            lblAramaIkonu.Name = "lblAramaIkonu";
            lblAramaIkonu.Size = new Size(26, 24);
            lblAramaIkonu.TabIndex = 0;
            lblAramaIkonu.Text = "";
            lblAramaIkonu.TextAlign = ContentAlignment.MiddleCenter;
            //
            // txtArama
            //
            txtArama.AccessibleDescription = "Konum adını yazıp Enter'a basın; bulunan konum hedef olarak seçilir";
            txtArama.AccessibleName = "Konum ara";
            txtArama.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtArama.BorderStyle = BorderStyle.None;
            txtArama.Font = new Font("Segoe UI", 11F);
            txtArama.Location = new Point(42, 14);
            txtArama.MaxLength = 60;
            txtArama.Name = "txtArama";
            txtArama.PlaceholderText = "Bina, fakülte veya konum ara...";
            txtArama.Size = new Size(340, 20);
            txtArama.TabIndex = 1;
            txtArama.KeyDown += txtArama_KeyDown;
            //
            // btnAra
            //
            btnAra.Anchor = AnchorStyles.Right;
            btnAra.Ikon = "";
            btnAra.Location = new Point(392, 6);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(92, 36);
            btnAra.Stil = Arayuz.ButonStili.Ikincil;
            btnAra.TabIndex = 2;
            btnAra.Text = "Ara";
            toolTip1.SetToolTip(btnAra, "Konumu bul ve hedef olarak seç");
            btnAra.Click += btnAra_Click;
            //
            // panel3
            //
            panel3.Controls.Add(lblHaritaDurumu);
            panel3.Controls.Add(harita);
            panel3.Dock = DockStyle.Fill;
            panel3.KoseYaricapi = 6;
            panel3.Location = new Point(20, 84);
            panel3.Margin = new Padding(8);
            panel3.Name = "panel3";
            panel3.Padding = new Padding(3);
            panel3.Size = new Size(492, 482);
            panel3.TabIndex = 1;
            //
            // lblHaritaDurumu
            //
            lblHaritaDurumu.Dock = DockStyle.Fill;
            lblHaritaDurumu.Font = new Font("Segoe UI", 10.5F);
            lblHaritaDurumu.ForeColor = Color.FromArgb(94, 88, 115);
            lblHaritaDurumu.Location = new Point(3, 3);
            lblHaritaDurumu.Name = "lblHaritaDurumu";
            lblHaritaDurumu.Padding = new Padding(24);
            lblHaritaDurumu.Size = new Size(486, 476);
            lblHaritaDurumu.TabIndex = 0;
            lblHaritaDurumu.Text = "Harita yükleniyor...";
            lblHaritaDurumu.TextAlign = ContentAlignment.MiddleCenter;
            //
            // harita
            //
            harita.AccessibleName = "Kampüs haritası";
            harita.AllowExternalDrop = false;
            harita.CreationProperties = null;
            harita.DefaultBackgroundColor = Color.White;
            harita.Dock = DockStyle.Fill;
            harita.Location = new Point(3, 3);
            harita.Name = "harita";
            harita.Size = new Size(486, 476);
            harita.TabIndex = 1;
            harita.ZoomFactor = 1D;
            //
            // panel4
            //
            panel4.Controls.Add(flpRota);
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(528, 20);
            panel4.Margin = new Padding(8);
            panel4.Name = "panel4";
            panel4.Padding = new Padding(18, 14, 6, 14);
            panel4.Size = new Size(304, 546);
            panel4.TabIndex = 2;
            //
            // flpRota
            //
            flpRota.AutoScroll = true;
            flpRota.Controls.Add(label17);
            flpRota.Controls.Add(label9);
            flpRota.Controls.Add(cmbBaslangic);
            flpRota.Controls.Add(label10);
            flpRota.Controls.Add(cmbHedef);
            flpRota.Controls.Add(label11);
            flpRota.Controls.Add(cmbRotaTercihi);
            flpRota.Controls.Add(lblYontemAciklama);
            flpRota.Controls.Add(btnRotaOlustur);
            flpRota.Controls.Add(btnRotaTemizle);
            flpRota.Controls.Add(pnlAyrac);
            flpRota.Controls.Add(lblOzetBaslik);
            flpRota.Controls.Add(lblDurum);
            flpRota.Controls.Add(lblMesafe);
            flpRota.Controls.Add(lblSure);
            flpRota.Controls.Add(lblErisilebilirlik);
            flpRota.Controls.Add(lblUyarilar);
            flpRota.Controls.Add(lblIpucu);
            flpRota.Dock = DockStyle.Fill;
            flpRota.FlowDirection = FlowDirection.TopDown;
            flpRota.Location = new Point(18, 14);
            flpRota.Name = "flpRota";
            flpRota.Size = new Size(280, 518);
            flpRota.TabIndex = 0;
            flpRota.WrapContents = false;
            //
            // label17
            //
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            label17.ForeColor = Color.FromArgb(30, 26, 46);
            label17.Location = new Point(0, 0);
            label17.Margin = new Padding(0, 0, 0, 4);
            label17.Name = "label17";
            label17.Size = new Size(116, 25);
            label17.TabIndex = 0;
            label17.Text = "Rota Planla";
            //
            // label9
            //
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label9.ForeColor = Color.FromArgb(30, 26, 46);
            label9.Location = new Point(0, 37);
            label9.Margin = new Padding(0, 8, 0, 4);
            label9.Name = "label9";
            label9.Size = new Size(113, 17);
            label9.TabIndex = 1;
            label9.Text = "&Başlangıç noktası";
            //
            // cmbBaslangic
            //
            cmbBaslangic.AccessibleName = "Başlangıç noktası";
            cmbBaslangic.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBaslangic.Font = new Font("Segoe UI", 10.5F);
            cmbBaslangic.IntegralHeight = false;
            cmbBaslangic.Location = new Point(0, 58);
            cmbBaslangic.Margin = new Padding(0, 0, 0, 4);
            cmbBaslangic.MaxDropDownItems = 12;
            cmbBaslangic.Name = "cmbBaslangic";
            cmbBaslangic.Size = new Size(262, 27);
            cmbBaslangic.TabIndex = 2;
            //
            // label10
            //
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label10.ForeColor = Color.FromArgb(30, 26, 46);
            label10.Location = new Point(0, 97);
            label10.Margin = new Padding(0, 8, 0, 4);
            label10.Name = "label10";
            label10.Size = new Size(93, 17);
            label10.TabIndex = 3;
            label10.Text = "&Hedef noktası";
            //
            // cmbHedef
            //
            cmbHedef.AccessibleName = "Hedef noktası";
            cmbHedef.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHedef.Font = new Font("Segoe UI", 10.5F);
            cmbHedef.IntegralHeight = false;
            cmbHedef.Location = new Point(0, 118);
            cmbHedef.Margin = new Padding(0, 0, 0, 4);
            cmbHedef.MaxDropDownItems = 12;
            cmbHedef.Name = "cmbHedef";
            cmbHedef.Size = new Size(262, 27);
            cmbHedef.TabIndex = 4;
            //
            // label11
            //
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label11.ForeColor = Color.FromArgb(30, 26, 46);
            label11.Location = new Point(0, 157);
            label11.Margin = new Padding(0, 8, 0, 4);
            label11.Name = "label11";
            label11.Size = new Size(80, 17);
            label11.TabIndex = 5;
            label11.Text = "Rota &tercihi";
            //
            // cmbRotaTercihi
            //
            cmbRotaTercihi.AccessibleName = "Rota tercihi";
            cmbRotaTercihi.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRotaTercihi.Font = new Font("Segoe UI", 10.5F);
            cmbRotaTercihi.Location = new Point(0, 178);
            cmbRotaTercihi.Margin = new Padding(0, 0, 0, 4);
            cmbRotaTercihi.Name = "cmbRotaTercihi";
            cmbRotaTercihi.Size = new Size(262, 27);
            cmbRotaTercihi.TabIndex = 6;
            cmbRotaTercihi.SelectedIndexChanged += cmbRotaTercihi_SelectedIndexChanged;
            //
            // lblYontemAciklama
            //
            lblYontemAciklama.AutoSize = true;
            lblYontemAciklama.Font = new Font("Segoe UI", 9F);
            lblYontemAciklama.ForeColor = Color.FromArgb(94, 88, 115);
            lblYontemAciklama.Location = new Point(0, 213);
            lblYontemAciklama.Margin = new Padding(0, 4, 0, 10);
            lblYontemAciklama.MaximumSize = new Size(262, 0);
            lblYontemAciklama.Name = "lblYontemAciklama";
            lblYontemAciklama.Size = new Size(0, 15);
            lblYontemAciklama.TabIndex = 7;
            //
            // btnRotaOlustur
            //
            btnRotaOlustur.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            btnRotaOlustur.Ikon = "";
            btnRotaOlustur.Location = new Point(0, 238);
            btnRotaOlustur.Margin = new Padding(0, 0, 0, 6);
            btnRotaOlustur.Name = "btnRotaOlustur";
            btnRotaOlustur.Size = new Size(262, 44);
            btnRotaOlustur.TabIndex = 8;
            btnRotaOlustur.Text = "Rota Oluştur";
            btnRotaOlustur.Click += btnRotaOlustur_Click;
            //
            // btnRotaTemizle
            //
            btnRotaTemizle.Enabled = false;
            btnRotaTemizle.Ikon = "";
            btnRotaTemizle.Location = new Point(0, 288);
            btnRotaTemizle.Margin = new Padding(0, 0, 0, 12);
            btnRotaTemizle.Name = "btnRotaTemizle";
            btnRotaTemizle.Size = new Size(262, 36);
            btnRotaTemizle.Stil = Arayuz.ButonStili.Ikincil;
            btnRotaTemizle.TabIndex = 9;
            btnRotaTemizle.Text = "Rotayı temizle";
            btnRotaTemizle.Click += btnRotaTemizle_Click;
            //
            // pnlAyrac
            //
            pnlAyrac.BackColor = Color.FromArgb(227, 221, 242);
            pnlAyrac.Location = new Point(0, 336);
            pnlAyrac.Margin = new Padding(0, 0, 0, 10);
            pnlAyrac.Name = "pnlAyrac";
            pnlAyrac.Size = new Size(262, 1);
            pnlAyrac.TabIndex = 10;
            //
            // lblOzetBaslik
            //
            lblOzetBaslik.AutoSize = true;
            lblOzetBaslik.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblOzetBaslik.ForeColor = Color.FromArgb(30, 26, 46);
            lblOzetBaslik.Location = new Point(0, 347);
            lblOzetBaslik.Margin = new Padding(0, 0, 0, 4);
            lblOzetBaslik.Name = "lblOzetBaslik";
            lblOzetBaslik.Size = new Size(87, 20);
            lblOzetBaslik.TabIndex = 11;
            lblOzetBaslik.Text = "Rota Özeti";
            //
            // lblDurum
            //
            lblDurum.AutoSize = true;
            lblDurum.ForeColor = Color.FromArgb(94, 88, 115);
            lblDurum.Location = new Point(0, 371);
            lblDurum.Margin = new Padding(0, 0, 0, 6);
            lblDurum.MaximumSize = new Size(262, 0);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(169, 17);
            lblDurum.TabIndex = 12;
            lblDurum.Text = "ℹ Henüz rota oluşturulmadı.";
            //
            // lblMesafe
            //
            lblMesafe.AutoSize = true;
            lblMesafe.ForeColor = Color.FromArgb(30, 26, 46);
            lblMesafe.Location = new Point(0, 394);
            lblMesafe.Margin = new Padding(0, 0, 0, 4);
            lblMesafe.Name = "lblMesafe";
            lblMesafe.Size = new Size(70, 17);
            lblMesafe.TabIndex = 13;
            lblMesafe.Text = "Mesafe: —";
            //
            // lblSure
            //
            lblSure.AutoSize = true;
            lblSure.ForeColor = Color.FromArgb(30, 26, 46);
            lblSure.Location = new Point(0, 415);
            lblSure.Margin = new Padding(0, 0, 0, 4);
            lblSure.Name = "lblSure";
            lblSure.Size = new Size(110, 17);
            lblSure.TabIndex = 14;
            lblSure.Text = "Tahmini süre: —";
            //
            // lblErisilebilirlik
            //
            lblErisilebilirlik.AutoSize = true;
            lblErisilebilirlik.ForeColor = Color.FromArgb(30, 26, 46);
            lblErisilebilirlik.Location = new Point(0, 436);
            lblErisilebilirlik.Margin = new Padding(0, 0, 0, 4);
            lblErisilebilirlik.MaximumSize = new Size(262, 0);
            lblErisilebilirlik.Name = "lblErisilebilirlik";
            lblErisilebilirlik.Size = new Size(75, 17);
            lblErisilebilirlik.TabIndex = 15;
            lblErisilebilirlik.Text = "Merdiven: —";
            //
            // lblUyarilar
            //
            lblUyarilar.AutoSize = true;
            lblUyarilar.Font = new Font("Segoe UI", 9F);
            lblUyarilar.ForeColor = Color.FromArgb(138, 83, 0);
            lblUyarilar.Location = new Point(0, 461);
            lblUyarilar.Margin = new Padding(0, 4, 0, 6);
            lblUyarilar.MaximumSize = new Size(262, 0);
            lblUyarilar.Name = "lblUyarilar";
            lblUyarilar.Size = new Size(0, 15);
            lblUyarilar.TabIndex = 16;
            //
            // lblIpucu
            //
            lblIpucu.AutoSize = true;
            lblIpucu.Font = new Font("Segoe UI", 8.25F);
            lblIpucu.ForeColor = Color.FromArgb(94, 88, 115);
            lblIpucu.Location = new Point(0, 482);
            lblIpucu.Margin = new Padding(0, 4, 0, 0);
            lblIpucu.MaximumSize = new Size(262, 0);
            lblIpucu.Name = "lblIpucu";
            lblIpucu.Size = new Size(254, 26);
            lblIpucu.TabIndex = 17;
            lblIpucu.Text = "İpucu: Haritadaki mor noktalara tıklayarak hedefi doğrudan seçebilirsiniz.";
            //
            // FrmAnaSayfa
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(247, 245, 252);
            ClientSize = new Size(1100, 640);
            Controls.Add(tlpIcerik);
            Controls.Add(kenarMenu);
            Controls.Add(pnlTitleBar);
            Font = new Font("Segoe UI", 9.75F);
            FormBorderStyle = FormBorderStyle.None;
            MinimumSize = new Size(980, 600);
            Name = "FrmAnaSayfa";
            Padding = new Padding(5);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AccessMap – Kampüs Haritası";
            Shown += FrmAnaSayfa_Shown;
            pnlTitleBar.ResumeLayout(false);
            tlpIcerik.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)harita).EndInit();
            panel4.ResumeLayout(false);
            flpRota.ResumeLayout(false);
            flpRota.PerformLayout();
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
        private TableLayoutPanel tlpIcerik;
        private Arayuz.KartPanel panel2;
        private Label lblAramaIkonu;
        private TextBox txtArama;
        private Arayuz.YuvarlakButon btnAra;
        private Arayuz.KartPanel panel3;
        private Label lblHaritaDurumu;
        private Microsoft.Web.WebView2.WinForms.WebView2 harita;
        private Arayuz.KartPanel panel4;
        private FlowLayoutPanel flpRota;
        private Label label17;
        private Label label9;
        private ComboBox cmbBaslangic;
        private Label label10;
        private ComboBox cmbHedef;
        private Label label11;
        private ComboBox cmbRotaTercihi;
        private Label lblYontemAciklama;
        private Arayuz.YuvarlakButon btnRotaOlustur;
        private Arayuz.YuvarlakButon btnRotaTemizle;
        private Panel pnlAyrac;
        private Label lblOzetBaslik;
        private Label lblDurum;
        private Label lblMesafe;
        private Label lblSure;
        private Label lblErisilebilirlik;
        private Label lblUyarilar;
        private Label lblIpucu;
        private ToolTip toolTip1;
    }
}
