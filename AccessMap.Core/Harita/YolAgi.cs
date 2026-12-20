using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using AccessMap.Core.Models;

namespace AccessMap.Core.Harita
{
    // Kampüsün yürünebilir yol ağı (graf). Veri OpenStreetMap'ten alınmış ve
    // Veri/kampus_yol_agi.json dosyası olarak kütüphanenin içine gömülmüştür.
    // "kaynak": "kullanici" olan yollar OSM'de olmayan, kullanıcıların bildirdiği yürüme yollarıdır.
    public class YolAgi
    {
        private readonly Dictionary<long, YolDugumu> dugumler = new Dictionary<long, YolDugumu>();
        private readonly List<YolKenari> kenarlar = new List<YolKenari>();

        public IReadOnlyCollection<YolDugumu> Dugumler => dugumler.Values;
        public IReadOnlyList<YolKenari> Kenarlar => kenarlar;
        public string VeriKaynagi { get; private set; } = "";
        public string VeriTarihi { get; private set; } = "";

        public YolDugumu DugumEkle(long id, Koordinat nokta)
        {
            if (dugumler.ContainsKey(id))
                throw new ArgumentException("Bu kimlikte bir düğüm zaten var: " + id);

            YolDugumu dugum = new YolDugumu(id, nokta);
            dugumler.Add(id, dugum);
            return dugum;
        }

        public YolDugumu DugumGetir(long id)
        {
            if (!dugumler.TryGetValue(id, out YolDugumu? dugum))
                throw new KeyNotFoundException("Yol ağında olmayan düğüm: " + id);
            return dugum;
        }

        // Bir yol, sıralı düğümlerden oluşur; ardışık her iki düğüm bir kenar olarak eklenir.
        public void YolEkle(IList<long> dugumIdleri, string yolTuru, string yolAdi, string yuzey,
                            bool kullaniciEklemesiMi = false)
        {
            for (int i = 0; i < dugumIdleri.Count - 1; i++)
            {
                YolDugumu a = DugumGetir(dugumIdleri[i]);
                YolDugumu b = DugumGetir(dugumIdleri[i + 1]);
                if (a == b) continue;

                YolKenari kenar = new YolKenari(a, b, yolTuru, yolAdi, yuzey, kullaniciEklemesiMi);
                kenarlar.Add(kenar);
                a.KenarEkle(kenar);
                b.KenarEkle(kenar);
            }
        }

        public static YolAgi KampusAginiYukle()
        {
            using Stream? akis = typeof(YolAgi).Assembly.GetManifestResourceStream("kampus_yol_agi.json");
            if (akis == null)
                throw new InvalidOperationException("Kampüs yol ağı verisi (kampus_yol_agi.json) bulunamadı.");

            using JsonDocument belge = JsonDocument.Parse(akis);
            return JsondanOlustur(belge.RootElement);
        }

        // Beklenen biçim:
        // { "kaynak": "...", "indirmeTarihi": "...",
        //   "dugumler": [[id, enlem, boylam], ...],
        //   "yollar": [{ "tur": "footway", "ad": "", "yuzey": "", "dugumler": [id, id, ...] }, ...] }
        public static YolAgi JsondanOlustur(JsonElement kok)
        {
            YolAgi ag = new YolAgi();
            ag.VeriKaynagi = kok.GetProperty("kaynak").GetString() ?? "";
            ag.VeriTarihi = kok.GetProperty("indirmeTarihi").GetString() ?? "";

            foreach (JsonElement d in kok.GetProperty("dugumler").EnumerateArray())
            {
                ag.DugumEkle(d[0].GetInt64(), new Koordinat(d[1].GetDouble(), d[2].GetDouble()));
            }

            foreach (JsonElement y in kok.GetProperty("yollar").EnumerateArray())
            {
                List<long> idler = new List<long>();
                foreach (JsonElement id in y.GetProperty("dugumler").EnumerateArray())
                    idler.Add(id.GetInt64());

                ag.YolEkle(idler,
                    y.GetProperty("tur").GetString() ?? "",
                    y.GetProperty("ad").GetString() ?? "",
                    y.GetProperty("yuzey").GetString() ?? "",
                    y.TryGetProperty("kaynak", out JsonElement kaynak) && kaynak.GetString() == "kullanici");
            }

            return ag;
        }
    }
}
