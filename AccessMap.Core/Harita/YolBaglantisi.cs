using AccessMap.Core.Models;

namespace AccessMap.Core.Harita
{
    // Bir binanın yol ağına bağlandığı yer: en yakın yol parçası ve o parça üzerindeki nokta.
    // Binaların giriş kapısı koordinatları elimizde olmadığı için bina merkezinden
    // en yakın yürünebilir yola dik inilir; bu kısım haritada kesikli çizgiyle gösterilir.
    public class YolBaglantisi
    {
        public YolKenari Kenar { get; }
        public Koordinat Nokta { get; }

        // Bağlantı noktasının kenarın Baslangic düğümüne olan uzaklığı
        public double BaslangicaUzaklikMetre { get; }

        // Binadan bağlantı noktasına kadar olan düz mesafe
        public double BinaUzaklikMetre { get; }

        public YolBaglantisi(YolKenari kenar, double oran, double binaUzaklikMetre)
        {
            Kenar = kenar;
            Nokta = Koordinat.AraNokta(kenar.Baslangic.Nokta, kenar.Bitis.Nokta, oran);
            BaslangicaUzaklikMetre = kenar.UzunlukMetre * oran;
            BinaUzaklikMetre = binaUzaklikMetre;
        }

        // Bağlantı noktasından kenarın verilen ucuna olan mesafe
        public double UcaUzaklikMetre(YolDugumu uc)
        {
            return uc == Kenar.Baslangic
                ? BaslangicaUzaklikMetre
                : Kenar.UzunlukMetre - BaslangicaUzaklikMetre;
        }
    }
}
