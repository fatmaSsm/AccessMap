package com.fatma.accessMap.data

import android.content.Context
import org.json.JSONArray
import org.json.JSONException
import org.json.JSONObject
import java.io.File
import java.text.SimpleDateFormat
import java.util.Date
import java.util.Locale

data class AppData(
    val kullanicilar: List<Kullanici> = emptyList(),
    val engelBildirimleri: List<EngelBildirimi> = emptyList(),
    val engeller: List<Engel> = emptyList(),
    val bildirimler: List<Bildirim> = emptyList()
)

class VeriDeposu(context: Context) {
    val klasorYolu: File = File(context.filesDir, "accessmap_veri").apply { mkdirs() }
    private val dosya = File(klasorYolu, "accessmap_veri.json")
    var bozukDosyaYedegi: File? = null
        private set

    fun yukle(): AppData {
        if (!dosya.exists()) return AppData()
        return try {
            val kok = JSONObject(dosya.readText())
            AppData(
                kullanicilar = kok.optJSONArray("Kullanicilar").kullaniciListesi(),
                engelBildirimleri = kok.optJSONArray("EngelBildirimleri").engelBildirimListesi(),
                engeller = kok.optJSONArray("Engeller").engelListesi(),
                bildirimler = kok.optJSONArray("Bildirimler").bildirimListesi()
            )
        } catch (_: JSONException) {
            val zaman = SimpleDateFormat("yyyyMMdd-HHmmss", Locale.US).format(Date())
            val yedek = File(klasorYolu, "accessmap_veri.json.bozuk-$zaman")
            if (dosya.renameTo(yedek)) bozukDosyaYedegi = yedek
            AppData()
        } catch (_: Exception) {
            AppData()
        }
    }

    fun kaydet(data: AppData) {
        klasorYolu.mkdirs()
        val kok = JSONObject()
        kok.put("Kullanicilar", JSONArray().apply { data.kullanicilar.forEach { put(it.json()) } })
        kok.put("EngelBildirimleri", JSONArray().apply { data.engelBildirimleri.forEach { put(it.json()) } })
        kok.put("Engeller", JSONArray().apply { data.engeller.forEach { put(it.json()) } })
        kok.put("Bildirimler", JSONArray().apply { data.bildirimler.forEach { put(it.json()) } })
        val gecici = File(klasorYolu, "accessmap_veri.json.tmp")
        gecici.writeText(kok.toString(2))
        if (!gecici.renameTo(dosya)) {
            dosya.delete()
            if (!gecici.renameTo(dosya)) throw java.io.IOException("Veri dosyası yazılamadı.")
        }
    }

    private fun JSONArray?.kullaniciListesi(): List<Kullanici> {
        if (this == null) return emptyList()
        val liste = ArrayList<Kullanici>()
        for (i in 0 until length()) {
            val o = optJSONObject(i) ?: continue
            liste.add(
                Kullanici(
                    id = o.getInt("Id"), adSoyad = o.getString("AdSoyad"), email = o.getString("Email"),
                    sifreHash = o.optString("SifreHash"), telefon = o.optString("Telefon"),
                    kayitTarihi = Tarih.isoDan(o.optString("KayitTarihi")),
                    rampaTercihi = o.optBoolean("RampaTercihi"), merdivensizRota = o.optBoolean("MerdivensizRota"),
                    azEgimliRota = o.optBoolean("AzEgimliRota"), yonetici = o.optString("tur") == "Yonetici",
                    yetkiSeviyesi = o.optString("YetkiSeviyesi", "Yonetici"),
                    gorevAlani = o.optString("GorevAlani"),
                    bildirimOnayYetkisi = o.optBoolean("BildirimOnayYetkisi", true)
                )
            )
        }
        return liste
    }

    private fun JSONArray?.engelBildirimListesi(): List<EngelBildirimi> {
        if (this == null) return emptyList()
        val liste = ArrayList<EngelBildirimi>()
        for (i in 0 until length()) {
            val o = optJSONObject(i) ?: continue
            liste.add(
                EngelBildirimi(
                    id = o.getInt("Id"), kullaniciId = o.getInt("KullaniciId"), konumId = o.getInt("KonumId"),
                    engelTuru = o.optString("EngelTuru"), aciklama = o.optString("Aciklama"),
                    aciliyet = o.optString("Aciliyet", "Normal"), fotografYolu = o.optString("FotografYolu"),
                    enlem = o.optDouble("Enlem", 0.0), boylam = o.optDouble("Boylam", 0.0),
                    bildirimTarihi = Tarih.isoDan(o.optString("BildirimTarihi")),
                    durum = o.optString("Durum", EngelBildirimi.DurumBekliyor),
                    inceleyenYoneticiId = if (o.isNull("InceleyenYoneticiId")) null else o.optInt("InceleyenYoneticiId")
                )
            )
        }
        return liste
    }

