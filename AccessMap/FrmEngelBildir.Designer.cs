namespace AccessMap
{
    partial class FrmEngelBildir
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
            label2 = new Label();
            btnMinimize = new Arayuz.YuvarlakButon();
            btnMaximize = new Arayuz.YuvarlakButon();
            btnClose = new Arayuz.YuvarlakButon();
            pnlBaslikCizgisi = new Panel();
            kenarMenu = new KenarMenu();
            tlpIcerik = new TableLayoutPanel();
            panel4 = new Arayuz.KartPanel();
            flpForm = new FlowLayoutPanel();
            label17 = new Label();
            label9 = new Label();
            cmbEngelTuru = new ComboBox();
            label10 = new Label();
            cmbAciliyet = new ComboBox();
            label11 = new Label();
            cmbKonum = new ComboBox();
            lblSecilenNokta = new Label();
            label12 = new Label();
            pnlAciklama = new Arayuz.KartPanel();
            richTextBox1 = new RichTextBox();
            lblKarakter = new Label();
            label13 = new Label();
            pnlFotograf = new Panel();
            picFotograf = new PictureBox();
            btnFotografSec = new Arayuz.YuvarlakButon();
            btnFotografSil = new Arayuz.YuvarlakButon();
            lblHata = new Label();
            btnGonder = new Arayuz.YuvarlakButon();
            panel2 = new Arayuz.KartPanel();
            lblHaritaDurumu = new Label();
            haritaSecim = new Microsoft.Web.WebView2.WinForms.WebView2();
            pnlHaritaBaslik = new Panel();
            label4 = new Label();
            label5 = new Label();
            toolTip1 = new ToolTip(components);
            pnlTitleBar.SuspendLayout();
            tlpIcerik.SuspendLayout();
            panel4.SuspendLayout();
            flpForm.SuspendLayout();
            pnlAciklama.SuspendLayout();
            pnlFotograf.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picFotograf).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)haritaSecim).BeginInit();
            pnlHaritaBaslik.SuspendLayout();
            SuspendLayout();
            //
            // pnlTitleBar
            //
            pnlTitleBar.BackColor = Color.White;
            pnlTitleBar.Controls.Add(label2);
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
            // label2
            //
            label2.Dock = DockStyle.Left;
            label2.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(90, 47, 194);
            label2.Location = new Point(0, 0);
            label2.Name = "label2";
            label2.Padding = new Padding(16, 0, 0, 0);
            label2.Size = new Size(320, 43);
            label2.TabIndex = 0;
            label2.Text = "AccessMap · Engel Bildir";
            label2.TextAlign = ContentAlignment.MiddleLeft;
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
            kenarMenu.AktifSayfa = MenuSayfasi.EngelBildir;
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
            tlpIcerik.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 430F));
            tlpIcerik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpIcerik.Controls.Add(panel4, 0, 0);
            tlpIcerik.Controls.Add(panel2, 1, 0);
            tlpIcerik.Dock = DockStyle.Fill;
            tlpIcerik.Location = new Point(235, 49);
            tlpIcerik.Name = "tlpIcerik";
            tlpIcerik.Padding = new Padding(12);
            tlpIcerik.RowCount = 1;
            tlpIcerik.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpIcerik.Size = new Size(860, 586);
            tlpIcerik.TabIndex = 2;
            //
            // panel4
            //
            panel4.Controls.Add(flpForm);
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(20, 20);
            panel4.Margin = new Padding(8);
            panel4.Name = "panel4";
            panel4.Padding = new Padding(20, 14, 6, 14);
            panel4.Size = new Size(384, 546);
            panel4.TabIndex = 0;
            //
            // flpForm
            //
            flpForm.AutoScroll = true;
            flpForm.Controls.Add(label17);
            flpForm.Controls.Add(label9);
            flpForm.Controls.Add(cmbEngelTuru);
            flpForm.Controls.Add(label10);
            flpForm.Controls.Add(cmbAciliyet);
            flpForm.Controls.Add(label11);
            flpForm.Controls.Add(cmbKonum);
            flpForm.Controls.Add(lblSecilenNokta);
            flpForm.Controls.Add(label12);
            flpForm.Controls.Add(pnlAciklama);
            flpForm.Controls.Add(lblKarakter);
            flpForm.Controls.Add(label13);
            flpForm.Controls.Add(pnlFotograf);
            flpForm.Controls.Add(lblHata);
            flpForm.Controls.Add(btnGonder);
            flpForm.Dock = DockStyle.Fill;
            flpForm.FlowDirection = FlowDirection.TopDown;
            flpForm.Location = new Point(20, 14);
            flpForm.Name = "flpForm";
            flpForm.Size = new Size(358, 518);
            flpForm.TabIndex = 0;
            flpForm.WrapContents = false;
            //
            // label17
            //
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            label17.ForeColor = Color.FromArgb(30, 26, 46);
            label17.Location = new Point(0, 0);
            label17.Margin = new Padding(0, 0, 0, 2);
            label17.Name = "label17";
            label17.Size = new Size(117, 25);
            label17.TabIndex = 0;
            label17.Text = "Engel Bildir";
            //
            // label9
            //
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label9.ForeColor = Color.FromArgb(30, 26, 46);
            label9.Location = new Point(0, 35);
            label9.Margin = new Padding(0, 8, 0, 4);
            label9.Name = "label9";
            label9.Size = new Size(70, 17);
            label9.TabIndex = 1;
            label9.Text = "Engel &türü";
            //
            // cmbEngelTuru
            //
            cmbEngelTuru.AccessibleName = "Engel türü";
            cmbEngelTuru.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEngelTuru.Font = new Font("Segoe UI", 10.5F);
            cmbEngelTuru.Location = new Point(0, 56);
            cmbEngelTuru.Margin = new Padding(0, 0, 0, 4);
            cmbEngelTuru.Name = "cmbEngelTuru";
            cmbEngelTuru.Size = new Size(336, 27);
            cmbEngelTuru.TabIndex = 2;
            //
            // label10
            //
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label10.ForeColor = Color.FromArgb(30, 26, 46);
            label10.Location = new Point(0, 95);
            label10.Margin = new Padding(0, 8, 0, 4);
            label10.Name = "label10";
            label10.Size = new Size(105, 17);
            label10.TabIndex = 3;
            label10.Text = "&Aciliyet durumu";
            //
            // cmbAciliyet
            //
            cmbAciliyet.AccessibleName = "Aciliyet durumu";
            cmbAciliyet.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAciliyet.Font = new Font("Segoe UI", 10.5F);
            cmbAciliyet.Location = new Point(0, 116);
            cmbAciliyet.Margin = new Padding(0, 0, 0, 4);
            cmbAciliyet.Name = "cmbAciliyet";
            cmbAciliyet.Size = new Size(336, 27);
            cmbAciliyet.TabIndex = 4;
            //
            // label11
            //
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label11.ForeColor = Color.FromArgb(30, 26, 46);
            label11.Location = new Point(0, 155);
            label11.Margin = new Padding(0, 8, 0, 4);
            label11.Name = "label11";
            label11.Size = new Size(163, 17);
            label11.TabIndex = 5;
            label11.Text = "Yakındaki &kampüs konumu";
            //
            // cmbKonum
            //
            cmbKonum.AccessibleDescription = "Haritada nokta işaretlediğinizde en yakın konum otomatik seçilir";
            cmbKonum.AccessibleName = "Yakındaki kampüs konumu";
            cmbKonum.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKonum.Font = new Font("Segoe UI", 10.5F);
            cmbKonum.IntegralHeight = false;
            cmbKonum.Location = new Point(0, 176);
            cmbKonum.Margin = new Padding(0, 0, 0, 4);
            cmbKonum.MaxDropDownItems = 12;
            cmbKonum.Name = "cmbKonum";
            cmbKonum.Size = new Size(336, 27);
            cmbKonum.TabIndex = 6;
            cmbKonum.SelectedIndexChanged += cmbKonum_SelectedIndexChanged;
            //
            // lblSecilenNokta
            //
            lblSecilenNokta.AutoSize = true;
            lblSecilenNokta.Font = new Font("Segoe UI", 9F);
            lblSecilenNokta.ForeColor = Color.FromArgb(138, 83, 0);
            lblSecilenNokta.Location = new Point(0, 211);
            lblSecilenNokta.Margin = new Padding(0, 4, 0, 4);
            lblSecilenNokta.MaximumSize = new Size(336, 0);
            lblSecilenNokta.Name = "lblSecilenNokta";
            lblSecilenNokta.Size = new Size(254, 15);
            lblSecilenNokta.TabIndex = 7;
            lblSecilenNokta.Text = "⚠ Haritaya tıklayarak engelin yerini işaretleyin.";
            //
            // label12
            //
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label12.ForeColor = Color.FromArgb(30, 26, 46);
            label12.Location = new Point(0, 238);
            label12.Margin = new Padding(0, 8, 0, 4);
            label12.Name = "label12";
            label12.Size = new Size(62, 17);
            label12.TabIndex = 8;
            label12.Text = "A&çıklama";
            //
            // pnlAciklama
            //
            pnlAciklama.Controls.Add(richTextBox1);
            pnlAciklama.KoseYaricapi = 6;
            pnlAciklama.Location = new Point(0, 259);
            pnlAciklama.Margin = new Padding(0);
            pnlAciklama.Name = "pnlAciklama";
            pnlAciklama.Padding = new Padding(8, 6, 4, 6);
            pnlAciklama.Size = new Size(336, 76);
            pnlAciklama.TabIndex = 9;
            //
            // richTextBox1
            //
            richTextBox1.AccessibleDescription = "Engeli 10 ile 300 karakter arasında açıklayın";
            richTextBox1.AccessibleName = "Açıklama";
            richTextBox1.BorderStyle = BorderStyle.None;
            richTextBox1.DetectUrls = false;
            richTextBox1.Dock = DockStyle.Fill;
            richTextBox1.Font = new Font("Segoe UI", 10F);
            richTextBox1.Location = new Point(8, 6);
            richTextBox1.MaxLength = 300;
            richTextBox1.Name = "richTextBox1";
            richTextBox1.ScrollBars = RichTextBoxScrollBars.Vertical;
            richTextBox1.Size = new Size(324, 64);
            richTextBox1.TabIndex = 0;
            richTextBox1.Text = "";
            richTextBox1.TextChanged += richTextBox1_TextChanged;
            //
            // lblKarakter
            //
            lblKarakter.Font = new Font("Segoe UI", 8.25F);
            lblKarakter.ForeColor = Color.FromArgb(94, 88, 115);
            lblKarakter.Location = new Point(0, 337);
            lblKarakter.Margin = new Padding(0, 2, 0, 0);
            lblKarakter.Name = "lblKarakter";
            lblKarakter.Size = new Size(336, 16);
            lblKarakter.TabIndex = 10;
            lblKarakter.Text = "0 / 300 karakter (en az 10)";
            lblKarakter.TextAlign = ContentAlignment.MiddleRight;
            //
            // label13
            //
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label13.ForeColor = Color.FromArgb(30, 26, 46);
            label13.Location = new Point(0, 361);
            label13.Margin = new Padding(0, 8, 0, 4);
            label13.Name = "label13";
            label13.Size = new Size(152, 17);
            label13.TabIndex = 11;
            label13.Text = "Fotoğraf (isteğe bağlı)";
            //
            // pnlFotograf
            //
            pnlFotograf.Controls.Add(picFotograf);
            pnlFotograf.Controls.Add(btnFotografSec);
            pnlFotograf.Controls.Add(btnFotografSil);
            pnlFotograf.Location = new Point(0, 382);
            pnlFotograf.Margin = new Padding(0, 0, 0, 4);
            pnlFotograf.Name = "pnlFotograf";
            pnlFotograf.Size = new Size(336, 76);
            pnlFotograf.TabIndex = 12;
            //
            // picFotograf
            //
            picFotograf.AccessibleName = "Seçilen fotoğrafın önizlemesi";
            picFotograf.BackColor = Color.FromArgb(247, 245, 252);
            picFotograf.BorderStyle = BorderStyle.FixedSingle;
            picFotograf.Location = new Point(0, 0);
            picFotograf.Name = "picFotograf";
            picFotograf.Size = new Size(110, 76);
            picFotograf.SizeMode = PictureBoxSizeMode.Zoom;
            picFotograf.TabIndex = 0;
            picFotograf.TabStop = false;
            //
            // btnFotografSec
            //
            btnFotografSec.Ikon = "";
            btnFotografSec.Location = new Point(122, 0);
            btnFotografSec.Name = "btnFotografSec";
            btnFotografSec.Size = new Size(214, 36);
            btnFotografSec.Stil = Arayuz.ButonStili.Ikincil;
            btnFotografSec.TabIndex = 1;
            btnFotografSec.Text = "Fotoğraf Seç";
            toolTip1.SetToolTip(btnFotografSec, "JPG veya PNG, en fazla 5 MB");
            btnFotografSec.Click += btnFotografSec_Click;
            //
            // btnFotografSil
            //
            btnFotografSil.Enabled = false;
            btnFotografSil.Ikon = "";
            btnFotografSil.Location = new Point(122, 40);
            btnFotografSil.Name = "btnFotografSil";
            btnFotografSil.Size = new Size(214, 36);
            btnFotografSil.Stil = Arayuz.ButonStili.Tehlike;
            btnFotografSil.TabIndex = 2;
            btnFotografSil.Text = "Fotoğrafı Kaldır";
            btnFotografSil.Click += btnFotografSil_Click;
            //
            // lblHata
            //
            lblHata.AutoSize = true;
            lblHata.ForeColor = Color.FromArgb(180, 35, 24);
            lblHata.Location = new Point(0, 466);
            lblHata.Margin = new Padding(0, 4, 0, 4);
            lblHata.MaximumSize = new Size(336, 0);
            lblHata.Name = "lblHata";
            lblHata.Size = new Size(0, 17);
            lblHata.TabIndex = 13;
            lblHata.Visible = false;
            //
            // btnGonder
            //
            btnGonder.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            btnGonder.Ikon = "";
            btnGonder.Location = new Point(0, 470);
            btnGonder.Margin = new Padding(0, 6, 0, 4);
            btnGonder.Name = "btnGonder";
            btnGonder.Size = new Size(336, 44);
            btnGonder.TabIndex = 14;
            btnGonder.Text = "Bildirimi Gönder";
            btnGonder.Click += btnGonder_Click;
            //
            // panel2
            //
            panel2.Controls.Add(lblHaritaDurumu);
            panel2.Controls.Add(haritaSecim);
            panel2.Controls.Add(pnlHaritaBaslik);
            panel2.Dock = DockStyle.Fill;
            panel2.KoseYaricapi = 6;
            panel2.Location = new Point(420, 20);
            panel2.Margin = new Padding(8);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(3);
            panel2.Size = new Size(420, 546);
            panel2.TabIndex = 1;
            //
            // lblHaritaDurumu
            //
            lblHaritaDurumu.Dock = DockStyle.Fill;
            lblHaritaDurumu.Font = new Font("Segoe UI", 10.5F);
            lblHaritaDurumu.ForeColor = Color.FromArgb(94, 88, 115);
            lblHaritaDurumu.Location = new Point(3, 71);
            lblHaritaDurumu.Name = "lblHaritaDurumu";
            lblHaritaDurumu.Padding = new Padding(24);
            lblHaritaDurumu.Size = new Size(414, 472);
            lblHaritaDurumu.TabIndex = 0;
            lblHaritaDurumu.Text = "Harita yükleniyor...";
            lblHaritaDurumu.TextAlign = ContentAlignment.MiddleCenter;
            //
            // haritaSecim
            //
            haritaSecim.AccessibleName = "Engel konumu seçim haritası";
            haritaSecim.AllowExternalDrop = false;
            haritaSecim.CreationProperties = null;
            haritaSecim.DefaultBackgroundColor = Color.White;
            haritaSecim.Dock = DockStyle.Fill;
            haritaSecim.Location = new Point(3, 71);
            haritaSecim.Name = "haritaSecim";
            haritaSecim.Size = new Size(414, 472);
            haritaSecim.TabIndex = 1;
            haritaSecim.ZoomFactor = 1D;
            //
            // pnlHaritaBaslik
            //
            pnlHaritaBaslik.Controls.Add(label4);
            pnlHaritaBaslik.Controls.Add(label5);
            pnlHaritaBaslik.Dock = DockStyle.Top;
            pnlHaritaBaslik.Location = new Point(3, 3);
            pnlHaritaBaslik.Name = "pnlHaritaBaslik";
            pnlHaritaBaslik.Padding = new Padding(16, 12, 16, 8);
            pnlHaritaBaslik.Size = new Size(414, 78);
            pnlHaritaBaslik.TabIndex = 2;
            //
            // label4
            //
            label4.Dock = DockStyle.Top;
            label4.ForeColor = Color.FromArgb(94, 88, 115);
            label4.Location = new Point(16, 37);
            label4.Name = "label4";
            label4.Size = new Size(382, 26);
            label4.TabIndex = 1;
            label4.Text = "Haritaya tıklayarak engelin yerini işaretleyin.";
            //
            // label5
            //
            label5.Dock = DockStyle.Top;
            label5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(30, 26, 46);
            label5.Location = new Point(16, 12);
            label5.Name = "label5";
            label5.Size = new Size(382, 30);
            label5.TabIndex = 0;
            label5.Text = "Konum Seçimi";
            //
            // FrmEngelBildir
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
            Name = "FrmEngelBildir";
            Padding = new Padding(5);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AccessMap – Engel Bildir";
            FormClosed += FrmEngelBildir_FormClosed;
            Shown += FrmEngelBildir_Shown;
            pnlTitleBar.ResumeLayout(false);
            tlpIcerik.ResumeLayout(false);
            panel4.ResumeLayout(false);
            flpForm.ResumeLayout(false);
            flpForm.PerformLayout();
            pnlAciklama.ResumeLayout(false);
            pnlFotograf.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picFotograf).EndInit();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)haritaSecim).EndInit();
            pnlHaritaBaslik.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTitleBar;
        private Label label2;
        private Arayuz.YuvarlakButon btnMinimize;
        private Arayuz.YuvarlakButon btnMaximize;
        private Arayuz.YuvarlakButon btnClose;
        private Panel pnlBaslikCizgisi;
        private KenarMenu kenarMenu;
        private TableLayoutPanel tlpIcerik;
        private Arayuz.KartPanel panel4;
        private FlowLayoutPanel flpForm;
        private Label label17;
        private Label label9;
        private ComboBox cmbEngelTuru;
        private Label label10;
        private ComboBox cmbAciliyet;
        private Label label11;
        private ComboBox cmbKonum;
        private Label lblSecilenNokta;
        private Label label12;
        private Arayuz.KartPanel pnlAciklama;
        private RichTextBox richTextBox1;
        private Label lblKarakter;
        private Label label13;
        private Panel pnlFotograf;
        private PictureBox picFotograf;
        private Arayuz.YuvarlakButon btnFotografSec;
        private Arayuz.YuvarlakButon btnFotografSil;
        private Label lblHata;
        private Arayuz.YuvarlakButon btnGonder;
        private Arayuz.KartPanel panel2;
        private Label lblHaritaDurumu;
        private Microsoft.Web.WebView2.WinForms.WebView2 haritaSecim;
        private Panel pnlHaritaBaslik;
        private Label label4;
        private Label label5;
        private ToolTip toolTip1;
    }
}
