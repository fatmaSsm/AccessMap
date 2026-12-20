namespace AccessMap
{
    partial class FrmGiris
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmGiris));
            pnlTitleBar = new Panel();
            label2 = new Label();
            btnMinimize = new Arayuz.YuvarlakButon();
            btnMaximize = new Arayuz.YuvarlakButon();
            btnClose = new Arayuz.YuvarlakButon();
            pnlBaslikCizgisi = new Panel();
            tlpGovde = new TableLayoutPanel();
            pnlSol = new Panel();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            pnlForm = new Panel();
            label6 = new Label();
            label9 = new Label();
            label7 = new Label();
            pnlEmail = new Arayuz.KartPanel();
            txtEmail = new TextBox();
            label8 = new Label();
            pnlSifre = new Arayuz.KartPanel();
            txtSifre = new TextBox();
            chkSifreGoster = new CheckBox();
            lblHata = new Label();
            btnGiris = new Arayuz.YuvarlakButon();
            btnHesapOlustur = new Arayuz.YuvarlakButon();
            label5 = new Label();
            toolTip1 = new ToolTip(components);
            pnlTitleBar.SuspendLayout();
            tlpGovde.SuspendLayout();
            pnlSol.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            pnlForm.SuspendLayout();
            pnlEmail.SuspendLayout();
            pnlSifre.SuspendLayout();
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
            label2.Size = new Size(220, 43);
            label2.TabIndex = 0;
            label2.Text = "AccessMap";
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
            tlpGovde.Controls.Add(pnlSol, 0, 0);
            tlpGovde.Controls.Add(panel2, 1, 0);
            tlpGovde.Dock = DockStyle.Fill;
            tlpGovde.Location = new Point(5, 49);
            tlpGovde.Name = "tlpGovde";
            tlpGovde.RowCount = 1;
            tlpGovde.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpGovde.Size = new Size(1090, 586);
            tlpGovde.TabIndex = 1;
            //
            // pnlSol
            //
            pnlSol.BackColor = Color.FromArgb(247, 245, 252);
            pnlSol.Controls.Add(pictureBox1);
            pnlSol.Dock = DockStyle.Fill;
            pnlSol.Location = new Point(0, 0);
            pnlSol.Margin = new Padding(0);
            pnlSol.Name = "pnlSol";
            pnlSol.Padding = new Padding(32, 24, 32, 24);
            pnlSol.Size = new Size(545, 586);
            pnlSol.TabIndex = 0;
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
            // panel2
            //
            panel2.BackColor = Color.White;
            panel2.Controls.Add(pnlForm);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(545, 0);
            panel2.Margin = new Padding(0);
            panel2.Name = "panel2";
            panel2.Size = new Size(545, 586);
            panel2.TabIndex = 1;
            //
            // pnlForm
            //
            pnlForm.Anchor = AnchorStyles.None;
            pnlForm.Controls.Add(label6);
            pnlForm.Controls.Add(label9);
            pnlForm.Controls.Add(label7);
            pnlForm.Controls.Add(pnlEmail);
            pnlForm.Controls.Add(label8);
            pnlForm.Controls.Add(pnlSifre);
            pnlForm.Controls.Add(chkSifreGoster);
            pnlForm.Controls.Add(lblHata);
            pnlForm.Controls.Add(btnGiris);
            pnlForm.Controls.Add(btnHesapOlustur);
            pnlForm.Controls.Add(label5);
            pnlForm.Location = new Point(92, 48);
            pnlForm.Name = "pnlForm";
            pnlForm.Size = new Size(360, 490);
            pnlForm.TabIndex = 0;
            //
            // label6
            //
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(30, 26, 46);
            label6.Location = new Point(-4, 0);
            label6.Name = "label6";
            label6.Size = new Size(210, 41);
            label6.TabIndex = 0;
            label6.Text = "Hoş Geldiniz!";
            //
            // label9
            //
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10.5F);
            label9.ForeColor = Color.FromArgb(94, 88, 115);
            label9.Location = new Point(0, 54);
            label9.Name = "label9";
            label9.Size = new Size(231, 19);
            label9.TabIndex = 1;
            label9.Text = "AccessMap hesabınıza giriş yapın.";
            //
            // label7
            //
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label7.ForeColor = Color.FromArgb(30, 26, 46);
            label7.Location = new Point(0, 96);
            label7.Name = "label7";
            label7.Size = new Size(52, 17);
            label7.TabIndex = 2;
            label7.Text = "&E-posta";
            //
            // pnlEmail
            //
            pnlEmail.Controls.Add(txtEmail);
            pnlEmail.KoseYaricapi = 6;
            pnlEmail.Location = new Point(0, 118);
            pnlEmail.Name = "pnlEmail";
            pnlEmail.Padding = new Padding(10, 8, 10, 6);
            pnlEmail.Size = new Size(360, 38);
            pnlEmail.TabIndex = 3;
            //
            // txtEmail
            //
            txtEmail.AccessibleDescription = "Kayıt olurken kullandığınız e-posta adresi";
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
            // label8
            //
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label8.ForeColor = Color.FromArgb(30, 26, 46);
            label8.Location = new Point(0, 170);
            label8.Name = "label8";
            label8.Size = new Size(44, 17);
            label8.TabIndex = 4;
            label8.Text = "&Parola";
            //
            // pnlSifre
            //
            pnlSifre.Controls.Add(txtSifre);
            pnlSifre.KoseYaricapi = 6;
            pnlSifre.Location = new Point(0, 192);
            pnlSifre.Name = "pnlSifre";
            pnlSifre.Padding = new Padding(10, 8, 10, 6);
            pnlSifre.Size = new Size(360, 38);
            pnlSifre.TabIndex = 5;
            //
            // txtSifre
            //
            txtSifre.AccessibleName = "Parola";
            txtSifre.BorderStyle = BorderStyle.None;
            txtSifre.Dock = DockStyle.Fill;
            txtSifre.Font = new Font("Segoe UI", 11F);
            txtSifre.Location = new Point(10, 8);
            txtSifre.MaxLength = 64;
            txtSifre.Name = "txtSifre";
            txtSifre.PlaceholderText = "Parolanız";
            txtSifre.Size = new Size(340, 20);
            txtSifre.TabIndex = 0;
            txtSifre.UseSystemPasswordChar = true;
            //
            // chkSifreGoster
            //
            chkSifreGoster.AutoSize = true;
            chkSifreGoster.ForeColor = Color.FromArgb(94, 88, 115);
            chkSifreGoster.Location = new Point(2, 240);
            chkSifreGoster.Name = "chkSifreGoster";
            chkSifreGoster.Size = new Size(111, 21);
            chkSifreGoster.TabIndex = 6;
            chkSifreGoster.Text = "Parolayı göster";
            toolTip1.SetToolTip(chkSifreGoster, "Yazdığınız parolayı açık olarak gösterir");
            chkSifreGoster.UseVisualStyleBackColor = true;
            chkSifreGoster.CheckedChanged += chkSifreGoster_CheckedChanged;
            //
            // lblHata
            //
            lblHata.ForeColor = Color.FromArgb(180, 35, 24);
            lblHata.Location = new Point(0, 270);
            lblHata.Name = "lblHata";
            lblHata.Size = new Size(360, 40);
            lblHata.TabIndex = 7;
            lblHata.Visible = false;
            //
            // btnGiris
            //
            btnGiris.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            btnGiris.Location = new Point(0, 316);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new Size(360, 44);
            btnGiris.TabIndex = 8;
            btnGiris.Text = "Giriş Yap";
            btnGiris.Click += btnGiris_Click;
            //
            // btnHesapOlustur
            //
            btnHesapOlustur.Location = new Point(0, 370);
            btnHesapOlustur.Name = "btnHesapOlustur";
            btnHesapOlustur.Size = new Size(360, 40);
            btnHesapOlustur.Stil = Arayuz.ButonStili.Baglanti;
            btnHesapOlustur.TabIndex = 9;
            btnHesapOlustur.Text = "Hesabın yok mu? Hesap oluştur";
            btnHesapOlustur.Click += btnHesapOlustur_Click;
            //
            // label5
            //
            label5.Font = new Font("Segoe UI", 8.25F);
            label5.ForeColor = Color.FromArgb(94, 88, 115);
            label5.Location = new Point(0, 440);
            label5.Name = "label5";
            label5.Size = new Size(360, 40);
            label5.TabIndex = 10;
            label5.Text = "Muğla Sıtkı Koçman Üniversitesi";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            //
            // FrmGiris
            //
            AcceptButton = btnGiris;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(247, 245, 252);
            ClientSize = new Size(1100, 640);
            Controls.Add(tlpGovde);
            Controls.Add(pnlTitleBar);
            Font = new Font("Segoe UI", 9.75F);
            FormBorderStyle = FormBorderStyle.None;
            MinimumSize = new Size(900, 560);
            Name = "FrmGiris";
            Padding = new Padding(5);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AccessMap – Giriş";
            pnlTitleBar.ResumeLayout(false);
            tlpGovde.ResumeLayout(false);
            pnlSol.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            pnlEmail.ResumeLayout(false);
            pnlEmail.PerformLayout();
            pnlSifre.ResumeLayout(false);
            pnlSifre.PerformLayout();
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
        private Panel pnlSol;
        private PictureBox pictureBox1;
        private Panel panel2;
        private Panel pnlForm;
        private Label label6;
        private Label label9;
        private Label label7;
        private Arayuz.KartPanel pnlEmail;
        private TextBox txtEmail;
        private Label label8;
        private Arayuz.KartPanel pnlSifre;
        private TextBox txtSifre;
        private CheckBox chkSifreGoster;
        private Label lblHata;
        private Arayuz.YuvarlakButon btnGiris;
        private Arayuz.YuvarlakButon btnHesapOlustur;
        private Label label5;
        private ToolTip toolTip1;
    }
}
