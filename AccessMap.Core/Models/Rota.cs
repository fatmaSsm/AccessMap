using System;
using System.Collections.Generic;

namespace AccessMap.Core.Models
{
    public class Rota
    {
        private readonly List<Koordinat> yolNoktalari = new List<Koordinat>();
        private readonly List<string> uyarilar = new List<string>();
        private readonly List<Koordinat[]> merdivenliBolumler = new List<Koordinat[]>();

        public int Id { get; private set; }
        public int BaslangicKonumId { get; private set; }
        public int HedefKonumId { get; private set; }
        public string RotaTuru { get; set; }
        public double MesafeMetre { get; private set; }
        public double TahminiSureDakika { get; private set; }

        // Rotanın yüzde kaçının merdivensiz ve kaplamalı yollardan geçtiği (OSM verisine göre).
        public double ErisilebilirlikPuani { get; private set; }
        public bool MerdivenIceriyorMu { get; set; }

        // Kampüs verisinde eğim bilgisi olmadığı için şu an hesaplanmıyor (0 kalır).
        public double MaksimumEgim { get; set; }

        // Yol ağı üzerindeki noktalar (başlangıç binasından hedef binasına kadar).
        // Dışarıdan yalnızca okunabilir; nokta eklemek için NoktaEkle kullanılır.
        public IReadOnlyList<Koordinat> YolNoktalari => yolNoktalari;
        public IReadOnlyList<string> Uyarilar => uyarilar;

        // Haritada ayrıca vurgulanacak merdivenli parçalar (her biri iki noktalı bir çizgi)
        public IReadOnlyList<Koordinat[]> MerdivenliBolumler => merdivenliBolumler;

        public Rota(int id, int baslangicId, int hedefId, string rotaTuru)
        {
            if (id < 0) throw new ArgumentOutOfRangeException(nameof(id));
            if (baslangicId < 0 || hedefId < 0)
                throw new ArgumentOutOfRangeException(nameof(baslangicId), "Konum kimlikleri negatif olamaz.");
            if (baslangicId == hedefId) throw new ArgumentException("Başlangıç ve hedef farklı olmalı.");
            if (string.IsNullOrWhiteSpace(rotaTuru))
                throw new ArgumentException("Rota türü boş olamaz.", nameof(rotaTuru));
            Id = id;
            BaslangicKonumId = baslangicId;
            HedefKonumId = hedefId;
            RotaTuru = rotaTuru.Trim();
        }

        public void SonucAta(double metre, double dakika, double erisilebilirlik)
        {
            if (metre < 0 || dakika < 0 || erisilebilirlik < 0 || erisilebilirlik > 100)
                throw new ArgumentOutOfRangeException(nameof(metre), "Geçersiz rota ölçümü.");
            MesafeMetre = metre;
            TahminiSureDakika = dakika;
            ErisilebilirlikPuani = erisilebilirlik;
        }

        public void NoktaEkle(Koordinat nokta)
        {
            yolNoktalari.Add(nokta ?? throw new ArgumentNullException(nameof(nokta)));
        }

        public void MerdivenliBolumEkle(Koordinat baslangic, Koordinat bitis)
        {
            merdivenliBolumler.Add(new[] { baslangic, bitis });
        }

        public void UyariEkle(string uyari)
        {
            if (!string.IsNullOrWhiteSpace(uyari) && !uyarilar.Contains(uyari))
                uyarilar.Add(uyari);
        }
    }
}
