package com.fatma.accessMap.data

import java.security.MessageDigest
import java.security.SecureRandom
import java.text.SimpleDateFormat
import java.util.Date
import java.util.Locale
import java.util.TimeZone
import javax.crypto.Mac
import javax.crypto.spec.SecretKeySpec

data class Kullanici(
    val id: Int,
    val adSoyad: String,
    val email: String,
    val sifreHash: String,
    val telefon: String = "",
    val kayitTarihi: Long = System.currentTimeMillis(),
    val rampaTercihi: Boolean = false,
    val merdivensizRota: Boolean = false,
    val azEgimliRota: Boolean = false,
    val yonetici: Boolean = false,
    val yetkiSeviyesi: String = "Yonetici",
    val gorevAlani: String = "",
    val bildirimOnayYetkisi: Boolean = true
) {
    val rolAdi: String get() = if (yonetici) "Yönetici" else "Standart Kullanıcı"
    val bildirimIncelemeYetkisiVarMi: Boolean get() = yonetici && bildirimOnayYetkisi
}

data class EngelBildirimi(
    val id: Int,
    val kullaniciId: Int,
    val konumId: Int,
    val engelTuru: String,
    val aciklama: String,
    val aciliyet: String = "Normal",
    val fotografYolu: String = "",
    val enlem: Double,
    val boylam: Double,
    val bildirimTarihi: Long = System.currentTimeMillis(),
    val durum: String = DurumBekliyor,
    val inceleyenYoneticiId: Int? = null
) {
    val bekliyorMu get() = durum == DurumBekliyor
    companion object {
        const val DurumBekliyor = "Bekliyor"
        const val DurumOnaylandi = "Onaylandı"
        const val DurumReddedildi = "Reddedildi"
    }
}

data class Engel(
    val id: Int,
    val konumId: Int,
    val engelTuru: String,
    val aciklama: String = "",
    val aciliyet: String = "Normal",
    val aktifMi: Boolean = true,
    val enlem: Double,
    val boylam: Double,
    val kaynakBildirimId: Int = 0,
    val bitisTarihi: Long? = null
) {
    fun suresiDolduMu(simdi: Long = System.currentTimeMillis()) = bitisTarihi != null && bitisTarihi <= simdi
    fun gecerliMi(simdi: Long = System.currentTimeMillis()) = aktifMi && !suresiDolduMu(simdi)
}

data class Bildirim(
    val id: Int,
    val kullaniciId: Int,
    val baslik: String,
    val mesaj: String,
    val bildirimTuru: String = TurBilgi,
    val tarih: Long = System.currentTimeMillis(),
    val okunduMu: Boolean = false
) {
    companion object {
        const val TurEngel = "Engel"
        const val TurRota = "Rota"
        const val TurBilgi = "Bilgi"
    }
}

class DogrulamaHatasi(message: String) : Exception(message)

object ParolaHasher {
    private const val TEKRAR = 100_000
    private const val TUZ_UZUNLUGU = 16
    private const val OZET_UZUNLUGU = 32

    fun hashle(parola: String): String {
        require(parola.isNotEmpty())
        val tuz = ByteArray(TUZ_UZUNLUGU).also { SecureRandom().nextBytes(it) }
        val ozet = turet(parola, tuz, TEKRAR, OZET_UZUNLUGU)
        val ayrac = "$"
        return "PBKDF2$ayrac$TEKRAR$ayrac${Base64Kod.kodla(tuz)}$ayrac${Base64Kod.kodla(ozet)}"
    }

    fun dogrula(parola: String, saklananHash: String): Boolean {
        if (parola.isEmpty() || saklananHash.isEmpty()) return false
        val parcalar = saklananHash.split('$')
        if (parcalar.size != 4 || parcalar[0] != "PBKDF2") return false
        val tekrar = parcalar[1].toIntOrNull() ?: return false
        return try {
            val tuz = Base64Kod.coz(parcalar[2]) ?: return false
            val beklenen = Base64Kod.coz(parcalar[3]) ?: return false
            val hesaplanan = turet(parola, tuz, tekrar, beklenen.size)
            MessageDigest.isEqual(hesaplanan, beklenen)
        } catch (_: Exception) {
            false
        }
    }

    // PBKDF2-HMAC-SHA256; API 24-25'te SecretKeyFactory algoritması bulunmadığı için elle uygulanır.
    private fun turet(parola: String, tuz: ByteArray, tekrar: Int, uzunluk: Int): ByteArray {
        val mac = Mac.getInstance("HmacSHA256")
        val parolaBaytlari = parola.toByteArray(Charsets.UTF_8)
        mac.init(SecretKeySpec(parolaBaytlari, "HmacSHA256"))
        val hLen = 32
        val blokSayisi = (uzunluk + hLen - 1) / hLen
        val sonuc = ByteArray(blokSayisi * hLen)
        for (blok in 1..blokSayisi) {
            val u = ByteArray(hLen)
            mac.update(tuz)
            mac.update(byteArrayOf((blok ushr 24).toByte(), (blok ushr 16).toByte(), (blok ushr 8).toByte(), blok.toByte()))
            mac.doFinal(u, 0)
            var t = u.copyOf()
            for (i in 1 until tekrar) {
                val v = mac.doFinal(u)
                for (j in 0 until hLen) {
                    u[j] = v[j]
                    t[j] = (t[j].toInt() xor v[j].toInt()).toByte()
                }
            }
            System.arraycopy(t, 0, sonuc, (blok - 1) * hLen, hLen)
        }
        return sonuc.copyOf(uzunluk)
    }
}

