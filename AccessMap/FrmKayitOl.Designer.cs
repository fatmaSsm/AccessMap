namespace AccessMap
{
    partial class FrmKayitOl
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmKayitOl));
            pnlTitleBar = new Panel();
            label2 = new Label();
            btnMinimize = new Arayuz.YuvarlakButon();
            btnMaximize = new Arayuz.YuvarlakButon();
            btnClose = new Arayuz.YuvarlakButon();
            pnlBaslikCizgisi = new Panel();
            tlpGovde = new TableLayoutPanel();
            panel2 = new Panel();
            pnlForm = new Panel();
            label6 = new Label();
            label9 = new Label();
            label7 = new Label();
            pnlAdSoyad = new Arayuz.KartPanel();
            txtAdSoyad = new TextBox();
            label8 = new Label();
            pnlEmail = new Arayuz.KartPanel();
            txtEmail = new TextBox();
            label1 = new Label();
            pnlSifre = new Arayuz.KartPanel();
            txtSifre = new TextBox();
            lblSifreKurali = new Label();
            label3 = new Label();
            pnlSifreTekrar = new Arayuz.KartPanel();
            txtSifreTekrar = new TextBox();
            lblHata = new Label();
            btnKayitOl = new Arayuz.YuvarlakButon();
            btnGirisDon = new Arayuz.YuvarlakButon();
            pnlSag = new Panel();
            pictureBox1 = new PictureBox();
            toolTip1 = new ToolTip(components);
            pnlTitleBar.SuspendLayout();
            tlpGovde.SuspendLayout();
            panel2.SuspendLayout();
            pnlForm.SuspendLayout();
            pnlAdSoyad.SuspendLayout();
            pnlEmail.SuspendLayout();
            pnlSifre.SuspendLayout();
            pnlSifreTekrar.SuspendLayout();
            pnlSag.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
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
            label2.Size = new Size(260, 43);
            label2.TabIndex = 0;
            label2.Text = "AccessMap · Hesap Oluştur";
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
            // tlpGovde
            //
            tlpGovde.ColumnCount = 2;
            tlpGovde.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpGovde.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpGovde.Controls.Add(panel2, 0, 0);
            tlpGovde.Controls.Add(pnlSag, 1, 0);
            tlpGovde.Dock = DockStyle.Fill;
            tlpGovde.Location = new Point(5, 49);
            tlpGovde.Name = "tlpGovde";
            tlpGovde.RowCount = 1;
            tlpGovde.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpGovde.Size = new Size(1090, 586);
            tlpGovde.TabIndex = 1;
            //
            // panel2
            //
            panel2.BackColor = Color.White;
            panel2.Controls.Add(pnlForm);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 0);
            panel2.Margin = new Padding(0);
            panel2.Name = "panel2";
            panel2.Size = new Size(545, 586);
            panel2.TabIndex = 0;
            //
            // pnlForm
            //
            pnlForm.Anchor = AnchorStyles.None;
            pnlForm.Controls.Add(label6);
            pnlForm.Controls.Add(label9);
            pnlForm.Controls.Add(label7);
            pnlForm.Controls.Add(pnlAdSoyad);
            pnlForm.Controls.Add(label8);
            pnlForm.Controls.Add(pnlEmail);
            pnlForm.Controls.Add(label1);
            pnlForm.Controls.Add(pnlSifre);
            pnlForm.Controls.Add(lblSifreKurali);
            pnlForm.Controls.Add(label3);
            pnlForm.Controls.Add(pnlSifreTekrar);
            pnlForm.Controls.Add(lblHata);
            pnlForm.Controls.Add(btnKayitOl);
            pnlForm.Controls.Add(btnGirisDon);
            pnlForm.Location = new Point(92, 33);
            pnlForm.Name = "pnlForm";
            pnlForm.Size = new Size(360, 520);
            pnlForm.TabIndex = 0;
            //
            // label6
            //
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(30, 26, 46);
            label6.Location = new Point(-4, 0);
            label6.Name = "label6";
            label6.Size = new Size(227, 41);
            label6.TabIndex = 0;
            label6.Text = "Hesap Oluştur";
            //
            // label9
            //
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10.5F);
            label9.ForeColor = Color.FromArgb(94, 88, 115);
            label9.Location = new Point(0, 52);
            label9.Name = "label9";
            label9.Size = new Size(285, 19);
            label9.TabIndex = 1;
            label9.Text = "AccessMap'e katılmak için bilgilerinizi girin.";
            //
            // label7
            //
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label7.ForeColor = Color.FromArgb(30, 26, 46);
            label7.Location = new Point(0, 84);
            label7.Name = "label7";
            label7.Size = new Size(63, 17);
            label7.TabIndex = 2;
            label7.Text = "&Ad Soyad";
            //
            // pnlAdSoyad
            //
            pnlAdSoyad.Controls.Add(txtAdSoyad);
            pnlAdSoyad.KoseYaricapi = 6;
            pnlAdSoyad.Location = new Point(0, 106);
            pnlAdSoyad.Name = "pnlAdSoyad";
            pnlAdSoyad.Padding = new Padding(10, 8, 10, 6);
            pnlAdSoyad.Size = new Size(360, 38);
            pnlAdSoyad.TabIndex = 3;
            //
            // txtAdSoyad
            //
            txtAdSoyad.AccessibleName = "Ad soyad";
            txtAdSoyad.BorderStyle = BorderStyle.None;
            txtAdSoyad.Dock = DockStyle.Fill;
            txtAdSoyad.Font = new Font("Segoe UI", 11F);
            txtAdSoyad.Location = new Point(10, 8);
            txtAdSoyad.MaxLength = 80;
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.PlaceholderText = "Adınız ve soyadınız";
            txtAdSoyad.Size = new Size(340, 20);
            txtAdSoyad.TabIndex = 0;
            //
            // label8
            //
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label8.ForeColor = Color.FromArgb(30, 26, 46);
            label8.Location = new Point(0, 156);
            label8.Name = "label8";
            label8.Size = new Size(52, 17);
            label8.TabIndex = 4;
            label8.Text = "&E-posta";
            //
            // pnlEmail
            //
            pnlEmail.Controls.Add(txtEmail);
            pnlEmail.KoseYaricapi = 6;
            pnlEmail.Location = new Point(0, 178);
            pnlEmail.Name = "pnlEmail";
            pnlEmail.Padding = new Padding(10, 8, 10, 6);
            pnlEmail.Size = new Size(360, 38);
            pnlEmail.TabIndex = 5;
            //
            // txtEmail
            //
            txtEmail.AccessibleName = "E-posta adresi";
            txtEmail.BorderStyle = BorderStyle.None;
            txtEmail.Dock = DockStyle.Fill;
            txtEmail.Font = new Font("Segoe UI", 11F);
            txtEmail.Location = new Point(10, 8);
            txtEmail.MaxLength = 120;
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "ornek@posta.mu.edu.tr";
            txtEmail.Size = new Size(340, 20);
            txtEmail.TabIndex = 0;
            //
            // label1
            //
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(30, 26, 46);
            label1.Location = new Point(0, 228);
            label1.Name = "label1";
            label1.Size = new Size(44, 17);
            label1.TabIndex = 6;
            label1.Text = "&Parola";
            //
            // pnlSifre
            //
            pnlSifre.Controls.Add(txtSifre);
            pnlSifre.KoseYaricapi = 6;
            pnlSifre.Location = new Point(0, 250);
            pnlSifre.Name = "pnlSifre";
            pnlSifre.Padding = new Padding(10, 8, 10, 6);
            pnlSifre.Size = new Size(360, 38);
            pnlSifre.TabIndex = 7;
            //
            // txtSifre
            //
            txtSifre.AccessibleDescription = "En az 8 karakter, en az bir harf ve bir rakam";
            txtSifre.AccessibleName = "Parola";
            txtSifre.BorderStyle = BorderStyle.None;
            txtSifre.Dock = DockStyle.Fill;
            txtSifre.Font = new Font("Segoe UI", 11F);
            txtSifre.Location = new Point(10, 8);
            txtSifre.MaxLength = 64;
            txtSifre.Name = "txtSifre";
            txtSifre.PlaceholderText = "En az 8 karakter";
            txtSifre.Size = new Size(340, 20);
            txtSifre.TabIndex = 0;
            txtSifre.UseSystemPasswordChar = true;
            //
            // lblSifreKurali
            //
            lblSifreKurali.AutoSize = true;
            lblSifreKurali.Font = new Font("Segoe UI", 8.25F);
            lblSifreKurali.ForeColor = Color.FromArgb(94, 88, 115);
            lblSifreKurali.Location = new Point(0, 292);
            lblSifreKurali.Name = "lblSifreKurali";
            lblSifreKurali.Size = new Size(243, 13);
            lblSifreKurali.TabIndex = 8;
            lblSifreKurali.Text = "En az 8 karakter; en az bir harf ve bir rakam içermeli.";
            //
            // label3
            //
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(30, 26, 46);
            label3.Location = new Point(0, 318);
            label3.Name = "label3";
            label3.Size = new Size(88, 17);
            label3.TabIndex = 9;
            label3.Text = "Parola &tekrar";
            //
            // pnlSifreTekrar
            //
            pnlSifreTekrar.Controls.Add(txtSifreTekrar);
            pnlSifreTekrar.KoseYaricapi = 6;
            pnlSifreTekrar.Location = new Point(0, 340);
            pnlSifreTekrar.Name = "pnlSifreTekrar";
            pnlSifreTekrar.Padding = new Padding(10, 8, 10, 6);
            pnlSifreTekrar.Size = new Size(360, 38);
            pnlSifreTekrar.TabIndex = 10;
            //
            // txtSifreTekrar
            //
            txtSifreTekrar.AccessibleName = "Parola tekrar";
            txtSifreTekrar.BorderStyle = BorderStyle.None;
            txtSifreTekrar.Dock = DockStyle.Fill;
            txtSifreTekrar.Font = new Font("Segoe UI", 11F);
            txtSifreTekrar.Location = new Point(10, 8);
            txtSifreTekrar.MaxLength = 64;
            txtSifreTekrar.Name = "txtSifreTekrar";
            txtSifreTekrar.PlaceholderText = "Parolanızı tekrar girin";
            txtSifreTekrar.Size = new Size(340, 20);
            txtSifreTekrar.TabIndex = 0;
            txtSifreTekrar.UseSystemPasswordChar = true;
            //
            // lblHata
            //
            lblHata.ForeColor = Color.FromArgb(180, 35, 24);
            lblHata.Location = new Point(0, 384);
            lblHata.Name = "lblHata";
            lblHata.Size = new Size(360, 36);
            lblHata.TabIndex = 11;
            lblHata.Visible = false;
            //
            // btnKayitOl
            //
            btnKayitOl.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            btnKayitOl.Location = new Point(0, 424);
            btnKayitOl.Name = "btnKayitOl";
            btnKayitOl.Size = new Size(360, 44);
            btnKayitOl.TabIndex = 12;
            btnKayitOl.Text = "Kayıt Ol";
            btnKayitOl.Click += btnKayitOl_Click;
            //
            // btnGirisDon
            //
            btnGirisDon.Location = new Point(0, 474);
            btnGirisDon.Name = "btnGirisDon";
            btnGirisDon.Size = new Size(360, 40);
            btnGirisDon.Stil = Arayuz.ButonStili.Baglanti;
            btnGirisDon.TabIndex = 13;
            btnGirisDon.Text = "Zaten hesabın var mı? Giriş yap";
            btnGirisDon.Click += btnGirisDon_Click;
            //
            // pnlSag
            //
            pnlSag.BackColor = Color.FromArgb(247, 245, 252);
            pnlSag.Controls.Add(pictureBox1);
            pnlSag.Dock = DockStyle.Fill;
            pnlSag.Location = new Point(545, 0);
            pnlSag.Margin = new Padding(0);
            pnlSag.Name = "pnlSag";
            pnlSag.Padding = new Padding(32, 24, 32, 24);
            pnlSag.Size = new Size(545, 586);
            pnlSag.TabIndex = 1;
            //
            // pictureBox1
            //
            pictureBox1.AccessibleName = "AccessMap tanıtım görseli";
            pictureBox1.AccessibleRole = AccessibleRole.Graphic;
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(32, 24);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(481, 538);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            //
            // FrmKayitOl
            //
            AcceptButton = btnKayitOl;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(247, 245, 252);
            ClientSize = new Size(1100, 640);
            Controls.Add(tlpGovde);
            Controls.Add(pnlTitleBar);
            Font = new Font("Segoe UI", 9.75F);
            FormBorderStyle = FormBorderStyle.None;
            MinimumSize = new Size(900, 600);
            Name = "FrmKayitOl";
            Padding = new Padding(5);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AccessMap – Hesap Oluştur";
            pnlTitleBar.ResumeLayout(false);
            tlpGovde.ResumeLayout(false);
            panel2.ResumeLayout(false);
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            pnlAdSoyad.ResumeLayout(false);
            pnlAdSoyad.PerformLayout();
            pnlEmail.ResumeLayout(false);
            pnlEmail.PerformLayout();
            pnlSifre.ResumeLayout(false);
            pnlSifre.PerformLayout();
            pnlSifreTekrar.ResumeLayout(false);
            pnlSifreTekrar.PerformLayout();
            pnlSag.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTitleBar;
        private Label label2;
        private Arayuz.YuvarlakButon btnMinimize;
        private Arayuz.YuvarlakButon btnMaximize;
        private Arayuz.YuvarlakButon btnClose;
        private Panel pnlBaslikCizgisi;
        private TableLayoutPanel tlpGovde;
        private Panel panel2;
        private Panel pnlForm;
        private Label label6;
        private Label label9;
        private Label label7;
        private Arayuz.KartPanel pnlAdSoyad;
        private TextBox txtAdSoyad;
        private Label label8;
        private Arayuz.KartPanel pnlEmail;
        private TextBox txtEmail;
        private Label label1;
        private Arayuz.KartPanel pnlSifre;
        private TextBox txtSifre;
        private Label lblSifreKurali;
        private Label label3;
        private Arayuz.KartPanel pnlSifreTekrar;
        private TextBox txtSifreTekrar;
        private Label lblHata;
        private Arayuz.YuvarlakButon btnKayitOl;
        private Arayuz.YuvarlakButon btnGirisDon;
        private Panel pnlSag;
        private PictureBox pictureBox1;
        private ToolTip toolTip1;
    }
}
