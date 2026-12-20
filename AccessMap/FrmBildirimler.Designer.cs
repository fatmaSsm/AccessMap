namespace AccessMap
{
    partial class FrmBildirimler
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
            pnlIcerik = new Panel();
            lblBosDurum = new Label();
            flpBildirimler = new FlowLayoutPanel();
            pnlUst = new Panel();
            label3 = new Label();
            label9 = new Label();
            flpFiltreler = new FlowLayoutPanel();
            btnTumu = new Arayuz.YuvarlakButon();
            btnOkunmadi = new Arayuz.YuvarlakButon();
            btnRota = new Arayuz.YuvarlakButon();
            btnEngel = new Arayuz.YuvarlakButon();
            btnTumunuOkundu = new Arayuz.YuvarlakButon();
            toolTip1 = new ToolTip(components);
            pnlTitleBar.SuspendLayout();
            pnlIcerik.SuspendLayout();
            pnlUst.SuspendLayout();
            flpFiltreler.SuspendLayout();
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
            label1.Text = "AccessMap · Bildirimler";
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
            kenarMenu.AktifSayfa = MenuSayfasi.Bildirimler;
            kenarMenu.BackColor = Color.White;
            kenarMenu.Dock = DockStyle.Left;
            kenarMenu.Font = new Font("Segoe UI", 9.75F);
            kenarMenu.Location = new Point(5, 49);
            kenarMenu.Name = "kenarMenu";
            kenarMenu.Size = new Size(230, 586);
            kenarMenu.TabIndex = 1;
            //
            // pnlIcerik
            //
            pnlIcerik.Controls.Add(lblBosDurum);
            pnlIcerik.Controls.Add(flpBildirimler);
            pnlIcerik.Controls.Add(pnlUst);
            pnlIcerik.Dock = DockStyle.Fill;
            pnlIcerik.Location = new Point(235, 49);
            pnlIcerik.Name = "pnlIcerik";
            pnlIcerik.Padding = new Padding(28, 20, 28, 16);
            pnlIcerik.Size = new Size(860, 586);
            pnlIcerik.TabIndex = 2;
            //
            // lblBosDurum
            //
            lblBosDurum.Dock = DockStyle.Fill;
            lblBosDurum.Font = new Font("Segoe UI", 10.5F);
            lblBosDurum.ForeColor = Color.FromArgb(94, 88, 115);
            lblBosDurum.Location = new Point(28, 136);
            lblBosDurum.Name = "lblBosDurum";
            lblBosDurum.Size = new Size(804, 434);
            lblBosDurum.TabIndex = 2;
            lblBosDurum.Text = "Bu filtrede gösterilecek bildirim yok.";
            lblBosDurum.TextAlign = ContentAlignment.MiddleCenter;
            lblBosDurum.Visible = false;
            //
            // flpBildirimler
            //
            flpBildirimler.AccessibleName = "Bildirim listesi";
            flpBildirimler.AccessibleRole = AccessibleRole.List;
            flpBildirimler.AutoScroll = true;
            flpBildirimler.Dock = DockStyle.Fill;
            flpBildirimler.FlowDirection = FlowDirection.TopDown;
            flpBildirimler.Location = new Point(28, 136);
            flpBildirimler.Name = "flpBildirimler";
            flpBildirimler.Size = new Size(804, 434);
            flpBildirimler.TabIndex = 1;
            flpBildirimler.WrapContents = false;
            flpBildirimler.Resize += flpBildirimler_Resize;
            //
            // pnlUst
            //
            pnlUst.Controls.Add(label3);
            pnlUst.Controls.Add(label9);
            pnlUst.Controls.Add(flpFiltreler);
            pnlUst.Controls.Add(btnTumunuOkundu);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Location = new Point(28, 20);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new Size(804, 124);
            pnlUst.TabIndex = 0;
            //
            // label3
            //
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(30, 26, 46);
            label3.Location = new Point(-3, 0);
            label3.Name = "label3";
            label3.Size = new Size(124, 30);
            label3.TabIndex = 0;
            label3.Text = "Bildirimler";
            //
            // label9
            //
            label9.AutoSize = true;
            label9.ForeColor = Color.FromArgb(94, 88, 115);
            label9.Location = new Point(0, 40);
            label9.Name = "label9";
            label9.Size = new Size(360, 17);
            label9.TabIndex = 1;
            label9.Text = "Engel bildirimlerinizin durumu ve oluşturduğunuz rotalar.";
            //
            // flpFiltreler
            //
            flpFiltreler.AccessibleName = "Bildirim filtreleri";
            flpFiltreler.Controls.Add(btnTumu);
            flpFiltreler.Controls.Add(btnOkunmadi);
            flpFiltreler.Controls.Add(btnRota);
            flpFiltreler.Controls.Add(btnEngel);
            flpFiltreler.Location = new Point(0, 74);
            flpFiltreler.Name = "flpFiltreler";
            flpFiltreler.Size = new Size(500, 40);
            flpFiltreler.TabIndex = 2;
            //
            // btnTumu
            //
            btnTumu.Location = new Point(0, 0);
            btnTumu.Margin = new Padding(0, 0, 8, 0);
            btnTumu.Name = "btnTumu";
            btnTumu.Secili = true;
            btnTumu.Size = new Size(100, 36);
            btnTumu.Stil = Arayuz.ButonStili.Ikincil;
            btnTumu.TabIndex = 0;
            btnTumu.Text = "Tümü";
            btnTumu.Click += btnTumu_Click;
            //
            // btnOkunmadi
            //
            btnOkunmadi.Location = new Point(108, 0);
            btnOkunmadi.Margin = new Padding(0, 0, 8, 0);
            btnOkunmadi.Name = "btnOkunmadi";
            btnOkunmadi.Size = new Size(120, 36);
            btnOkunmadi.Stil = Arayuz.ButonStili.Ikincil;
            btnOkunmadi.TabIndex = 1;
            btnOkunmadi.Text = "Okunmadı";
            btnOkunmadi.Click += btnOkunmadi_Click;
            //
            // btnRota
            //
            btnRota.Ikon = "";
            btnRota.Location = new Point(236, 0);
            btnRota.Margin = new Padding(0, 0, 8, 0);
            btnRota.Name = "btnRota";
            btnRota.Size = new Size(100, 36);
            btnRota.Stil = Arayuz.ButonStili.Ikincil;
            btnRota.TabIndex = 2;
            btnRota.Text = "Rota";
            toolTip1.SetToolTip(btnRota, "Oluşturduğunuz rotaların geçmişi");
            btnRota.Click += btnRota_Click;
            //
            // btnEngel
            //
            btnEngel.Ikon = "";
            btnEngel.Location = new Point(344, 0);
            btnEngel.Margin = new Padding(0, 0, 8, 0);
            btnEngel.Name = "btnEngel";
            btnEngel.Size = new Size(110, 36);
            btnEngel.Stil = Arayuz.ButonStili.Ikincil;
            btnEngel.TabIndex = 3;
            btnEngel.Text = "Engel";
            toolTip1.SetToolTip(btnEngel, "Engel bildirimlerinizin durumu");
            btnEngel.Click += btnEngel_Click;
            //
            // btnTumunuOkundu
            //
            btnTumunuOkundu.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTumunuOkundu.Ikon = "";
            btnTumunuOkundu.Location = new Point(534, 74);
            btnTumunuOkundu.Name = "btnTumunuOkundu";
            btnTumunuOkundu.Size = new Size(250, 36);
            btnTumunuOkundu.Stil = Arayuz.ButonStili.Baglanti;
            btnTumunuOkundu.TabIndex = 3;
            btnTumunuOkundu.Text = "Tümünü okundu işaretle";
            btnTumunuOkundu.Click += btnTumunuOkundu_Click;
            //
            // FrmBildirimler
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(247, 245, 252);
            ClientSize = new Size(1100, 640);
            Controls.Add(pnlIcerik);
            Controls.Add(kenarMenu);
            Controls.Add(pnlTitleBar);
            Font = new Font("Segoe UI", 9.75F);
            FormBorderStyle = FormBorderStyle.None;
            MinimumSize = new Size(980, 600);
            Name = "FrmBildirimler";
            Padding = new Padding(5);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AccessMap – Bildirimler";
            Load += FrmBildirimler_Load;
            pnlTitleBar.ResumeLayout(false);
            pnlIcerik.ResumeLayout(false);
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            flpFiltreler.ResumeLayout(false);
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
        private Panel pnlIcerik;
        private Label lblBosDurum;
        private FlowLayoutPanel flpBildirimler;
        private Panel pnlUst;
        private Label label3;
        private Label label9;
        private FlowLayoutPanel flpFiltreler;
        private Arayuz.YuvarlakButon btnTumu;
        private Arayuz.YuvarlakButon btnOkunmadi;
        private Arayuz.YuvarlakButon btnRota;
        private Arayuz.YuvarlakButon btnEngel;
        private Arayuz.YuvarlakButon btnTumunuOkundu;
        private ToolTip toolTip1;
    }
}
