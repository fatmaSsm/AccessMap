using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using AccessMap.Core.Models;

namespace AccessMap.Core.Servisler
{
    // Uygulama verilerini tek bir JSON dosyasında saklar.
    // Projede veritabanı bulunmadığı ve ek paket eklenmek istenmediği için .NET'in
    // yerleşik System.Text.Json kütüphanesi kullanılır. Dosya: %LocalAppData%\AccessMap\accessmap_veri.json
    public class VeriDeposu
    {
        private static readonly JsonSerializerOptions JsonAyarlari = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping // Türkçe karakterler okunabilir kalsın
        };

        private readonly string dosyaYolu;

        public List<Kullanici> Kullanicilar { get; private set; } = new List<Kullanici>();
        public List<EngelBildirimi> EngelBildirimleri { get; private set; } = new List<EngelBildirimi>();
        public List<Engel> Engeller { get; private set; } = new List<Engel>();
        public List<Bildirim> Bildirimler { get; private set; } = new List<Bildirim>();

        public string KlasorYolu { get; }

        // Bozuk dosya yüzünden yeni dosyaya geçildiyse eski dosyanın yedek adı
        public string? BozukDosyaYedegi { get; private set; }

        public VeriDeposu(string dosyaYolu)
        {
            if (string.IsNullOrWhiteSpace(dosyaYolu))
                throw new ArgumentException("Veri dosyası yolu boş olamaz.", nameof(dosyaYolu));

            this.dosyaYolu = dosyaYolu;
            KlasorYolu = Path.GetDirectoryName(Path.GetFullPath(dosyaYolu))!;
        }

        public static string VarsayilanDosyaYolu()
        {
            string klasor = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AccessMap");
            return Path.Combine(klasor, "accessmap_veri.json");
        }

        public void Yukle()
        {
            Directory.CreateDirectory(KlasorYolu);
            if (!File.Exists(dosyaYolu))
                return;

            try
            {
                string json = File.ReadAllText(dosyaYolu);
                VeriDosyasi? veri = JsonSerializer.Deserialize<VeriDosyasi>(json, JsonAyarlari);
                if (veri == null)
                    return;

                Kullanicilar = veri.Kullanicilar ?? new List<Kullanici>();
                EngelBildirimleri = veri.EngelBildirimleri ?? new List<EngelBildirimi>();
                Engeller = veri.Engeller ?? new List<Engel>();
                Bildirimler = veri.Bildirimler ?? new List<Bildirim>();
            }
            catch (Exception ex) when (ex is JsonException || ex is ArgumentException || ex is NotSupportedException)
            {
                // Dosya okunamıyorsa silinmez; yeniden adlandırılarak saklanır ve boş veriyle devam edilir.
                BozukDosyaYedegi = dosyaYolu + ".bozuk-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
                File.Move(dosyaYolu, BozukDosyaYedegi);
            }
        }

        public void Kaydet()
        {
            Directory.CreateDirectory(KlasorYolu);
            VeriDosyasi veri = new VeriDosyasi
            {
                Kullanicilar = Kullanicilar,
                EngelBildirimleri = EngelBildirimleri,
                Engeller = Engeller,
                Bildirimler = Bildirimler
            };

            // Önce geçici dosyaya yazılır; yazma yarıda kalırsa asıl dosya bozulmaz.
            string geciciDosya = dosyaYolu + ".tmp";
            File.WriteAllText(geciciDosya, JsonSerializer.Serialize(veri, JsonAyarlari));
            File.Move(geciciDosya, dosyaYolu, overwrite: true);
        }

        public int YeniKullaniciId() => Kullanicilar.Count == 0 ? 1 : Kullanicilar.Max(k => k.Id) + 1;
        public int YeniEngelBildirimiId() => EngelBildirimleri.Count == 0 ? 1 : EngelBildirimleri.Max(b => b.Id) + 1;
        public int YeniEngelId() => Engeller.Count == 0 ? 1 : Engeller.Max(e => e.Id) + 1;
        public int YeniBildirimId() => Bildirimler.Count == 0 ? 1 : Bildirimler.Max(b => b.Id) + 1;

        // Dosyaya yazılan yapı
        private class VeriDosyasi
        {
            public List<Kullanici>? Kullanicilar { get; set; }
            public List<EngelBildirimi>? EngelBildirimleri { get; set; }
            public List<Engel>? Engeller { get; set; }
            public List<Bildirim>? Bildirimler { get; set; }
        }
    }
}
