namespace AccessMap
{
    partial class KenarMenu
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(KenarMenu));
            flpMenu = new FlowLayoutPanel();
            btnAnaSayfa = new Arayuz.YuvarlakButon();
            btnEngelBildir = new Arayuz.YuvarlakButon();
            btnBildirimler = new Arayuz.YuvarlakButon();
            btnProfil = new Arayuz.YuvarlakButon();
            btnYoneticiPaneli = new Arayuz.YuvarlakButon();
            pnlMarka = new Panel();
            pictureBox2 = new PictureBox();
            pnlKullanici = new Panel();
            lblKullaniciRol = new Label();
            lblKullaniciAdi = new Label();
            pnlAyrac = new Panel();
            btnCikisYap = new Arayuz.YuvarlakButon();
            pnlSagCizgi = new Panel();
            toolTip1 = new ToolTip(components);
            flpMenu.SuspendLayout();
            pnlMarka.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            pnlKullanici.SuspendLayout();
            SuspendLayout();
            //
            // flpMenu
            //
            flpMenu.AccessibleName = "Ana menü";
            flpMenu.AccessibleRole = AccessibleRole.MenuBar;
            flpMenu.Controls.Add(btnAnaSayfa);
            flpMenu.Controls.Add(btnEngelBildir);
            flpMenu.Controls.Add(btnBildirimler);
            flpMenu.Controls.Add(btnProfil);
            flpMenu.Controls.Add(btnYoneticiPaneli);
            flpMenu.Dock = DockStyle.Fill;
            flpMenu.FlowDirection = FlowDirection.TopDown;
            flpMenu.Location = new Point(0, 112);
            flpMenu.Name = "flpMenu";
            flpMenu.Padding = new Padding(12, 8, 12, 8);
            flpMenu.Size = new Size(229, 354);
            flpMenu.TabIndex = 0;
            flpMenu.WrapContents = false;
            //
            // btnAnaSayfa
            //
            btnAnaSayfa.AccessibleDescription = "Kampüs haritası ve rota planlama ekranı";
            btnAnaSayfa.Ikon = "";
            btnAnaSayfa.Location = new Point(12, 8);
            btnAnaSayfa.Margin = new Padding(0, 0, 0, 4);
            btnAnaSayfa.Name = "btnAnaSayfa";
            btnAnaSayfa.Size = new Size(205, 44);
            btnAnaSayfa.Stil = Arayuz.ButonStili.Menu;
            btnAnaSayfa.TabIndex = 0;
            btnAnaSayfa.Text = "Ana Sayfa";
            btnAnaSayfa.Click += btnAnaSayfa_Click;
            //
            // btnEngelBildir
            //
            btnEngelBildir.AccessibleDescription = "Kampüste karşılaştığınız bir engeli bildirin";
            btnEngelBildir.Ikon = "";
            btnEngelBildir.Location = new Point(12, 56);
            btnEngelBildir.Margin = new Padding(0, 0, 0, 4);
            btnEngelBildir.Name = "btnEngelBildir";
            btnEngelBildir.Size = new Size(205, 44);
            btnEngelBildir.Stil = Arayuz.ButonStili.Menu;
            btnEngelBildir.TabIndex = 1;
            btnEngelBildir.Text = "Engel Bildir";
            btnEngelBildir.Click += btnEngelBildir_Click;
            //
            // btnBildirimler
            //
            btnBildirimler.Ikon = "";
            btnBildirimler.Location = new Point(12, 104);
            btnBildirimler.Margin = new Padding(0, 0, 0, 4);
            btnBildirimler.Name = "btnBildirimler";
            btnBildirimler.Size = new Size(205, 44);
            btnBildirimler.Stil = Arayuz.ButonStili.Menu;
            btnBildirimler.TabIndex = 2;
            btnBildirimler.Text = "Bildirimler";
            btnBildirimler.Click += btnBildirimler_Click;
            //
            // btnProfil
            //
            btnProfil.AccessibleDescription = "Hesap bilgileri ve erişilebilirlik tercihleri";
            btnProfil.Ikon = "";
            btnProfil.Location = new Point(12, 152);
            btnProfil.Margin = new Padding(0, 0, 0, 4);
            btnProfil.Name = "btnProfil";
            btnProfil.Size = new Size(205, 44);
            btnProfil.Stil = Arayuz.ButonStili.Menu;
            btnProfil.TabIndex = 3;
            btnProfil.Text = "Profil";
            btnProfil.Click += btnProfil_Click;
            //
            // btnYoneticiPaneli
            //
            btnYoneticiPaneli.AccessibleDescription = "Engel bildirimlerini inceleyin (yalnızca yöneticiler)";
            btnYoneticiPaneli.Ikon = "";
            btnYoneticiPaneli.Location = new Point(12, 200);
            btnYoneticiPaneli.Margin = new Padding(0, 0, 0, 4);
            btnYoneticiPaneli.Name = "btnYoneticiPaneli";
            btnYoneticiPaneli.Size = new Size(205, 44);
            btnYoneticiPaneli.Stil = Arayuz.ButonStili.Menu;
            btnYoneticiPaneli.TabIndex = 4;
            btnYoneticiPaneli.Text = "Yönetici Paneli";
            btnYoneticiPaneli.Visible = false;
            btnYoneticiPaneli.Click += btnYoneticiPaneli_Click;
            //
            // pnlMarka
            //
            pnlMarka.Controls.Add(pictureBox2);
            pnlMarka.Dock = DockStyle.Top;
            pnlMarka.Location = new Point(0, 0);
            pnlMarka.Name = "pnlMarka";
            pnlMarka.Padding = new Padding(24, 16, 24, 8);
            pnlMarka.Size = new Size(229, 112);
            pnlMarka.TabIndex = 1;
            //
            // pictureBox2
            //
            pictureBox2.AccessibleName = "AccessMap logosu";
            pictureBox2.AccessibleRole = AccessibleRole.Graphic;
            pictureBox2.Dock = DockStyle.Fill;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(24, 16);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(181, 88);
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
            pnlKullanici.Location = new Point(0, 466);
            pnlKullanici.Name = "pnlKullanici";
            pnlKullanici.Padding = new Padding(12, 0, 12, 12);
            pnlKullanici.Size = new Size(229, 120);
            pnlKullanici.TabIndex = 2;
            //
            // lblKullaniciRol
            //
            lblKullaniciRol.Dock = DockStyle.Top;
            lblKullaniciRol.ForeColor = Color.FromArgb(94, 88, 115);
            lblKullaniciRol.Location = new Point(12, 35);
            lblKullaniciRol.Name = "lblKullaniciRol";
            lblKullaniciRol.Padding = new Padding(4, 0, 0, 0);
            lblKullaniciRol.Size = new Size(205, 26);
            lblKullaniciRol.TabIndex = 2;
            lblKullaniciRol.Text = "Standart Kullanıcı";
            //
            // lblKullaniciAdi
            //
            lblKullaniciAdi.AutoEllipsis = true;
            lblKullaniciAdi.Dock = DockStyle.Top;
            lblKullaniciAdi.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lblKullaniciAdi.ForeColor = Color.FromArgb(30, 26, 46);
            lblKullaniciAdi.Location = new Point(12, 9);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.Padding = new Padding(4, 4, 0, 0);
            lblKullaniciAdi.Size = new Size(205, 26);
            lblKullaniciAdi.TabIndex = 1;
            lblKullaniciAdi.Text = "Kullanıcı Adı";
            //
            // pnlAyrac
            //
            pnlAyrac.BackColor = Color.FromArgb(227, 221, 242);
            pnlAyrac.Dock = DockStyle.Top;
            pnlAyrac.Location = new Point(12, 0);
            pnlAyrac.Margin = new Padding(0);
            pnlAyrac.Name = "pnlAyrac";
            pnlAyrac.Size = new Size(205, 1);
            pnlAyrac.TabIndex = 0;
            //
            // btnCikisYap
            //
            btnCikisYap.AccessibleDescription = "Oturumu kapatıp giriş ekranına döner";
            btnCikisYap.Dock = DockStyle.Bottom;
            btnCikisYap.Ikon = "";
            btnCikisYap.Location = new Point(12, 64);
            btnCikisYap.Name = "btnCikisYap";
            btnCikisYap.Size = new Size(205, 44);
            btnCikisYap.Stil = Arayuz.ButonStili.Menu;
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
            pnlSagCizgi.Size = new Size(1, 586);
            pnlSagCizgi.TabIndex = 3;
            //
            // KenarMenu
            //
            AutoScaleMode = AutoScaleMode.Inherit;
            BackColor = Color.White;
            Controls.Add(flpMenu);
            Controls.Add(pnlMarka);
            Controls.Add(pnlKullanici);
            Controls.Add(pnlSagCizgi);
            Font = new Font("Segoe UI", 9.75F);
            Name = "KenarMenu";
            Size = new Size(230, 586);
            flpMenu.ResumeLayout(false);
            pnlMarka.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            pnlKullanici.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flpMenu;
        private Arayuz.YuvarlakButon btnAnaSayfa;
        private Arayuz.YuvarlakButon btnEngelBildir;
        private Arayuz.YuvarlakButon btnBildirimler;
        private Arayuz.YuvarlakButon btnProfil;
        private Arayuz.YuvarlakButon btnYoneticiPaneli;
        private Panel pnlMarka;
        private PictureBox pictureBox2;
        private Panel pnlKullanici;
        private Label lblKullaniciRol;
        private Label lblKullaniciAdi;
        private Panel pnlAyrac;
        private Arayuz.YuvarlakButon btnCikisYap;
        private Panel pnlSagCizgi;
        private ToolTip toolTip1;
    }
}
