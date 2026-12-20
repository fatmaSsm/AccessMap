using System.Collections.Generic;
using AccessMap.Core.Models;

namespace AccessMap.Core.Harita
{
    // Yol ağındaki bir kavşak veya yolun kırılma noktası (grafın düğümü).
    public class YolDugumu
    {
        private readonly List<YolKenari> kenarlar = new List<YolKenari>();

        public long Id { get; }
        public Koordinat Nokta { get; }

        // Bu düğüme bağlı yol parçaları (komşuluk listesi)
        public IReadOnlyList<YolKenari> Kenarlar => kenarlar;

        public YolDugumu(long id, Koordinat nokta)
        {
            Id = id;
            Nokta = nokta;
        }

        // Yalnızca YolAgi kenar eklerken kullanır; bu yüzden internal.
        internal void KenarEkle(YolKenari kenar)
        {
            kenarlar.Add(kenar);
        }
    }
}
