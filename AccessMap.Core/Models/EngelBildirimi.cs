using System;
using System.Text.Json.Serialization;

namespace AccessMap.Core.Models
{
    public class EngelBildirimi
    {
        public const string DurumBekliyor = "Bekliyor";
        public const string DurumOnaylandi = "Onaylandı";
        public const string DurumReddedildi = "Reddedildi";

        private string aciklama = "";
        public int Id { get; private set; }
        public int KullaniciId { get; private set; }
        public int KonumId { get; private set; }
        public string EngelTuru { get; set; }
        public string Aciklama
        {
            get => aciklama;
            set => aciklama = !string.IsNullOrWhiteSpace(value) && value.Trim().Length <= 300
                ? value.Trim() : throw new ArgumentException("Açıklama 1-300 karakter olmalıdır.");
        }
        public string Aciliyet { get; set; } = "Normal";
        public string FotografYolu { get; set; } = "";

        // Engelin haritada işaretlenen tam yeri
        [JsonInclude]
        public double Enlem { get; private set; }
        [JsonInclude]
        public double Boylam { get; private set; }

        [JsonInclude]
        public DateTime BildirimTarihi { get; private set; }
        [JsonInclude]
        public string Durum { get; private set; } = DurumBekliyor;
        [JsonInclude]
        public int? InceleyenYoneticiId { get; private set; }

        [JsonIgnore]
        public bool BekliyorMu => Durum == DurumBekliyor;

        public EngelBildirimi(int id, int kullaniciId, int konumId, string engelTuru, string aciklama)
        {
            if (id < 0 || kullaniciId < 0 || konumId < 0)
                throw new ArgumentOutOfRangeException(nameof(id), "Kimlikler negatif olamaz.");
            Id = id;
            KullaniciId = kullaniciId;
            KonumId = konumId;
            EngelTuru = !string.IsNullOrWhiteSpace(engelTuru) ? engelTuru : throw new ArgumentException("Engel türü gerekli.");
            Aciklama = aciklama;
            BildirimTarihi = DateTime.Now;
        }

        public void KonumBelirle(Koordinat nokta)
        {
            if (nokta == null) throw new ArgumentNullException(nameof(nokta));
            Enlem = nokta.Enlem;
            Boylam = nokta.Boylam;
        }

        public void Incele(int yoneticiId, bool onaylandi)
        {
            if (yoneticiId < 0) throw new ArgumentOutOfRangeException(nameof(yoneticiId));
            if (Durum != DurumBekliyor) throw new InvalidOperationException("Bu bildirim daha önce incelenmiş.");
            InceleyenYoneticiId = yoneticiId;
            Durum = onaylandi ? DurumOnaylandi : DurumReddedildi;
        }
    }
}
