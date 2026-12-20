using System;
using System.Text.Json.Serialization;

namespace AccessMap.Core.Models
{
    // Yönetici tarafından onaylanmış ve haritada gerçekten bulunan engel.
    // Engelsiz rota bu nesnelerin yakınındaki yolları kullanmaz.
    public class Engel
    {
        private string engelTuru = "";

        public int Id { get; private set; }
        public int KonumId { get; private set; }

        public string EngelTuru
        {
            get { return engelTuru; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Engel türü boş olamaz.");

                engelTuru = value.Trim();
            }
        }

        public string Aciklama { get; set; } = "";
        public string Aciliyet { get; set; } = "Normal";
        public bool AktifMi { get; set; } = true;

        [JsonInclude]
        public double Enlem { get; private set; }
        [JsonInclude]
        public double Boylam { get; private set; }

        // Bu engel hangi bildirimin onaylanmasıyla oluştu?
        public int KaynakBildirimId { get; set; }

        // Geçici engeller (ör. birkaç günlük kazı) için yöneticinin verdiği süre. null: süresiz,
        // yönetici "Engel Giderildi" diyene kadar aktif kalır. Süre dolunca engel kendiliğinden kalkar.
        public DateTime? BitisTarihi { get; set; }

        public bool SuresiDolduMu(DateTime simdi) => BitisTarihi != null && BitisTarihi <= simdi;

        // Rotalar yalnızca hem aktif hem de süresi dolmamış engelleri dikkate alır
        public bool GecerliMi(DateTime simdi) => AktifMi && !SuresiDolduMu(simdi);

        [JsonIgnore]
        public Koordinat Nokta => new Koordinat(Enlem, Boylam);

        // Kurucu metot
        public Engel(int id, int konumId, string engelTuru, double enlem, double boylam)
        {
            if (id < 0 || konumId < 0)
                throw new ArgumentException("ID negatif olamaz.");

            Koordinat kontrol = new Koordinat(enlem, boylam); // aralık doğrulaması

            Id = id;
            KonumId = konumId;
            EngelTuru = engelTuru;
            Enlem = kontrol.Enlem;
            Boylam = kontrol.Boylam;
        }
    }
}
