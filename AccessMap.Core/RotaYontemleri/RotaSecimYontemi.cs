using System;
using System.Collections.Generic;
using System.Linq;
using AccessMap.Core.Harita;
using AccessMap.Core.Models;

namespace AccessMap.Core.RotaYontemleri
{
    // Bütün rota yöntemlerinin ortak üst sınıfı.
    // - Ortak davranış (Dijkstra ile en kısa yolu bulma, rota bilgilerini hesaplama) burada yazılır.
    // - Yönteme göre değişen kısımlar (hangi yolların kullanılabileceği, yürüme hızı, açıklama)
    //   abstract veya virtual üyelerle alt sınıflara bırakılır.
    public abstract class RotaSecimYontemi : IRotaYontemi
    {
        // Yapay düğümler: başlangıç ve hedef binalarının yol ağına bağlandığı noktalar
        // Geçici başlangıç/hedef düğümleri: veri dosyasındaki hiçbir kimlikle çakışmayacak değerler
        private const long BaslangicDugumu = long.MinValue;
        private const long HedefDugumu = long.MinValue + 1;

        // Bir engel, bu mesafeden daha yakın geçen yol parçalarını etkiler.
        // 15 m iken geniş merdiven koridorunun paralel öbür hattı (≈17 m) "alternatif" sayılıyordu;
        // haritada rota yine engelin üstünden geçiyor görünüyordu. Bu yüzden 25 m kullanılır.
        public const double EngelEtkiMesafesiMetre = 25;

        private static int sonRotaId;

        public string Ad { get; }

        protected RotaSecimYontemi(string ad)
        {
            if (string.IsNullOrWhiteSpace(ad))
                throw new ArgumentException("Rota yönteminin adı boş olamaz.", nameof(ad));
            Ad = ad;
        }

        // Her yöntem kendi tahmini yürüme hızını bildirmek zorundadır (metre/dakika).
        public abstract double YurumeHiziMetreDakika { get; }

        public abstract string AciklamaGetir();

        public virtual string UyariGetir()
        {
            return "Rota bilgileri kontrol edilmelidir.";
        }

        public virtual string BulunamadiMesajiGetir()
        {
            return $"\"{Ad}\" ile bu iki nokta arasında kampüs yol ağında bir bağlantı bulunamadı.";
        }

        // Varsayılan: bütün yürünebilir yollar kullanılabilir.
        // Engelsiz rota bu metodu ezerek merdivenli ve kaplamasız yolları dışarıda bırakır.
        // (Onaylanmış engeller bütün yöntemler için RotaOlustur içinde ele alınır.)
        protected virtual bool KenarKullanilabilirMi(YolKenari kenar)
        {
            return true;
        }

        // Dijkstra her yol parçasını "uzunluk × çarpan" maliyetiyle değerlendirir. Varsayılan çarpan 1'dir,
        // yani en kısa yol bulunur. Alt sınıflar bazı yolları daha "pahalı" sayarak rotayı onlardan
        // uzaklaştırabilir. Ekranda gösterilen mesafe her zaman gerçek uzunluktur.
        protected virtual double KenarMaliyetCarpani(YolKenari kenar)
        {
            return 1.0;
        }

        // Onaylanmış bir engelden kaçınan yol yoksa engelin yanından geçen rota (uyarıyla) önerilebilir mi?
        // Yürüyen biri için kısa bir engel aşılabilir; engelsiz rotada bu kabul edilmez.
        protected virtual bool EngelYanindanGecebilirMi => true;

        public override string ToString() => Ad;

