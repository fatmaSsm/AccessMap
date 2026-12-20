using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AccessMap.Core.Harita;
using AccessMap.Core.Models;

namespace AccessMap.Core.Servisler
{
    // Engel bildirimi gönderme ve yönetici incelemesi.
    // Onaylanan her bildirim haritada aktif bir Engel'e dönüşür; Engelsiz rota bu engellerden kaçınır.
    public class EngelBildirimServisi
    {
        public const long EnBuyukFotografBoyutu = 5 * 1024 * 1024;

        public static readonly string[] EngelTurleri =
        {
            "Merdiven / basamak",
            "Rampa sorunu",
            "Kaldırım veya yol hasarı",
            "İnşaat / kazı çalışması",
            "Yola park etmiş araç",
            "Kapalı veya dar giriş",
            "Asansör arızası",
            "Diğer"
        };

        public static readonly string[] AciliyetSeviyeleri = { "Düşük", "Normal", "Yüksek" };

        private readonly VeriDeposu depo;
        private readonly BildirimServisi bildirimServisi;

        public EngelBildirimServisi(VeriDeposu depo, BildirimServisi bildirimServisi)
        {
            this.depo = depo ?? throw new ArgumentNullException(nameof(depo));
            this.bildirimServisi = bildirimServisi ?? throw new ArgumentNullException(nameof(bildirimServisi));
        }

        public EngelBildirimi BildirimGonder(Kullanici gonderen, Konum? konum, Koordinat? nokta,
                                             string? engelTuru, string? aciliyet, string? aciklama,
                                             string? fotografDosyasi)
        {
            if (gonderen == null) throw new ArgumentNullException(nameof(gonderen));
            if (string.IsNullOrWhiteSpace(engelTuru))
                throw new DogrulamaHatasi("Lütfen engel türünü seçin.");
            if (konum == null)
                throw new DogrulamaHatasi("Lütfen engelin yakınındaki kampüs konumunu seçin.");
            if (nokta == null)
                throw new DogrulamaHatasi("Lütfen haritaya tıklayarak engelin yerini işaretleyin.");
            if (string.IsNullOrWhiteSpace(aciklama) || aciklama.Trim().Length < 10)
                throw new DogrulamaHatasi("Açıklama en az 10 karakter olmalıdır.");
            if (aciklama.Trim().Length > 300)
                throw new DogrulamaHatasi("Açıklama en fazla 300 karakter olabilir.");
            if (string.IsNullOrWhiteSpace(aciliyet) || !AciliyetSeviyeleri.Contains(aciliyet))
                throw new DogrulamaHatasi("Lütfen aciliyet durumunu seçin.");

            EngelBildirimi bildirim = new EngelBildirimi(depo.YeniEngelBildirimiId(), gonderen.Id, konum.Id, engelTuru, aciklama);
            bildirim.Aciliyet = aciliyet;
            bildirim.KonumBelirle(nokta);

            if (!string.IsNullOrWhiteSpace(fotografDosyasi))
                bildirim.FotografYolu = FotografiKopyala(fotografDosyasi, bildirim.Id);

            depo.EngelBildirimleri.Add(bildirim);
            depo.Kaydet();

            bildirimServisi.Olustur(gonderen.Id, "Engel bildiriminiz alındı",
                $"{konum.KonumAdi} yakınındaki \"{engelTuru}\" bildiriminiz yönetici onayı bekliyor.",
                Bildirim.TurEngel);
            return bildirim;
        }

        // durum null ise hepsi listelenir.
        public IReadOnlyList<EngelBildirimi> Listele(string? durum)
        {
            return depo.EngelBildirimleri
                .Where(b => durum == null || b.Durum == durum)
                .OrderByDescending(b => b.BildirimTarihi)
                .ToList();
        }

        // Onaylarken seçilebilecek engel süreleri (null: süresiz)
        public static readonly IReadOnlyList<(string Ad, TimeSpan? Sure)> EngelSureleri = new List<(string, TimeSpan?)>
        {
            ("Süresiz (giderildi denene kadar)", null),
            ("1 gün", TimeSpan.FromDays(1)),
            ("3 gün", TimeSpan.FromDays(3)),
            ("1 hafta", TimeSpan.FromDays(7)),
            ("2 hafta", TimeSpan.FromDays(14)),
            ("1 ay", TimeSpan.FromDays(30))
        };

        // sure: onaylanan engelin ne kadar süre aktif kalacağı (null: süresiz)
        public void Incele(Kullanici inceleyen, int bildirimId, bool onayla, TimeSpan? sure = null)
        {
            YetkiKontrolu(inceleyen);
            if (sure != null && sure <= TimeSpan.Zero)
                throw new DogrulamaHatasi("Engel süresi sıfırdan büyük olmalıdır.");
            EngelBildirimi bildirim = BildirimBul(bildirimId);
            if (!bildirim.BekliyorMu)
                throw new DogrulamaHatasi("Bu bildirim daha önce incelenmiş.");

            bildirim.Incele(inceleyen.Id, onayla);
            string konumAdi = KampusKonumlari.Bul(bildirim.KonumId)?.KonumAdi ?? "Kampüs";

            DateTime? bitis = null;
            if (onayla)
            {
                bitis = sure == null ? null : DateTime.Now + sure.Value;
                Engel engel = new Engel(depo.YeniEngelId(), bildirim.KonumId, bildirim.EngelTuru, bildirim.Enlem, bildirim.Boylam)
                {
                    Aciklama = bildirim.Aciklama,
                    Aciliyet = bildirim.Aciliyet,
                    KaynakBildirimId = bildirim.Id,
                    BitisTarihi = bitis
                };
                depo.Engeller.Add(engel);
            }
            depo.Kaydet();

            string sureMetni = bitis == null ? "" : $" Engel {bitis.Value:dd.MM.yyyy HH:mm} tarihine kadar dikkate alınacak.";
            bildirimServisi.Olustur(bildirim.KullaniciId,
                onayla ? "Engel bildiriminiz onaylandı" : "Engel bildiriminiz reddedildi",
                onayla
                    ? $"{konumAdi} yakınındaki bildiriminiz onaylandı. Rotalar artık bu noktadan kaçınacak.{sureMetni}"
                    : $"{konumAdi} yakınındaki bildiriminiz incelendi ve onaylanmadı.",
                Bildirim.TurEngel);
        }