private object Base64Kod {
    private const val HARF = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/"

    fun kodla(veri: ByteArray): String {
        val sb = StringBuilder((veri.size + 2) / 3 * 4)
        var i = 0
        while (i < veri.size) {
            val b0 = veri[i].toInt() and 0xFF
            val b1 = if (i + 1 < veri.size) veri[i + 1].toInt() and 0xFF else 0
            val b2 = if (i + 2 < veri.size) veri[i + 2].toInt() and 0xFF else 0
            sb.append(HARF[b0 ushr 2])
            sb.append(HARF[((b0 and 3) shl 4) or (b1 ushr 4)])
            sb.append(if (i + 1 < veri.size) HARF[((b1 and 15) shl 2) or (b2 ushr 6)] else '=')
            sb.append(if (i + 2 < veri.size) HARF[b2 and 63] else '=')
            i += 3
        }
        return sb.toString()
    }

    fun coz(metin: String): ByteArray? {
        val anlam = IntArray(128) { -1 }
        for (i in HARF.indices) anlam[HARF[i].code] = i
        val cikti = ArrayList<Byte>()
        var i = 0
        while (i < metin.length) {
            if (i + 3 >= metin.length) return null
            val c0 = metin[i]; val c1 = metin[i + 1]; val c2 = metin[i + 2]; val c3 = metin[i + 3]
            val v0 = if (c0.code < 128) anlam[c0.code] else -1
            val v1 = if (c1.code < 128) anlam[c1.code] else -1
            val v2 = if (c2 == '=') 0 else if (c2.code < 128) anlam[c2.code] else -1
            val v3 = if (c3 == '=') 0 else if (c3.code < 128) anlam[c3.code] else -1
            if (v0 < 0 || v1 < 0 || v2 < 0 || v3 < 0) return null
            cikti.add(((v0 shl 2) or (v1 ushr 4)).toByte())
            if (c2 != '=') cikti.add((((v1 and 15) shl 4) or (v2 ushr 2)).toByte())
            if (c3 != '=') cikti.add((((v2 and 3) shl 6) or v3).toByte())
            i += 4
        }
        return cikti.toByteArray()
    }
}

object Tarih {
    private val tr = Locale("tr", "TR")

    fun iso(tarih: Long): String {
        val f = SimpleDateFormat("yyyy-MM-dd'T'HH:mm:ss.SSS'Z'", Locale.US)
        f.timeZone = TimeZone.getTimeZone("UTC")
        return f.format(Date(tarih))
    }

    fun isoDan(metin: String?, varsayilan: Long = System.currentTimeMillis()): Long {
        if (metin.isNullOrBlank()) return varsayilan
        for (desen in listOf("yyyy-MM-dd'T'HH:mm:ss.SSS'Z'", "yyyy-MM-dd'T'HH:mm:ssXXX", "yyyy-MM-dd'T'HH:mm:ss.SSSXXX")) {
            try {
                val f = SimpleDateFormat(desen, Locale.US)
                if (desen.endsWith("'Z'")) f.timeZone = TimeZone.getTimeZone("UTC")
                return f.parse(metin)?.time ?: varsayilan
            } catch (_: Exception) { }
        }
        return varsayilan
    }

    fun kisaca(tarih: Long): String = SimpleDateFormat("dd.MM.yy HH:mm", tr).format(Date(tarih))
    fun tarihUzun(tarih: Long): String = SimpleDateFormat("dd.MM.yyyy HH:mm", tr).format(Date(tarih))
    fun gun(tarih: Long): String = SimpleDateFormat("dd.MM.yyyy", tr).format(Date(tarih))
    fun profilTarihi(tarih: Long): String = SimpleDateFormat("d MMMM yyyy", tr).format(Date(tarih))

    fun bildirimTarihi(tarih: Long): String {
        val bugun = SimpleDateFormat("yyyyMMdd", tr).format(Date())
        val gun = SimpleDateFormat("yyyyMMdd", tr).format(Date(tarih))
        val dun = SimpleDateFormat("yyyyMMdd", tr).format(Date(System.currentTimeMillis() - 86_400_000))
        return when (gun) {
            bugun -> "Bugün · " + SimpleDateFormat("HH:mm", tr).format(Date(tarih))
            dun -> "Dün · " + SimpleDateFormat("HH:mm", tr).format(Date(tarih))
            else -> SimpleDateFormat("d MMMM yyyy · HH:mm", tr).format(Date(tarih))
        }
    }
}