        public Rota? RotaOlustur(YolAgi yolAgi, Konum baslangic, Konum hedef, IReadOnlyList<Engel> aktifEngeller)
        {
            if (yolAgi == null) throw new ArgumentNullException(nameof(yolAgi));
            if (baslangic == null) throw new ArgumentNullException(nameof(baslangic));
            if (hedef == null) throw new ArgumentNullException(nameof(hedef));
            if (baslangic.Id == hedef.Id)
                throw new ArgumentException("Başlangıç ve hedef aynı konum olamaz.");
            aktifEngeller ??= new List<Engel>();

            // 1) Bu yönteme göre kullanılabilecek yol parçalarını seç
            HashSet<YolKenari> kullanilabilir = new HashSet<YolKenari>(yolAgi.Kenarlar.Where(KenarKullanilabilirMi));

            // 2) Önce onaylanmış engellerin yakınından geçmeyen yollarla dene
            HashSet<YolKenari> engelDisi = new HashSet<YolKenari>(kullanilabilir.Where(k => !EngelYakinindaMi(k, aktifEngeller)));
            YolSonucu? sonuc = YolBul(yolAgi, engelDisi, baslangic, hedef);

            if (aktifEngeller.Count == 0 || engelDisi.Count == kullanilabilir.Count)
                return sonuc == null ? null : RotaNesnesiOlustur(baslangic, hedef, sonuc, aktifEngeller);

            // Engeller hiç olmasaydı bulunacak yol: alternatif yolun ne kadar uzun olduğunu söylemek için
            YolSonucu? engelYokSayilarak = YolBul(yolAgi, kullanilabilir, baslangic, hedef);

            if (sonuc != null)
            {
                Rota rota = RotaNesnesiOlustur(baslangic, hedef, sonuc, aktifEngeller);
                if (engelYokSayilarak != null && engelYokSayilarak.Adimlar.Any(a => EngelYakinindaMi(a.Kenar, aktifEngeller)))
                {
                    double fark = sonuc.ToplamMetre - engelYokSayilarak.ToplamMetre;
                    rota.UyariEkle(fark >= 1
                        ? $"Onaylanmış bir engel nedeniyle rota alternatif bir yoldan yönlendirildi (yaklaşık {fark:0} m daha uzun)."
                        : "Onaylanmış bir engel nedeniyle rota alternatif bir yoldan yönlendirildi.");
                }
                return rota;
            }

            // 3) Engelden kaçınan yol yok: yöntem izin veriyorsa engelin yanından geçen rota uyarıyla verilir
            if (EngelYanindanGecebilirMi && engelYokSayilarak != null)
            {
                Rota rota = RotaNesnesiOlustur(baslangic, hedef, engelYokSayilarak, aktifEngeller);
                rota.UyariEkle("Engelden kaçınan bir yol bulunamadı; bu rota onaylanmış bir engelin yanından geçiyor.");
                return rota;
            }
            return null;
        }

        // Bina girişinden (bilinmiyorsa bina merkezinden) yol ağına bağlanıp Dijkstra ile yolu bulur.
        private YolSonucu? YolBul(YolAgi yolAgi, HashSet<YolKenari> kenarlar, Konum baslangic, Konum hedef)
        {
            if (kenarlar.Count == 0)
                return null;

            YolBaglantisi baslangicBaglantisi = EnYakinBaglantiyiBul(baslangic.GirisKoordinati ?? baslangic.Koordinat, kenarlar);
            YolBaglantisi hedefBaglantisi = EnYakinBaglantiyiBul(hedef.GirisKoordinati ?? hedef.Koordinat, kenarlar);

            List<Adim>? adimlar = EnKisaYoluBul(yolAgi, kenarlar, baslangicBaglantisi, hedefBaglantisi);
            return adimlar == null ? null : new YolSonucu(baslangicBaglantisi, hedefBaglantisi, adimlar);
        }

        // Bina giriş kapıları genellikle merdivenin ortasına değil yaya yoluna açılır. Bu yüzden en yakın
        // yol bir merdivense ve bundan en fazla bu kadar uzakta merdivensiz bir yol varsa ona bağlanılır.
        private const double MerdivensizBaglantiToleransiMetre = 15;

        private static YolBaglantisi EnYakinBaglantiyiBul(Koordinat nokta, IEnumerable<YolKenari> kenarlar)
        {
            YolBaglantisi? enYakin = null, enYakinMerdivensiz = null;

            foreach (YolKenari kenar in kenarlar)
            {
                double uzaklik = nokta.ParcayaUzaklikMetre(kenar.Baslangic.Nokta, kenar.Bitis.Nokta, out double oran);
                if (enYakin == null || uzaklik < enYakin.BinaUzaklikMetre)
                    enYakin = new YolBaglantisi(kenar, oran, uzaklik);
                if (!kenar.MerdivenMi && (enYakinMerdivensiz == null || uzaklik < enYakinMerdivensiz.BinaUzaklikMetre))
                    enYakinMerdivensiz = new YolBaglantisi(kenar, oran, uzaklik);
            }

            if (enYakinMerdivensiz != null &&
                enYakinMerdivensiz.BinaUzaklikMetre <= enYakin!.BinaUzaklikMetre + MerdivensizBaglantiToleransiMetre)
                return enYakinMerdivensiz;
            return enYakin!;
        }

