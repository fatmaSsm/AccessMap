using System;
using System.Text.Json.Serialization;

namespace AccessMap.Core.Models
{
    public class Bildirim
    {
        public const string TurEngel = "Engel";
        public const string TurRota = "Rota";
        public const string TurBilgi = "Bilgi";

        private string baslik = "";
        private string mesaj = "";

        public int Id { get; private set; }
        public int KullaniciId { get; private set; }

        public string Baslik
        {
            get { return baslik; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Başlık boş olamaz.");

                baslik = value.Trim();
            }
        }

        public string Mesaj
        {
            get { return mesaj; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Mesaj boş olamaz.");

                mesaj = value.Trim();
            }
        }

        public string BildirimTuru { get; set; } = TurBilgi;

        [JsonInclude]
        public DateTime Tarih { get; private set; }
        [JsonInclude]
        public bool OkunduMu { get; private set; }

        // Kurucu metot
        public Bildirim(int id, int kullaniciId,
                        string baslik, string mesaj)
        {
            if (id < 0 || kullaniciId < 0)
                throw new ArgumentException("ID negatif olamaz.");

            Id = id;
            KullaniciId = kullaniciId;
            Baslik = baslik;
            Mesaj = mesaj;

            Tarih = DateTime.Now;
            OkunduMu = false;
        }

        public void OkunduOlarakIsaretle()
        {
            OkunduMu = true;
        }
    }
}
