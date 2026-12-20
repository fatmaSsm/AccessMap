using System;
using System.Collections.Generic;
using System.Linq;
using AccessMap.Core.Models;

namespace AccessMap.Core.Harita
{
    // MSKÜ Kötekli kampüsündeki seçilebilir konumlar.
    // Koordinatlar projede önceden toplanmış bina noktalarıdır (bina girişleri değil, yaklaşık bina merkezleri).
    public static class KampusKonumlari
    {
        private static readonly List<Konum> konumlar = new List<Konum>
        {
            new Konum(1, "Teknoloji Fakültesi", 37.165943, 28.373125),
            new Konum(2, "Mühendislik Fakültesi", 37.161525, 28.375505),
            // Giriş: kullanıcının bildirdiği ön kapı (batı yüzü); çizdiği yürüme yolunun binaya ulaştığı nokta
            new Konum(3, "Öğrenci Sarayı (Yemekhane)", 37.164968, 28.376735, 37.164930, 28.376606),
            new Konum(4, "Turizm Fakültesi", 37.164970, 28.377597),
            new Konum(5, "İlahiyat Fakültesi", 37.165072, 28.378123),
            new Konum(6, "Camii", 37.164902, 28.378916),
            new Konum(7, "Güzel Sanatlar Eğitim Fakültesi", 37.165704, 28.377287),
            new Konum(8, "Enformatik", 37.163190, 28.374197),
            new Konum(9, "Fen-Edebiyat Fakültesi", 37.163976, 28.373693),
            new Konum(10, "İktisadi ve İdari Bilimler Fakültesi", 37.164686, 28.375055),
            new Konum(11, "İktisat Kantin", 37.164777, 28.375212),
            new Konum(12, "Eğitim Arka Kapı", 37.165080, 28.373714),
            new Konum(13, "Eğitim Ön Kapı", 37.165456, 28.373393),
            new Konum(14, "Havuz", 37.167541, 28.377909),
            new Konum(15, "Kapalı Spor Salonu", 37.167310, 28.377320),
            new Konum(16, "Spor Bilimleri Fakültesi", 37.167169, 28.374596),
            new Konum(17, "Su Ürünleri Fakültesi", 37.171231, 28.373781),
            new Konum(18, "Mimarlık Fakültesi", 37.170834, 28.374454),
            new Konum(19, "Yabancı Diller Yüksek Okulu", 37.169646, 28.374755),
            new Konum(20, "Mavi Çatı Öğrenci Toplulukları Merkezi", 37.170774, 28.375258),
            new Konum(21, "Nazar Kafe", 37.164081, 28.374336),
            new Konum(22, "Kütüphane", 37.163382, 28.372159),
            new Konum(23, "Rektörlük", 37.163903, 28.371022),
            new Konum(24, "Atatürk Kültür Merkezi", 37.165184, 28.370229),
            new Konum(25, "Araştırma Laboratuvarları Merkezi", 37.161671, 28.369113),
            // 26-28: kullanıcının harita ekran görüntüsü üzerinde işaretlediği yerler (19.12.2026);
            // işaretin merkezinden alındı, birkaç metre sapabilir. Stadyum için sahanın ortası kullanıldı.
            new Konum(26, "Residorm Muğla Öğrenci Yurdu", 37.170022, 28.376694),
            new Konum(27, "Stadyum", 37.168350, 28.376487),
            new Konum(28, "Sosyal Bilimler Enstitüsü", 37.166230, 28.376178)
        };

        public static IReadOnlyList<Konum> Tumu => konumlar;

        public static Konum? Bul(int id)
        {
            return konumlar.FirstOrDefault(k => k.Id == id);
        }

        public static Konum EnYakin(Koordinat nokta)
        {
            return konumlar.OrderBy(k => k.Koordinat.MesafeMetre(nokta)).First();
        }

        // Ada göre arama. Büyük/küçük harf ve Türkçe karakter farkı gözetilmez:
        // "muhendislik", "MÜHENDİSLİK" ve "Mühendislik" aynı sonucu verir.
        public static List<Konum> Ara(string aranan)
        {
            if (string.IsNullOrWhiteSpace(aranan))
                return new List<Konum>();

            string sade = Sadelestir(aranan.Trim());
            return konumlar
                .Where(k => Sadelestir(k.KonumAdi).Contains(sade))
                .ToList();
        }

        private static string Sadelestir(string metin)
        {
            string kucuk = metin.ToLower(new System.Globalization.CultureInfo("tr-TR"));
            var sb = new System.Text.StringBuilder(kucuk.Length);
            foreach (char c in kucuk)
            {
                sb.Append(c switch
                {
                    'ç' => 'c', 'ğ' => 'g', 'ı' => 'i', 'ö' => 'o', 'ş' => 's', 'ü' => 'u', 'â' => 'a', 'î' => 'i', 'û' => 'u',
                    _ => c
                });
            }
            return sb.ToString();
        }
    }
}
