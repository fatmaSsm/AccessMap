namespace AccessMap.Core.RotaYontemleri
{
    // Bütün yürünebilir yolları (merdivenler dahil) kullanarak en kısa güzergâhı bulur.
    // KenarKullanilabilirMi ve UyariGetir metotlarını ezmez; üst sınıfın varsayılan davranışını kullanır.
    public class EnKisaRotaYontemi : RotaSecimYontemi
    {
        public EnKisaRotaYontemi() : base("En Kısa Rota")
        {

        }

        // Ortalama yetişkin yürüyüş hızı ≈ 4,8 km/sa
        public override double YurumeHiziMetreDakika => 80;

        public override string AciklamaGetir()
        {
            return "Kampüs yol ağındaki en kısa yürüyüş güzergâhı hesaplanır. Merdivenli yollar da kullanılabilir.";
        }
    }
}