        // Süresi dolan engelleri kapatır ve bildireni haberdar eder. Kapatılan engel sayısını döndürür.
        // Rotalar süresi dolan engeli zaten dikkate almaz (AktifEngeller); bu metot kaydı ve bildirimi günceller.
        public int SuresiDolanEngelleriKapat()
        {
            DateTime simdi = DateTime.Now;
            List<Engel> dolanlar = depo.Engeller.Where(e => e.AktifMi && e.SuresiDolduMu(simdi)).ToList();
            if (dolanlar.Count == 0)
                return 0;

            foreach (Engel engel in dolanlar)
                engel.AktifMi = false;
            depo.Kaydet();

            foreach (Engel engel in dolanlar)
            {
                EngelBildirimi? bildirim = depo.EngelBildirimleri.FirstOrDefault(b => b.Id == engel.KaynakBildirimId);
                if (bildirim == null) continue;
                string konumAdi = KampusKonumlari.Bul(engel.KonumId)?.KonumAdi ?? "Kampüs";
                bildirimServisi.Olustur(bildirim.KullaniciId, "Engelin süresi doldu",
                    $"{konumAdi} yakınındaki \"{engel.EngelTuru}\" engelinin süresi doldu; rotalar artık bu noktayı yeniden kullanabilir.",
                    Bildirim.TurEngel);
            }
            return dolanlar.Count;
        }

        public void EngelGiderildi(Kullanici inceleyen, int bildirimId)
        {
            YetkiKontrolu(inceleyen);
            Engel? engel = BildirimeAitEngel(bildirimId);
            if (engel == null || !engel.GecerliMi(DateTime.Now))
                throw new DogrulamaHatasi("Bu bildirime ait aktif bir engel yok.");

            engel.AktifMi = false;
            depo.Kaydet();

            EngelBildirimi bildirim = BildirimBul(bildirimId);
            string konumAdi = KampusKonumlari.Bul(bildirim.KonumId)?.KonumAdi ?? "Kampüs";
            bildirimServisi.Olustur(bildirim.KullaniciId, "Bildirdiğiniz engel giderildi",
                $"{konumAdi} yakınındaki \"{bildirim.EngelTuru}\" engeli giderildi olarak işaretlendi.",
                Bildirim.TurEngel);
        }

        // Rota hesabında kullanılan engeller: aktif ve süresi dolmamış olanlar
        public IReadOnlyList<Engel> AktifEngeller()
        {
            DateTime simdi = DateTime.Now;
            return depo.Engeller.Where(e => e.GecerliMi(simdi)).ToList();
        }

        public Engel? BildirimeAitEngel(int bildirimId)
        {
            return depo.Engeller.FirstOrDefault(e => e.KaynakBildirimId == bildirimId);
        }

        // Ekranda gösterilecek durum metni (renge ek olarak sembol de içerir)
        public string DurumMetni(EngelBildirimi bildirim)
        {
            if (bildirim.Durum == EngelBildirimi.DurumBekliyor) return "⏳ Bekliyor";
            if (bildirim.Durum == EngelBildirimi.DurumReddedildi) return "✕ Reddedildi";

            Engel? engel = BildirimeAitEngel(bildirim.Id);
            if (engel == null) return "✓ Onaylandı";
            if (engel.SuresiDolduMu(DateTime.Now)) return "✓ Süresi doldu";
            if (!engel.AktifMi) return "✓ Giderildi";
            return engel.BitisTarihi == null
                ? "✓ Onaylandı (aktif engel)"
                : $"✓ Aktif · bitiş {engel.BitisTarihi.Value:dd.MM HH:mm}";
        }

        private static void YetkiKontrolu(Kullanici kullanici)
        {
            if (kullanici == null || !kullanici.BildirimIncelemeYetkisiVarMi())
                throw new UnauthorizedAccessException("Engel bildirimlerini inceleme yetkiniz yok.");
        }

        private EngelBildirimi BildirimBul(int bildirimId)
        {
            return depo.EngelBildirimleri.FirstOrDefault(b => b.Id == bildirimId)
                ?? throw new DogrulamaHatasi("Bildirim bulunamadı.");
        }

        private string FotografiKopyala(string kaynakDosya, int bildirimId)
        {
            FileInfo bilgi = new FileInfo(kaynakDosya);
            if (!bilgi.Exists)
                throw new DogrulamaHatasi("Seçilen fotoğraf dosyası bulunamadı.");
            if (bilgi.Length > EnBuyukFotografBoyutu)
                throw new DogrulamaHatasi("Fotoğraf en fazla 5 MB olabilir.");

            string klasor = Path.Combine(depo.KlasorYolu, "Fotograflar");
            Directory.CreateDirectory(klasor);
            string hedef = Path.Combine(klasor, $"engel_{bildirimId}{bilgi.Extension.ToLowerInvariant()}");
            File.Copy(kaynakDosya, hedef, overwrite: true);
            return hedef;
        }
    }
}
