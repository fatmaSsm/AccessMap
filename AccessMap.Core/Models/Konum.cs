using System;

namespace AccessMap.Core.Models
{
    public class Konum
    {
        private string konumAdi = "";
        private double enlem;
        private double boylam;

        public int Id { get; private set; }
        public string KonumAdi
        {
            get => konumAdi;
            set => konumAdi = !string.IsNullOrWhiteSpace(value)
                ? value.Trim() : throw new ArgumentException("Konum adı boş olamaz.");
        }
        public string KonumTuru { get; set; } = "";
        public string Aciklama { get; set; } = "";
        public double Enlem
        {
            get => enlem;
            private set => enlem = value is >= -90 and <= 90
                ? value : throw new ArgumentOutOfRangeException(nameof(Enlem));
        }
        public double Boylam
        {
            get => boylam;
            private set => boylam = value is >= -180 and <= 180
                ? value : throw new ArgumentOutOfRangeException(nameof(Boylam));
        }

        // Kampüs verisinde bu üç bilgi henüz yok; ileride doldurulmak üzere tutuluyor.
        public bool ErisilebilirMi { get; set; }
        public bool RampaVarMi { get; set; }
        public bool AsansorVarMi { get; set; }

        public Koordinat Koordinat => new Koordinat(Enlem, Boylam);

        // Girişin yeri biliniyorsa rota bina merkezine en yakın yola değil, girişe en yakın yola bağlanır.
        // Çoğu konumda bu bilgi yoktur (null).
        public Koordinat? GirisKoordinati { get; private set; }

        public Konum(int id, string ad, double enlem, double boylam)
        {
            if (id < 0) throw new ArgumentOutOfRangeException(nameof(id));
            Id = id;
            KonumAdi = ad;
            Enlem = enlem;
            Boylam = boylam;
        }

        public Konum(int id, string ad, double enlem, double boylam, double girisEnlem, double girisBoylam)
            : this(id, ad, enlem, boylam)
        {
            GirisKoordinati = new Koordinat(girisEnlem, girisBoylam);
        }

        // ComboBox gibi kontroller nesneyi listelerken bu metodu çağırır.
        public override string ToString() => KonumAdi;
    }
}
