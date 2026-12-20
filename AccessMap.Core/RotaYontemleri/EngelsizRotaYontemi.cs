using AccessMap.Core.Harita;

namespace AccessMap.Core.RotaYontemleri
{
    // Merdivenli ve kaplamasız yolları kullanmaz; onaylanmış engellerin yanından da geçmez.
    // Merdivensiz yollar arasında en kısa olanı bulur. Diğer engelsiz seçenekler bu sınıftan türetilir.
    public class EngelsizRotaYontemi : RotaSecimYontemi
    {
        public EngelsizRotaYontemi() : this("Engelsiz Rota (En Kısa)")
        {
        }

        // Alt sınıflar kendi adlarıyla çağırır
        protected EngelsizRotaYontemi(string ad) : base(ad)
        {
        }

        // Tekerlekli sandalye ve yavaş yürüyüş için temkinli varsayım ≈ 3,6 km/sa
        public override double YurumeHiziMetreDakika => 60;

        public override string AciklamaGetir()
        {
            return "Merdivenli yollar, toprak/çakıl yollar ve onaylanmış engellerin bulunduğu bölümler kullanılmaz. " +
                   "Bunların dışındaki en kısa güzergâh seçilir.";
        }

        public override string UyariGetir()
        {
            return "Kampüs verisinde eğim ve rampa bilgisi bulunmadığından eğimli bölümler hesaba katılamaz.";
        }

        public override string BulunamadiMesajiGetir()
        {
            return "Bu iki nokta arasında merdivensiz ve kaplamalı bir bağlantı bulunamadı: kampüs verisine göre " +
                   "aradaki yollar merdivenli, toprak/çakıl ya da onaylanmış bir engelin yakınında. " +
                   "Merdivenli yolları da kullanan \"En Kısa Rota\"yı seçebilirsiniz.";
        }

        // Engelsiz rota bir engelin yanından geçmeyi hiçbir zaman önermez
        protected override bool EngelYanindanGecebilirMi => false;

        // sealed: alt sınıflar maliyeti değiştirebilir, ama merdiven/kaplama kuralını gevşetemez
        protected sealed override bool KenarKullanilabilirMi(YolKenari kenar)
        {
            return !kenar.MerdivenMi && !kenar.KaplamasizMi;
        }
    }

    // Engelsiz rota; yayaların kullandığı yolları tercih eder, araçların kullandığı yollardan uzak durur.
    public class AracYolundanUzakRotaYontemi : EngelsizRotaYontemi
    {
        public AracYolundanUzakRotaYontemi() : base("Engelsiz Rota (Araç Yolundan Uzak)")
        {
        }

        public override string AciklamaGetir()
        {
            return "Merdivensiz ve kaplamalı yollar arasından yaya yollarını tercih eder. Araçların kullandığı " +
                   "sokak ve servis yolları ancak belirgin biçimde kısa olduğunda kullanılır; caddelerden daha da uzak durulur.";
        }

        // Yol türü OpenStreetMap'teki "highway" değerinden gelir (gerçek veri)
        protected override double KenarMaliyetCarpani(YolKenari kenar)
        {
            if (kenar.YayaYoluMu) return 1.0;
            if (kenar.AnaCaddeMi) return 2.0;
            return 1.5;
        }
    }

    // Engelsiz rota; konumu ve yüzeyi doğrulanmamış (kullanıcıların çizerek bildirdiği) yollardan kaçınır.
    public class KayitliYolRotaYontemi : EngelsizRotaYontemi
    {
        public KayitliYolRotaYontemi() : base("Engelsiz Rota (Haritada Kayıtlı Yollar)")
        {
        }

        public override string AciklamaGetir()
        {
            return "Merdivensiz ve kaplamalı yollar arasından OpenStreetMap'te kayıtlı olanları tercih eder. " +
                   "Kullanıcıların çizerek bildirdiği yollar (yüzeyi ve tam konumu doğrulanmamış) ancak belirgin biçimde kısa olduğunda kullanılır.";
        }

        protected override double KenarMaliyetCarpani(YolKenari kenar)
        {
            return kenar.KullaniciEklemesiMi ? 2.0 : 1.0;
        }
    }
}