        // Dijkstra: başlangıçtan itibaren en düşük maliyetli düğümü sırayla kesinleştirir.
        // Maliyet varsayılan olarak mesafedir; KenarMaliyetCarpani ezilerek değiştirilebilir.
        private List<Adim>? EnKisaYoluBul(YolAgi yolAgi, HashSet<YolKenari> kullanilabilir,
                                          YolBaglantisi baslangic, YolBaglantisi hedef)
        {
            Dictionary<long, double> mesafe = new Dictionary<long, double>();
            Dictionary<long, Adim> geldigiAdim = new Dictionary<long, Adim>();
            PriorityQueue<long, double> kuyruk = new PriorityQueue<long, double>();

            mesafe[BaslangicDugumu] = 0;
            kuyruk.Enqueue(BaslangicDugumu, 0);

            while (kuyruk.TryDequeue(out long dugum, out double dugumMesafesi))
            {
                if (dugum == HedefDugumu)
                    break;

                // Kuyrukta aynı düğümün eski (daha uzun) bir kaydı kalmış olabilir
                if (dugumMesafesi > mesafe[dugum])
                    continue;

                foreach (Adim adim in KomsulariGetir(yolAgi, dugum, kullanilabilir, baslangic, hedef))
                {
                    double yeniMesafe = dugumMesafesi + adim.UzunlukMetre * KenarMaliyetCarpani(adim.Kenar);
                    if (!mesafe.TryGetValue(adim.Hedef, out double eskiMesafe) || yeniMesafe < eskiMesafe)
                    {
                        mesafe[adim.Hedef] = yeniMesafe;
                        geldigiAdim[adim.Hedef] = adim;
                        kuyruk.Enqueue(adim.Hedef, yeniMesafe);
                    }
                }
            }

            if (!geldigiAdim.ContainsKey(HedefDugumu))
                return null;

            // Hedeften geriye doğru giderek yolu oluştur
            List<Adim> yol = new List<Adim>();
            long simdiki = HedefDugumu;
            while (simdiki != BaslangicDugumu)
            {
                Adim adim = geldigiAdim[simdiki];
                yol.Add(adim);
                simdiki = adim.Kaynak;
            }
            yol.Reverse();
            return yol;
        }

        private static List<Adim> KomsulariGetir(YolAgi yolAgi, long dugumId, HashSet<YolKenari> kullanilabilir,
                                                 YolBaglantisi baslangic, YolBaglantisi hedef)
        {
            List<Adim> komsular = new List<Adim>();

            if (dugumId == BaslangicDugumu)
            {
                // Başlangıç noktası bağlı olduğu kenarın iki ucuna gidebilir
                YolKenari k = baslangic.Kenar;
                komsular.Add(new Adim(BaslangicDugumu, k.Baslangic.Id, baslangic.Nokta, k.Baslangic.Nokta,
                                      baslangic.UcaUzaklikMetre(k.Baslangic), k));
                komsular.Add(new Adim(BaslangicDugumu, k.Bitis.Id, baslangic.Nokta, k.Bitis.Nokta,
                                      baslangic.UcaUzaklikMetre(k.Bitis), k));

                // Başlangıç ve hedef aynı yol parçası üzerindeyse doğrudan gidilebilir
                if (k == hedef.Kenar)
                {
                    double fark = Math.Abs(baslangic.BaslangicaUzaklikMetre - hedef.BaslangicaUzaklikMetre);
                    komsular.Add(new Adim(BaslangicDugumu, HedefDugumu, baslangic.Nokta, hedef.Nokta, fark, k));
                }
                return komsular;
            }

            YolDugumu dugum = yolAgi.DugumGetir(dugumId);
            foreach (YolKenari kenar in dugum.Kenarlar)
            {
                if (!kullanilabilir.Contains(kenar))
                    continue;

                YolDugumu komsu = kenar.DigerUc(dugum);
                komsular.Add(new Adim(dugumId, komsu.Id, dugum.Nokta, komsu.Nokta, kenar.UzunlukMetre, kenar));

                // Hedefin bağlı olduğu kenara ulaşıldıysa hedef noktasına geçiş
                if (kenar == hedef.Kenar)
                {
                    komsular.Add(new Adim(dugumId, HedefDugumu, dugum.Nokta, hedef.Nokta,
                                          hedef.UcaUzaklikMetre(dugum), kenar));
                }
            }
            return komsular;
        }

