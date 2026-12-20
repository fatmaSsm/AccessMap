using System.Text.Json;
using AccessMap.Core.Harita;
using AccessMap.Core.Models;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace AccessMap.Arayuz
{
    // WebView2 içindeki Leaflet haritasıyla iletişim.
    // C# → harita: ExecuteScriptAsync ile "accessMap.xxx(veri)" çağrılır.
    // Harita → C#: harita.html içindeki postMessage çağrıları WebMessageReceived olayıyla gelir.
    internal static class HaritaYardimcisi
    {
        private const string SanalAlanAdi = "accessmap.harita";

        public static async Task BaslatAsync(WebView2 harita)
        {
            string klasor = Path.Combine(AppContext.BaseDirectory, "Harita");
            string kullaniciVerisi = Path.Combine(UygulamaServisleri.Depo.KlasorYolu, "WebView2");

            CoreWebView2Environment ortam = await CoreWebView2Environment.CreateAsync(null, kullaniciVerisi);
            await harita.EnsureCoreWebView2Async(ortam);

            CoreWebView2Settings ayarlar = harita.CoreWebView2.Settings;
            ayarlar.AreDevToolsEnabled = false;
            ayarlar.AreDefaultContextMenusEnabled = false;
            ayarlar.IsStatusBarEnabled = false;
            ayarlar.IsZoomControlEnabled = false;

            // Yerel "Harita" klasörü https://accessmap.harita/ adresiyle sunulur
            harita.CoreWebView2.SetVirtualHostNameToFolderMapping(
                SanalAlanAdi, klasor, CoreWebView2HostResourceAccessKind.Allow);
            harita.CoreWebView2.Navigate($"https://{SanalAlanAdi}/harita.html");
        }

        public static async Task CagirAsync(WebView2 harita, string fonksiyon, object? veri = null)
        {
            try
            {
                if (harita.IsDisposed || harita.CoreWebView2 == null)
                    return;

                string parametre = veri == null ? "" : JsonSerializer.Serialize(veri);
                await harita.ExecuteScriptAsync($"window.accessMap && accessMap.{fonksiyon}({parametre});");
            }
            catch (Exception ex) when (ex is ObjectDisposedException || ex is InvalidOperationException)
            {
                // Form kapatılırken gelen çağrılar yok sayılır
            }
        }

        public static Task KonumlariGonderAsync(WebView2 harita)
        {
            var liste = KampusKonumlari.Tumu
                .Select(k => new { id = k.Id, ad = k.KonumAdi, enlem = k.Enlem, boylam = k.Boylam })
                .ToList();
            return CagirAsync(harita, "konumlariYukle", liste);
        }

        public static Task EngelleriGonderAsync(WebView2 harita, IEnumerable<Engel> engeller)
        {
            var liste = engeller
                .Select(e => new { enlem = e.Enlem, boylam = e.Boylam, tur = e.EngelTuru, aciklama = e.Aciklama })
                .ToList();
            return CagirAsync(harita, "engelleriGoster", liste);
        }

        public static Task RotaCizAsync(WebView2 harita, Rota rota, Konum baslangic, Konum hedef)
        {
            var veri = new
            {
                noktalar = rota.YolNoktalari.Select(n => new[] { n.Enlem, n.Boylam }).ToList(),
                merdivenler = rota.MerdivenliBolumler
                    .Select(b => b.Select(n => new[] { n.Enlem, n.Boylam }).ToList()).ToList(),
                baslangic = new { ad = baslangic.KonumAdi, enlem = baslangic.Enlem, boylam = baslangic.Boylam },
                hedef = new { ad = hedef.KonumAdi, enlem = hedef.Enlem, boylam = hedef.Boylam }
            };
            return CagirAsync(harita, "rotaCiz", veri);
        }

        // Haritadan gelen mesajın "tur" alanını okur
        public static string MesajTuru(JsonElement mesaj)
        {
            return mesaj.TryGetProperty("tur", out JsonElement tur) ? tur.GetString() ?? "" : "";
        }
    }
}