    private fun JSONArray?.engelListesi(): List<Engel> {
        if (this == null) return emptyList()
        val liste = ArrayList<Engel>()
        for (i in 0 until length()) {
            val o = optJSONObject(i) ?: continue
            liste.add(
                Engel(
                    id = o.getInt("Id"), konumId = o.getInt("KonumId"), engelTuru = o.optString("EngelTuru"),
                    aciklama = o.optString("Aciklama"), aciliyet = o.optString("Aciliyet", "Normal"),
                    aktifMi = o.optBoolean("AktifMi", true), enlem = o.optDouble("Enlem", 0.0),
                    boylam = o.optDouble("Boylam", 0.0), kaynakBildirimId = o.optInt("KaynakBildirimId"),
                    bitisTarihi = if (o.isNull("BitisTarihi")) null else Tarih.isoDan(o.optString("BitisTarihi"))
                )
            )
        }
        return liste
    }

    private fun JSONArray?.bildirimListesi(): List<Bildirim> {
        if (this == null) return emptyList()
        val liste = ArrayList<Bildirim>()
        for (i in 0 until length()) {
            val o = optJSONObject(i) ?: continue
            liste.add(
                Bildirim(
                    id = o.getInt("Id"), kullaniciId = o.getInt("KullaniciId"), baslik = o.optString("Baslik"),
                    mesaj = o.optString("Mesaj"), bildirimTuru = o.optString("BildirimTuru", Bildirim.TurBilgi),
                    tarih = Tarih.isoDan(o.optString("Tarih")), okunduMu = o.optBoolean("OkunduMu")
                )
            )
        }
        return liste
    }

    private fun Kullanici.json(): JSONObject = JSONObject().apply {
        put("tur", if (yonetici) "Yonetici" else "Kullanici")
        put("Id", id); put("AdSoyad", adSoyad); put("Email", email); put("SifreHash", sifreHash)
        put("Telefon", telefon); put("KayitTarihi", Tarih.iso(kayitTarihi))
        put("RampaTercihi", rampaTercihi); put("MerdivensizRota", merdivensizRota); put("AzEgimliRota", azEgimliRota)
        if (yonetici) {
            put("YetkiSeviyesi", yetkiSeviyesi); put("GorevAlani", gorevAlani); put("BildirimOnayYetkisi", bildirimOnayYetkisi)
        }
    }

    private fun EngelBildirimi.json(): JSONObject = JSONObject().apply {
        put("Id", id); put("KullaniciId", kullaniciId); put("KonumId", konumId); put("EngelTuru", engelTuru)
        put("Aciklama", aciklama); put("Aciliyet", aciliyet); put("FotografYolu", fotografYolu)
        put("Enlem", enlem); put("Boylam", boylam); put("BildirimTarihi", Tarih.iso(bildirimTarihi))
        put("Durum", durum); put("InceleyenYoneticiId", inceleyenYoneticiId ?: JSONObject.NULL)
    }

    private fun Engel.json(): JSONObject = JSONObject().apply {
        put("Id", id); put("KonumId", konumId); put("EngelTuru", engelTuru); put("Aciklama", aciklama)
        put("Aciliyet", aciliyet); put("AktifMi", aktifMi); put("Enlem", enlem); put("Boylam", boylam)
        put("KaynakBildirimId", kaynakBildirimId); put("BitisTarihi", bitisTarihi?.let { Tarih.iso(it) } ?: JSONObject.NULL)
    }

    private fun Bildirim.json(): JSONObject = JSONObject().apply {
        put("Id", id); put("KullaniciId", kullaniciId); put("Baslik", baslik); put("Mesaj", mesaj)
        put("BildirimTuru", bildirimTuru); put("Tarih", Tarih.iso(tarih)); put("OkunduMu", okunduMu)
    }
}