        private Rota RotaNesnesiOlustur(Konum baslangic, Konum hedef, YolSonucu sonuc, IReadOnlyList<Engel> aktifEngeller)
        {
            YolBaglantisi baslangicBaglantisi = sonuc.BaslangicBaglantisi;
            YolBaglantisi hedefBaglantisi = sonuc.HedefBaglantisi;
            List<Adim> adimlar = sonuc.Adimlar;

            sonRotaId++;
            Rota rota = new Rota(sonRotaId, baslangic.Id, hedef.Id, Ad);

            double yolAgiMesafesi = 0;
            double merdivenMesafesi = 0;
            double kaplamasizMesafe = 0;

            rota.NoktaEkle(baslangic.Koordinat);
            if (baslangic.GirisKoordinati != null) rota.NoktaEkle(baslangic.GirisKoordinati);
            rota.NoktaEkle(baslangicBaglantisi.Nokta);
            foreach (Adim adim in adimlar)
            {
                rota.NoktaEkle(adim.HedefNokta);
                yolAgiMesafesi += adim.UzunlukMetre;
                if (adim.Kenar.MerdivenMi)
                {
                    merdivenMesafesi += adim.UzunlukMetre;
                    rota.MerdivenliBolumEkle(adim.KaynakNokta, adim.HedefNokta);
                }
                if (adim.Kenar.KaplamasizMi) kaplamasizMesafe += adim.UzunlukMetre;
            }
            if (hedef.GirisKoordinati != null) rota.NoktaEkle(hedef.GirisKoordinati);
            rota.NoktaEkle(hedef.Koordinat);

            // Giriş biliniyorsa bağlantı mesafesi girişten ölçülür (bina içindeki kısım sayılmaz)
            double binaBaglantilari = baslangicBaglantisi.BinaUzaklikMetre + hedefBaglantisi.BinaUzaklikMetre;
            double toplamMesafe = yolAgiMesafesi + binaBaglantilari;
            double sure = toplamMesafe / YurumeHiziMetreDakika;
            double uygunOran = yolAgiMesafesi > 0
                ? (yolAgiMesafesi - merdivenMesafesi - kaplamasizMesafe) / yolAgiMesafesi * 100
                : 100;

            rota.SonucAta(toplamMesafe, sure, Math.Clamp(uygunOran, 0, 100));
            rota.MerdivenIceriyorMu = merdivenMesafesi > 0;

            if (rota.MerdivenIceriyorMu)
                rota.UyariEkle($"Rota yaklaşık {merdivenMesafesi:0} m merdivenli bölüm içeriyor.");
            if (kaplamasizMesafe > 0)
                rota.UyariEkle($"Rota yaklaşık {kaplamasizMesafe:0} m kaplamasız (toprak/çakıl) yol içeriyor.");
            double kullaniciYoluMesafesi = adimlar.Where(a => a.Kenar.KullaniciEklemesiMi).Sum(a => a.UzunlukMetre);
            if (kullaniciYoluMesafesi > 0)
                rota.UyariEkle($"Rotanın yaklaşık {kullaniciYoluMesafesi:0} m'si OpenStreetMap'te bulunmayan, kullanıcıların " +
                               "bildirdiği yürüme yolundan geçer; konumu birkaç metre sapabilir.");
            if (adimlar.Any(a => EngelYakinindaMi(a.Kenar, aktifEngeller)))
                rota.UyariEkle("Rota, onaylanmış bir engel bildiriminin yakınından geçiyor.");

            return rota;
        }

        // Alt sınıfların da kullanabilmesi için protected: kenar herhangi bir aktif engele yakın mı?
        protected static bool EngelYakinindaMi(YolKenari kenar, IReadOnlyList<Engel> aktifEngeller)
        {
            foreach (Engel engel in aktifEngeller)
            {
                double uzaklik = engel.Nokta.ParcayaUzaklikMetre(kenar.Baslangic.Nokta, kenar.Bitis.Nokta, out _);
                if (uzaklik < EngelEtkiMesafesiMetre)
                    return true;
            }
            return false;
        }

        // Bulunan yol: binaların yola bağlandığı noktalar ve aradaki adımlar
        private class YolSonucu
        {
            public YolBaglantisi BaslangicBaglantisi { get; }
            public YolBaglantisi HedefBaglantisi { get; }
            public List<Adim> Adimlar { get; }

            public double ToplamMetre =>
                BaslangicBaglantisi.BinaUzaklikMetre + Adimlar.Sum(a => a.UzunlukMetre) + HedefBaglantisi.BinaUzaklikMetre;

            public YolSonucu(YolBaglantisi baslangic, YolBaglantisi hedef, List<Adim> adimlar)
            {
                BaslangicBaglantisi = baslangic;
                HedefBaglantisi = hedef;
                Adimlar = adimlar;
            }
        }

        // Dijkstra sırasında bir düğümden diğerine geçişi temsil eder.
        private class Adim
        {
            public long Kaynak { get; }
            public long Hedef { get; }
            public Koordinat KaynakNokta { get; }
            public Koordinat HedefNokta { get; }
            public double UzunlukMetre { get; }
            public YolKenari Kenar { get; }

            public Adim(long kaynak, long hedef, Koordinat kaynakNokta, Koordinat hedefNokta,
                        double uzunlukMetre, YolKenari kenar)
            {
                Kaynak = kaynak;
                Hedef = hedef;
                KaynakNokta = kaynakNokta;
                HedefNokta = hedefNokta;
                UzunlukMetre = uzunlukMetre;
                Kenar = kenar;
            }
        }
    }
}
