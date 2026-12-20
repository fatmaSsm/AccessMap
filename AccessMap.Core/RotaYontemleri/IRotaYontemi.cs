using System.Collections.Generic;
using AccessMap.Core.Harita;
using AccessMap.Core.Models;

namespace AccessMap.Core.RotaYontemleri
{
    // Bir rota yönteminin dışarıya sunduğu sözleşme.
    // Arayüz (form) yalnızca bu interface'i tanır; hangi sınıfın çalışacağını bilmesine gerek yoktur.
    public interface IRotaYontemi
    {
        string Ad { get; }
        double YurumeHiziMetreDakika { get; }

        string AciklamaGetir();
        string UyariGetir();

        // RotaOlustur null döndürdüğünde kullanıcıya gösterilecek açıklama
        string BulunamadiMesajiGetir();

        // Rota bulunamazsa null döner.
        Rota? RotaOlustur(YolAgi yolAgi, Konum baslangic, Konum hedef, IReadOnlyList<Engel> aktifEngeller);
    }
}
