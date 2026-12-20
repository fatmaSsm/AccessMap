using AccessMap.Core.Servisler;

namespace AccessMap.Arayuz
{
    // Yönetici bir engel bildirimini onaylarken engelin ne kadar süre geçerli olacağını seçer.
    // Geçici engeller (birkaç günlük kazı, park etmiş araç) süre dolunca kendiliğinden rotalardan kalkar.
    internal sealed class EngelSuresiPenceresi : Form
    {
        private readonly ComboBox cmbSure = new ComboBox();

        public TimeSpan? SecilenSure =>
            EngelBildirimServisi.EngelSureleri[Math.Max(0, cmbSure.SelectedIndex)].Sure;

        private EngelSuresiPenceresi(string engelBilgisi)
        {
            Text = "AccessMap – Bildirimi Onayla";
            Font = new Font("Segoe UI", 10F);
            BackColor = Tema.Kart;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;

            // Not: form AutoSize olduğu için panel Dock=Fill yapılmaz (karşılıklı boyutlama döngüsü pencereyi kilitler)
            TableLayoutPanel duzen = new TableLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1,
                Padding = new Padding(20),
                Location = new Point(0, 0)
            };

            Label lblBilgi = new Label
            {
                AutoSize = true,
                MaximumSize = new Size(380, 0),
                ForeColor = Tema.Metin,
                Text = engelBilgisi + "\n\nOnaylanan engel haritaya eklenir ve rotalar bu noktadan kaçınır.",
                Margin = new Padding(0, 0, 0, 12)
            };

            Label lblSure = new Label
            {
                AutoSize = true,
                ForeColor = Tema.Metin,
                Text = "Engel ne kadar süre &geçerli olsun?",
                Margin = new Padding(0, 0, 0, 4)
            };

            cmbSure.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSure.Width = 380;
            cmbSure.AccessibleName = "Engel süresi";
            foreach (var secenek in EngelBildirimServisi.EngelSureleri)
                cmbSure.Items.Add(secenek.Ad);
            cmbSure.SelectedIndex = 0;

            Label lblIpucu = new Label
            {
                AutoSize = true,
                MaximumSize = new Size(380, 0),
                ForeColor = Tema.IkincilMetin,
                Text = "Süre dolunca engel kendiliğinden kalkar. Sorun daha önce çözülürse \"Engel Giderildi\" ile hemen kaldırabilirsiniz.",
                Margin = new Padding(0, 6, 0, 16)
            };

            YuvarlakButon btnOnayla = new YuvarlakButon { Text = "Onayla", Size = new Size(130, 38), Margin = new Padding(0, 0, 8, 0) };
            YuvarlakButon btnIptal = new YuvarlakButon { Text = "Vazgeç", Size = new Size(130, 38), Stil = ButonStili.Ikincil, Margin = new Padding(0) };
            btnOnayla.Click += (s, e) => { DialogResult = DialogResult.OK; Close(); };
            btnIptal.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            FlowLayoutPanel butonlar = new FlowLayoutPanel
            {
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                Anchor = AnchorStyles.Right,
                Margin = new Padding(0)
            };
            butonlar.Controls.Add(btnOnayla);
            butonlar.Controls.Add(btnIptal);

            duzen.Controls.Add(lblBilgi);
            duzen.Controls.Add(lblSure);
            duzen.Controls.Add(cmbSure);
            duzen.Controls.Add(lblIpucu);
            duzen.Controls.Add(butonlar);
            Controls.Add(duzen);

            KeyPreview = true;
            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape) { DialogResult = DialogResult.Cancel; Close(); }
            };
            Shown += (s, e) => cmbSure.Focus();
        }

        // Onaylanırsa true döner; sure: seçilen süre (null = süresiz)
        public static bool Sor(IWin32Window sahip, string engelBilgisi, out TimeSpan? sure)
        {
            using EngelSuresiPenceresi pencere = new EngelSuresiPenceresi(engelBilgisi);
            bool tamam = pencere.ShowDialog(sahip) == DialogResult.OK;
            sure = tamam ? pencere.SecilenSure : null;
            return tamam;
        }
    }
}
