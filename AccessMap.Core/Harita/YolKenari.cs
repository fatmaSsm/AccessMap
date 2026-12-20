using System;

namespace AccessMap.Core.Harita
{
    // İki düğüm arasındaki yürünebilir yol parçası (grafın kenarı). Yayalar için yönsüzdür.
    public class YolKenari
    {
        // OpenStreetMap "surface" etiketinde tekerlekli sandalye için uygun olmayan yüzeyler
        private static readonly string[] KaplamasizYuzeyler =
        {
            "unpaved", "gravel", "dirt", "ground", "grass", "sand", "mud", "earth", "pebblestone"
        };

        public YolDugumu Baslangic { get; }
        public YolDugumu Bitis { get; }
        public string YolTuru { get; }   // OSM "highway" değeri: footway, steps, service...
        public string YolAdi { get; }
        public string Yuzey { get; }     // OSM "surface" değeri (çoğu yolda boş)
        public double UzunlukMetre { get; }

        // true: OpenStreetMap'te olmayan, kullanıcının bildirdiği (elle çizilen) yürüme yolu
        public bool KullaniciEklemesiMi { get; }

        public bool MerdivenMi => YolTuru == "steps";

        // OSM "highway" türüne göre yalnızca yayaların kullandığı yollar
        public bool YayaYoluMu => YolTuru is "footway" or "path" or "pedestrian" or "steps";

        // Araç trafiğinin yoğun olabileceği ana yollar (cadde)
        public bool AnaCaddeMi => YolTuru is "primary" or "secondary" or "tertiary";

        // highway=track OSM'de tarla/orman yolu demektir ve genellikle kaplamasızdır.
        public bool KaplamasizMi =>
            YolTuru == "track" || Array.IndexOf(KaplamasizYuzeyler, Yuzey) >= 0;

        public YolKenari(YolDugumu baslangic, YolDugumu bitis, string yolTuru, string yolAdi, string yuzey,
                         bool kullaniciEklemesiMi = false)
        {
            KullaniciEklemesiMi = kullaniciEklemesiMi;
            Baslangic = baslangic ?? throw new ArgumentNullException(nameof(baslangic));
            Bitis = bitis ?? throw new ArgumentNullException(nameof(bitis));
            YolTuru = yolTuru ?? "";
            YolAdi = yolAdi ?? "";
            Yuzey = yuzey ?? "";
            UzunlukMetre = baslangic.Nokta.MesafeMetre(bitis.Nokta);
        }

        public YolDugumu DigerUc(YolDugumu dugum)
        {
            return dugum == Baslangic ? Bitis : Baslangic;
        }
    }
}
