using System;
using System.Collections.Generic;
using System.Linq;
using AccessMap.Core.Models;

namespace AccessMap.Core.Servisler
{
    // Kullanıcıya gösterilen bildirimler (engel bildirimi durumu, rota geçmişi...)
    public class BildirimServisi
    {
        private readonly VeriDeposu depo;

        public BildirimServisi(VeriDeposu depo)
        {
            this.depo = depo ?? throw new ArgumentNullException(nameof(depo));
        }

        public Bildirim Olustur(int kullaniciId, string baslik, string mesaj, string tur, bool okunmusOlarak = false)
        {
            Bildirim bildirim = new Bildirim(depo.YeniBildirimId(), kullaniciId, baslik, mesaj)
            {
                BildirimTuru = tur
            };
            if (okunmusOlarak)
                bildirim.OkunduOlarakIsaretle();

            depo.Bildirimler.Add(bildirim);
            depo.Kaydet();
            return bildirim;
        }

        // tur null ise bütün türler listelenir.
        public IReadOnlyList<Bildirim> KullaniciBildirimleri(int kullaniciId, bool sadeceOkunmamis, string? tur)
        {
            return depo.Bildirimler
                .Where(b => b.KullaniciId == kullaniciId)
                .Where(b => !sadeceOkunmamis || !b.OkunduMu)
                .Where(b => tur == null || b.BildirimTuru == tur)
                .OrderByDescending(b => b.Tarih)
                .ToList();
        }

        public int OkunmamisSayisi(int kullaniciId)
        {
            return depo.Bildirimler.Count(b => b.KullaniciId == kullaniciId && !b.OkunduMu);
        }

        public void OkunduIsaretle(Bildirim bildirim)
        {
            if (bildirim.OkunduMu) return;
            bildirim.OkunduOlarakIsaretle();
            depo.Kaydet();
        }

        public void TumunuOkunduIsaretle(int kullaniciId)
        {
            foreach (Bildirim b in depo.Bildirimler.Where(b => b.KullaniciId == kullaniciId))
                b.OkunduOlarakIsaretle();
            depo.Kaydet();
        }
    }
}
