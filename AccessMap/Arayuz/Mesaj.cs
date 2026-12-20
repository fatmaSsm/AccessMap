namespace AccessMap.Arayuz
{
    public enum MesajTuru { Bilgi, Basari, Uyari, Hata }

    // Kullanıcıya gösterilen mesajlar tek yerden ve aynı biçimde verilir.
    // Durum yalnızca renkle değil, metnin başındaki sembolle de anlatılır.
    internal static class Mesaj
    {
        public static void Goster(IWin32Window? sahip, string metin, MesajTuru tur)
        {
            (string baslik, MessageBoxIcon ikon) = tur switch
            {
                MesajTuru.Basari => ("İşlem başarılı", MessageBoxIcon.Information),
                MesajTuru.Uyari => ("Dikkat", MessageBoxIcon.Warning),
                MesajTuru.Hata => ("Bir sorun oluştu", MessageBoxIcon.Error),
                _ => ("Bilgi", MessageBoxIcon.Information)
            };
            MessageBox.Show(sahip, metin, "AccessMap – " + baslik, MessageBoxButtons.OK, ikon);
        }

        public static bool Onayla(IWin32Window? sahip, string soru)
        {
            return MessageBox.Show(sahip, soru, "AccessMap – Onay", MessageBoxButtons.YesNo,
                                   MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        // Form içindeki durum etiketine mesaj yazar (ekran okuyucular da duyurur).
        public static void EtiketeYaz(Label etiket, string metin, MesajTuru tur)
        {
            string sembol = tur switch
            {
                MesajTuru.Basari => "✓ ",
                MesajTuru.Uyari => "⚠ ",
                MesajTuru.Hata => "⚠ ",
                _ => "ℹ "
            };
            etiket.ForeColor = tur switch
            {
                MesajTuru.Basari => Tema.Basari,
                MesajTuru.Uyari => Tema.Uyari,
                MesajTuru.Hata => Tema.Hata,
                _ => Tema.IkincilMetin
            };
            etiket.Text = string.IsNullOrEmpty(metin) ? "" : sembol + metin;
            etiket.Visible = !string.IsNullOrEmpty(metin);
            etiket.LiveSetting = System.Windows.Forms.Automation.AutomationLiveSetting.Polite;
            etiket.AccessibilityObject.RaiseLiveRegionChanged();
        }

        public static void EtiketiTemizle(Label etiket)
        {
            etiket.Text = "";
            etiket.Visible = false;
        }
    }
}
