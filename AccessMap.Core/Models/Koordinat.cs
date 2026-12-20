using System;

namespace AccessMap.Core.Models
{
    // Haritadaki tek bir nokta. Konum sınıfından farkı: adı ve kimliği yoktur.
    public class Koordinat
    {
        private const double DunyaYaricapiMetre = 6371000;

        public double Enlem { get; }
        public double Boylam { get; }

        public Koordinat(double enlem, double boylam)
        {
            if (enlem < -90 || enlem > 90)
                throw new ArgumentOutOfRangeException(nameof(enlem), "Enlem -90 ile 90 arasında olmalıdır.");
            if (boylam < -180 || boylam > 180)
                throw new ArgumentOutOfRangeException(nameof(boylam), "Boylam -180 ile 180 arasında olmalıdır.");

            Enlem = enlem;
            Boylam = boylam;
        }

        // İki nokta arasındaki yeryüzü mesafesi (Haversine formülü).
        public double MesafeMetre(Koordinat diger)
        {
            double enlem1 = DereceyiRadyanaCevir(Enlem);
            double enlem2 = DereceyiRadyanaCevir(diger.Enlem);
            double enlemFarki = DereceyiRadyanaCevir(diger.Enlem - Enlem);
            double boylamFarki = DereceyiRadyanaCevir(diger.Boylam - Boylam);

            double a = Math.Sin(enlemFarki / 2) * Math.Sin(enlemFarki / 2) +
                       Math.Cos(enlem1) * Math.Cos(enlem2) *
                       Math.Sin(boylamFarki / 2) * Math.Sin(boylamFarki / 2);

            return DunyaYaricapiMetre * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        }

        // Bu noktanın [a, b] doğru parçasına en kısa uzaklığı.
        // oran: en yakın noktanın parça üzerindeki yeri (0 = a, 1 = b).
        // Kampüs ölçeğinde (birkaç km) düzlem yaklaşımı yeterince doğrudur.
        public double ParcayaUzaklikMetre(Koordinat a, Koordinat b, out double oran)
        {
            double metreEnlem = 111320;
            double metreBoylam = 111320 * Math.Cos(DereceyiRadyanaCevir(Enlem));

            double ax = (a.Boylam - Boylam) * metreBoylam, ay = (a.Enlem - Enlem) * metreEnlem;
            double bx = (b.Boylam - Boylam) * metreBoylam, by = (b.Enlem - Enlem) * metreEnlem;
            double dx = bx - ax, dy = by - ay;
            double uzunlukKare = dx * dx + dy * dy;

            oran = uzunlukKare == 0 ? 0 : Math.Clamp(-(ax * dx + ay * dy) / uzunlukKare, 0, 1);

            double enYakinX = ax + oran * dx;
            double enYakinY = ay + oran * dy;
            return Math.Sqrt(enYakinX * enYakinX + enYakinY * enYakinY);
        }

        // a ile b arasında, verilen orandaki ara nokta.
        public static Koordinat AraNokta(Koordinat a, Koordinat b, double oran)
        {
            return new Koordinat(
                a.Enlem + (b.Enlem - a.Enlem) * oran,
                a.Boylam + (b.Boylam - a.Boylam) * oran);
        }

        public override string ToString()
        {
            return Enlem.ToString("0.000000", System.Globalization.CultureInfo.InvariantCulture) + ", " +
                   Boylam.ToString("0.000000", System.Globalization.CultureInfo.InvariantCulture);
        }

        private static double DereceyiRadyanaCevir(double derece) => derece * Math.PI / 180;
    }
}
