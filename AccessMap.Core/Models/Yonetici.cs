using System.Text.Json.Serialization;

namespace AccessMap.Core.Models
{
    // Kalıtım: Yonetici bir Kullanici'dır; ortak alanları (ad, e-posta, parola...) üst sınıftan alır.
    public class Yonetici : Kullanici
    {
        [JsonInclude]
        public string YetkiSeviyesi { get; private set; } = "Yonetici";
        public string GorevAlani { get; set; } = "";

        [JsonInclude]
        public bool BildirimOnayYetkisi { get; private set; } = true;

        public override string RolAdi => "Yönetici";

        public Yonetici(int id, string adSoyad, string email, string sifreHash)
            : base(id, adSoyad, email, sifreHash)
        {
            Rol = "Yonetici";
        }

        public void OnayYetkisiAyarla(bool izin) => BildirimOnayYetkisi = izin;

        public override bool BildirimIncelemeYetkisiVarMi()
        {
            return BildirimOnayYetkisi;
        }
    }
}
