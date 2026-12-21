package com.fatma.accessMap.core

import java.util.Locale
import kotlin.math.abs
import kotlin.math.atan2
import kotlin.math.cos
import kotlin.math.max
import kotlin.math.min
import kotlin.math.sin
import kotlin.math.sqrt

data class Koordinat(val enlem: Double, val boylam: Double) {
    init {
        require(enlem in -90.0..90.0)
        require(boylam in -180.0..180.0)
    }

    fun mesafeMetre(diger: Koordinat): Double {
        fun rad(d: Double) = d * Math.PI / 180.0
        val e1 = rad(enlem); val e2 = rad(diger.enlem)
        val de = rad(diger.enlem - enlem); val db = rad(diger.boylam - boylam)
        val a = sin(de / 2) * sin(de / 2) + cos(e1) * cos(e2) * sin(db / 2) * sin(db / 2)
        return 6371000.0 * 2 * atan2(sqrt(a), sqrt(1 - a))
    }

    fun parcayaUzaklikMetre(a: Koordinat, b: Koordinat): Pair<Double, Double> {
        val metreEnlem = 111320.0
        val metreBoylam = 111320.0 * cos(Math.toRadians(enlem))
        val ax = (a.boylam - boylam) * metreBoylam; val ay = (a.enlem - enlem) * metreEnlem
        val bx = (b.boylam - boylam) * metreBoylam; val by = (b.enlem - enlem) * metreEnlem
        val dx = bx - ax; val dy = by - ay
        val uzunlukKare = dx * dx + dy * dy
        val oran = if (uzunlukKare == 0.0) 0.0 else (-(ax * dx + ay * dy) / uzunlukKare).coerceIn(0.0, 1.0)
        val ex = ax + oran * dx; val ey = ay + oran * dy
        return sqrt(ex * ex + ey * ey) to oran
    }

    override fun toString(): String = String.format(Locale.US, "%.6f, %.6f", enlem, boylam)
}

data class Konum(
    val id: Int,
    val ad: String,
    val enlem: Double,
    val boylam: Double,
    val giris: Koordinat? = null
) {
    val koordinat get() = Koordinat(enlem, boylam)
}

object KampusKonumlari {
    val tumu: List<Konum> = listOf(
        Konum(1, "Teknoloji Fakültesi", 37.165943, 28.373125),
        Konum(2, "Mühendislik Fakültesi", 37.161525, 28.375505),
        Konum(3, "Öğrenci Sarayı (Yemekhane)", 37.164968, 28.376735, Koordinat(37.164930, 28.376606)),
        Konum(4, "Turizm Fakültesi", 37.164970, 28.377597),
        Konum(5, "İlahiyat Fakültesi", 37.165072, 28.378123),
        Konum(6, "Camii", 37.164902, 28.378916),
        Konum(7, "Güzel Sanatlar Eğitim Fakültesi", 37.165704, 28.377287),
        Konum(8, "Enformatik", 37.163190, 28.374197),
        Konum(9, "Fen-Edebiyat Fakültesi", 37.163976, 28.373693),
        Konum(10, "İktisadi ve İdari Bilimler Fakültesi", 37.164686, 28.375055),
        Konum(11, "İktisat Kantin", 37.164777, 28.375212),
        Konum(12, "Eğitim Arka Kapı", 37.165080, 28.373714),
        Konum(13, "Eğitim Ön Kapı", 37.165456, 28.373393),
        Konum(14, "Havuz", 37.167541, 28.377909),
        Konum(15, "Kapalı Spor Salonu", 37.167310, 28.377320),
        Konum(16, "Spor Bilimleri Fakültesi", 37.167169, 28.374596),
        Konum(17, "Su Ürünleri Fakültesi", 37.171231, 28.373781),
        Konum(18, "Mimarlık Fakültesi", 37.170834, 28.374454),
        Konum(19, "Yabancı Diller Yüksek Okulu", 37.169646, 28.374755),
        Konum(20, "Mavi Çatı Öğrenci Toplulukları Merkezi", 37.170774, 28.375258),
        Konum(21, "Nazar Kafe", 37.164081, 28.374336),
        Konum(22, "Kütüphane", 37.163382, 28.372159),
        Konum(23, "Rektörlük", 37.163903, 28.371022),
        Konum(24, "Atatürk Kültür Merkezi", 37.165184, 28.370229),
        Konum(25, "Araştırma Laboratuvarları Merkezi", 37.161671, 28.369113),
        Konum(26, "Residorm Muğla Öğrenci Yurdu", 37.170022, 28.376694),
        Konum(27, "Stadyum", 37.168350, 28.376487),
        Konum(28, "Sosyal Bilimler Enstitüsü", 37.166230, 28.376178)
    )

    fun bul(id: Int): Konum? = tumu.firstOrNull { it.id == id }

    fun enYakin(nokta: Koordinat): Konum =
        tumu.minByOrNull { it.koordinat.mesafeMetre(nokta) }!!

    fun ara(aranan: String): List<Konum> {
        if (aranan.isBlank()) return emptyList()
        val sade = sadelestir(aranan.trim())
        return tumu.filter { sadelestir(it.ad).contains(sade) }
    }

    private fun sadelestir(metin: String): String {
        val kucuk = metin.lowercase(Locale("tr", "TR"))
        return buildString {
            for (c in kucuk) append(when (c) {
                'ç' -> 'c'; 'ğ' -> 'g'; 'ı' -> 'i'; 'ö' -> 'o'; 'ş' -> 's'; 'ü' -> 'u'
                'â' -> 'a'; 'î' -> 'i'; 'û' -> 'u'; else -> c
            })
        }
    }
}

class YolDugumu(val id: Long, val nokta: Koordinat) {
    val kenarlar = mutableListOf<YolKenari>()
}

class YolKenari(
    val baslangic: YolDugumu,
    val bitis: YolDugumu,
    val yolTuru: String,
    val yolAdi: String,
    val yuzey: String,
    val kullaniciEklemesiMi: Boolean
) {
    val uzunlukMetre = baslangic.nokta.mesafeMetre(bitis.nokta)
    val merdivenMi get() = yolTuru == "steps"
    val yayaYoluMu get() = yolTuru in setOf("footway", "path", "pedestrian", "steps")
    val anaCaddeMi get() = yolTuru in setOf("primary", "secondary", "tertiary")
    val kaplamasizMi get() = yolTuru == "track" || yuzey in setOf(
        "unpaved", "gravel", "dirt", "ground", "grass", "sand", "mud", "earth", "pebblestone"
    )

    fun digerUc(dugum: YolDugumu) = if (dugum === baslangic) bitis else baslangic
}

class YolAgi private constructor() {
    val dugumler = HashMap<Long, YolDugumu>()
    val kenarlar = ArrayList<YolKenari>()
    var veriKaynagi = ""
    var veriTarihi = ""

    companion object {
        fun jsonDanOlustur(json: String): YolAgi {
            val ag = YolAgi()
            val kok = MiniJson.parse(json) as Map<*, *>
            ag.veriKaynagi = kok["kaynak"] as? String ?: ""
            ag.veriTarihi = kok["indirmeTarihi"] as? String ?: ""
            val dugumler = kok["dugumler"] as List<*>
            for (d in dugumler) {
                val satir = d as List<*>
                val dugum = YolDugumu((satir[0] as Number).toLong(), Koordinat((satir[1] as Number).toDouble(), (satir[2] as Number).toDouble()))
                ag.dugumler[dugum.id] = dugum
            }
            val yollar = kok["yollar"] as List<*>
            for (yil in yollar) {
                val y = yil as Map<*, *>
                val idler = y["dugumler"] as List<*>
                val tur = y["tur"] as? String ?: ""
                val ad = y["ad"] as? String ?: ""
                val yuzey = y["yuzey"] as? String ?: ""
                val kullanici = y["kaynak"] as? String == "kullanici"
                for (j in 0 until idler.size - 1) {
                    val a = ag.dugumler[(idler[j] as Number).toLong()] ?: continue
                    val b = ag.dugumler[(idler[j + 1] as Number).toLong()] ?: continue
                    if (a === b) continue
                    val kenar = YolKenari(a, b, tur, ad, yuzey, kullanici)
                    ag.kenarlar.add(kenar)
                    a.kenarlar.add(kenar)
                    b.kenarlar.add(kenar)
                }
            }
            return ag
        }
    }
}

// .NET PriorityQueue ile aynı 4'lü yığın ve eşit öncelik sırası; masaüstü ile birebir aynı rotayı seçer.
private class DotNetKuyrugu {
    private var dugumler = arrayOfNulls<Long>(16)
    private var oncelikler = DoubleArray(16)
    private var boyut = 0

    fun bosDegilMi() = boyut > 0

    fun ekle(dugum: Long, oncelik: Double) {
        if (boyut == dugumler.size) {
            dugumler = dugumler.copyOf(boyut * 2)
            oncelikler = oncelikler.copyOf(boyut * 2)
        }
        var i = boyut++
        dugumler[i] = dugum; oncelikler[i] = oncelik
        val eklenecekDugum = dugum; val eklenecekOncelik = oncelik
        while (i > 0) {
            val ebeveyn = (i - 1) / 4
            if (eklenecekOncelik >= oncelikler[ebeveyn]) break
            dugumler[i] = dugumler[ebeveyn]; oncelikler[i] = oncelikler[ebeveyn]
            i = ebeveyn
        }
        dugumler[i] = eklenecekDugum; oncelikler[i] = eklenecekOncelik
    }

    fun cikar(): Pair<Long, Double> {
        val kokDugum = dugumler[0]!!; val kokOncelik = oncelikler[0]
        boyut--
        if (boyut > 0) {
            val sonDugum = dugumler[boyut]!!; val sonOncelik = oncelikler[boyut]
            var i = 0
            while (true) {
                val ilkCocuk = 4 * i + 1
                if (ilkCocuk >= boyut) break
                var enKucuk = ilkCocuk
                var enKucukOncelik = oncelikler[ilkCocuk]
                val sonCocuk = minOf(ilkCocuk + 4, boyut)
                for (c in ilkCocuk + 1 until sonCocuk) {
                    if (oncelikler[c] < enKucukOncelik) {
                        enKucuk = c; enKucukOncelik = oncelikler[c]
                    }
                }
                if (sonOncelik <= enKucukOncelik) break
                dugumler[i] = dugumler[enKucuk]; oncelikler[i] = oncelikler[enKucuk]
                i = enKucuk
            }
            dugumler[i] = sonDugum; oncelikler[i] = sonOncelik
        }
        dugumler[boyut] = null
        return kokDugum to kokOncelik
    }
}

// Kampüs yol ağı dosyası için küçük, bağımsız JSON okuyucu (Android dışı birim testlerinde de çalışır).
private object MiniJson {
    fun parse(metin: String): Any? {
        val p = Parser(metin)
        return p.deger()
    }

    private class Parser(val s: String) {
        var i = 0
        fun bosluk() { while (i < s.length && s[i].isWhitespace()) i++ }
        fun deger(): Any? {
            bosluk()
            return when (val c = s[i]) {
                '{' -> nesne()
                '[' -> dizi()
                '"' -> metin()
                't' -> { i += 4; true }
                'f' -> { i += 5; false }
                'n' -> { i += 4; null }
                else -> sayi()
            }
        }
        fun nesne(): Map<String, Any?> {
            val m = LinkedHashMap<String, Any?>()
            i++
            bosluk()
            if (s[i] == '}') { i++; return m }
            while (true) {
                bosluk(); val k = metin(); bosluk(); i++ // :
                m[k] = deger(); bosluk()
                if (s[i] == ',') { i++; continue }
                i++; return m
            }
        }
        fun dizi(): List<Any?> {
            val l = ArrayList<Any?>()
            i++; bosluk()
            if (s[i] == ']') { i++; return l }
            while (true) {
                l.add(deger()); bosluk()
                if (s[i] == ',') { i++; continue }
                i++; return l
            }
        }
        fun metin(): String {
            i++
            val sb = StringBuilder()
            while (true) {
                val c = s[i++]
                if (c == '"') return sb.toString()
                if (c == '\\') {
                    when (val e = s[i++]) {
                        'n' -> sb.append('\n'); 'r' -> sb.append('\r'); 't' -> sb.append('\t')
                        'u' -> { sb.append(s.substring(i, i + 4).toInt(16).toChar()); i += 4 }
                        else -> sb.append(e)
                    }
                } else sb.append(c)
            }
        }
        fun sayi(): Number {
            val bas = i
            while (i < s.length && (s[i].isDigit() || s[i] in "+-.eE")) i++
            val parca = s.substring(bas, i)
            return if (parca.any { it in ".eE" }) parca.toDouble() else parca.toLong()
        }
    }
}

data class EngelNoktasi(val enlem: Double, val boylam: Double) {
    val nokta get() = Koordinat(enlem, boylam)
}

data class Rota(
    val id: Int,
    val baslangicId: Int,
    val hedefId: Int,
    val rotaTuru: String,
    val yolNoktalari: List<Koordinat>,
    val uyarilar: List<String>,
    val merdivenliBolumler: List<Pair<Koordinat, Koordinat>>,
    val mesafeMetre: Double,
    val tahminiSureDakika: Double,
    val erisilebilirlikPuani: Double,
    val merdivenIceriyorMu: Boolean
)

abstract class RotaYontemi(val ad: String) {
    abstract val yurumeHiziMetreDakika: Double
    abstract fun aciklamaGetir(): String
    open fun uyariGetir(): String = "Rota bilgileri kontrol edilmelidir."
    open fun bulunamadiMesajiGetir(): String =
        "\"$ad\" ile bu iki nokta arasında kampüs yol ağında bir bağlantı bulunamadı."

    protected open fun kenarKullanilabilirMi(kenar: YolKenari) = true
    protected open fun kenarMaliyetCarpani(kenar: YolKenari) = 1.0
    protected open val engelYanindanGecebilirMi get() = true

    private data class Baglanti(
        val kenar: YolKenari, val oran: Double, val binaUzaklikMetre: Double
    ) {
        val nokta = Koordinat(
            kenar.baslangic.nokta.enlem + (kenar.bitis.nokta.enlem - kenar.baslangic.nokta.enlem) * oran,
            kenar.baslangic.nokta.boylam + (kenar.bitis.nokta.boylam - kenar.baslangic.nokta.boylam) * oran
        )
        val baslangicaUzaklikMetre = kenar.uzunlukMetre * oran
        fun ucaUzaklikMetre(uc: YolDugumu) =
            if (uc === kenar.baslangic) baslangicaUzaklikMetre else kenar.uzunlukMetre - baslangicaUzaklikMetre
    }

    private data class Adim(
        val kaynak: Long, val hedef: Long, val kaynakNokta: Koordinat,
        val hedefNokta: Koordinat, val uzunlukMetre: Double, val kenar: YolKenari
    )

    private class YolSonucu(val baslangic: Baglanti, val hedef: Baglanti, val adimlar: List<Adim>) {
        val toplamMetre: Double =
            baslangic.binaUzaklikMetre + adimlar.sumOf { it.uzunlukMetre } + hedef.binaUzaklikMetre
    }

    fun rotaOlustur(
        yolAgi: YolAgi, baslangic: Konum, hedef: Konum, aktifEngeller: List<EngelNoktasi>
    ): Rota? {
        require(baslangic.id != hedef.id) { "Başlangıç ve hedef aynı konum olamaz." }
        val kullanilabilir = yolAgi.kenarlar.filter { kenarKullanilabilirMi(it) }.toHashSet()
        val engelDisi = kullanilabilir.filter { !engelYakinindaMi(it, aktifEngeller) }.toHashSet()
        val sonuc = yolBul(yolAgi, engelDisi, baslangic, hedef)

        if (aktifEngeller.isEmpty() || engelDisi.size == kullanilabilir.size)
            return sonuc?.let { rotaNesnesiOlustur(baslangic, hedef, it, aktifEngeller) }

        val engelYokSayilarak = yolBul(yolAgi, kullanilabilir, baslangic, hedef)
        if (sonuc != null) {
            val rota = rotaNesnesiOlustur(baslangic, hedef, sonuc, aktifEngeller)
            val uyarilar = rota.uyarilar.toMutableList()
            if (engelYokSayilarak != null && engelYokSayilarak.adimlar.any { engelYakinindaMi(it.kenar, aktifEngeller) }) {
                val fark = sonuc.toplamMetre - engelYokSayilarak.toplamMetre
                uyarilar.add(
                    if (fark >= 1) "Onaylanmış bir engel nedeniyle rota alternatif bir yoldan yönlendirildi (yaklaşık ${fark.toInt()} m daha uzun)."
                    else "Onaylanmış bir engel nedeniyle rota alternatif bir yoldan yönlendirildi."
                )
            }
            return rota.copy(uyarilar = uyarilar.distinct())
        }

        if (engelYanindanGecebilirMi && engelYokSayilarak != null) {
            val rota = rotaNesnesiOlustur(baslangic, hedef, engelYokSayilarak, aktifEngeller)
            return rota.copy(uyarilar = (rota.uyarilar + "Engelden kaçınan bir yol bulunamadı; bu rota onaylanmış bir engelin yanından geçiyor.").distinct())
        }
        return null
    }

    private fun yolBul(yolAgi: YolAgi, kenarlar: Set<YolKenari>, baslangic: Konum, hedef: Konum): YolSonucu? {
        if (kenarlar.isEmpty()) return null
        val bb = enYakinBaglanti(baslangic.giris ?: baslangic.koordinat, kenarlar)
        val hb = enYakinBaglanti(hedef.giris ?: hedef.koordinat, kenarlar)
        val adimlar = enKisaYoluBul(yolAgi, kenarlar, bb, hb) ?: return null
        return YolSonucu(bb, hb, adimlar)
    }

    private fun enYakinBaglanti(nokta: Koordinat, kenarlar: Iterable<YolKenari>): Baglanti {
        var enYakin: Baglanti? = null
        var enYakinMerdivensiz: Baglanti? = null
        for (kenar in kenarlar) {
            val (uzaklik, oran) = nokta.parcayaUzaklikMetre(kenar.baslangic.nokta, kenar.bitis.nokta)
            if (enYakin == null || uzaklik < enYakin.binaUzaklikMetre) enYakin = Baglanti(kenar, oran, uzaklik)
            if (!kenar.merdivenMi && (enYakinMerdivensiz == null || uzaklik < enYakinMerdivensiz.binaUzaklikMetre))
                enYakinMerdivensiz = Baglanti(kenar, oran, uzaklik)
        }
        if (enYakinMerdivensiz != null && enYakinMerdivensiz.binaUzaklikMetre <= enYakin!!.binaUzaklikMetre + 15)
            return enYakinMerdivensiz
        return enYakin!!
    }

    private fun enKisaYoluBul(
        yolAgi: YolAgi, kullanilabilir: Set<YolKenari>, baslangic: Baglanti, hedef: Baglanti
    ): List<Adim>? {
        val basDugum = Long.MIN_VALUE
        val hedefDugum = Long.MIN_VALUE + 1
        val mesafe = HashMap<Long, Double>()
        val geldigi = HashMap<Long, Adim>()
        val kuyruk = DotNetKuyrugu()
        mesafe[basDugum] = 0.0
        kuyruk.ekle(basDugum, 0.0)
        while (kuyruk.bosDegilMi()) {
            val (dugum, dugumMesafesi) = kuyruk.cikar()
            if (dugum == hedefDugum) break
            if (dugumMesafesi > (mesafe[dugum] ?: Double.MAX_VALUE)) continue
            for (adim in komsulariGetir(yolAgi, dugum, kullanilabilir, baslangic, hedef)) {
                val yeni = dugumMesafesi + adim.uzunlukMetre * kenarMaliyetCarpani(adim.kenar)
                val eski = mesafe[adim.hedef]
                if (eski == null || yeni < eski) {
                    mesafe[adim.hedef] = yeni
                    geldigi[adim.hedef] = adim
                    kuyruk.ekle(adim.hedef, yeni)
                }
            }
        }
        if (!geldigi.containsKey(hedefDugum)) return null
        val yol = ArrayList<Adim>()
        var simdi = hedefDugum
        while (simdi != basDugum) {
            val adim = geldigi[simdi] ?: return null
            yol.add(adim)
            simdi = adim.kaynak
        }
        yol.reverse()
        return yol
    }

    private fun komsulariGetir(
        yolAgi: YolAgi, dugumId: Long, kullanilabilir: Set<YolKenari>, baslangic: Baglanti, hedef: Baglanti
    ): List<Adim> {
        val basDugum = Long.MIN_VALUE
        val hedefDugum = Long.MIN_VALUE + 1
        val komsular = ArrayList<Adim>()
        if (dugumId == basDugum) {
            val k = baslangic.kenar
            komsular.add(Adim(basDugum, k.baslangic.id, baslangic.nokta, k.baslangic.nokta, baslangic.ucaUzaklikMetre(k.baslangic), k))
            komsular.add(Adim(basDugum, k.bitis.id, baslangic.nokta, k.bitis.nokta, baslangic.ucaUzaklikMetre(k.bitis), k))
            if (k === hedef.kenar) {
                val fark = abs(baslangic.baslangicaUzaklikMetre - hedef.baslangicaUzaklikMetre)
                komsular.add(Adim(basDugum, hedefDugum, baslangic.nokta, hedef.nokta, fark, k))
            }
            return komsular
        }
        val dugum = yolAgi.dugumler[dugumId] ?: return komsular
        for (kenar in dugum.kenarlar) {
            if (kenar !in kullanilabilir) continue
            val komsu = kenar.digerUc(dugum)
            komsular.add(Adim(dugumId, komsu.id, dugum.nokta, komsu.nokta, kenar.uzunlukMetre, kenar))
            if (kenar === hedef.kenar) {
                komsular.add(Adim(dugumId, hedefDugum, dugum.nokta, hedef.nokta, hedef.ucaUzaklikMetre(dugum), kenar))
            }
        }
        return komsular
    }

    private fun rotaNesnesiOlustur(
        baslangic: Konum, hedef: Konum, sonuc: YolSonucu, aktifEngeller: List<EngelNoktasi>
    ): Rota {
        val noktalar = ArrayList<Koordinat>()
        val uyarilar = ArrayList<String>()
        val merdivenler = ArrayList<Pair<Koordinat, Koordinat>>()
        noktalar.add(baslangic.koordinat)
        baslangic.giris?.let { noktalar.add(it) }
        noktalar.add(sonuc.baslangic.nokta)

        var yolAgiMesafesi = 0.0
        var merdivenMesafesi = 0.0
        var kaplamasizMesafe = 0.0
        for (adim in sonuc.adimlar) {
            noktalar.add(adim.hedefNokta)
            yolAgiMesafesi += adim.uzunlukMetre
            if (adim.kenar.merdivenMi) {
                merdivenMesafesi += adim.uzunlukMetre
                merdivenler.add(adim.kaynakNokta to adim.hedefNokta)
            }
            if (adim.kenar.kaplamasizMi) kaplamasizMesafe += adim.uzunlukMetre
        }
        hedef.giris?.let { noktalar.add(it) }
        noktalar.add(hedef.koordinat)

        val binaBaglantilari = sonuc.baslangic.binaUzaklikMetre + sonuc.hedef.binaUzaklikMetre
        val toplamMesafe = yolAgiMesafesi + binaBaglantilari
        val sure = toplamMesafe / yurumeHiziMetreDakika
        val uygunOran = if (yolAgiMesafesi > 0)
            (yolAgiMesafesi - merdivenMesafesi - kaplamasizMesafe) / yolAgiMesafesi * 100 else 100.0
        val merdivenVar = merdivenMesafesi > 0
        if (merdivenVar) uyarilar.add("Rota yaklaşık ${merdivenMesafesi.toInt()} m merdivenli bölüm içeriyor.")
        if (kaplamasizMesafe > 0) uyarilar.add("Rota yaklaşık ${kaplamasizMesafe.toInt()} m kaplamasız (toprak/çakıl) yol içeriyor.")
        val kullaniciYolu = sonuc.adimlar.filter { it.kenar.kullaniciEklemesiMi }.sumOf { it.uzunlukMetre }
        if (kullaniciYolu > 0) uyarilar.add(
            "Rotanın yaklaşık ${kullaniciYolu.toInt()} m'si OpenStreetMap'te bulunmayan, kullanıcıların bildirdiği yürüme yolundan geçer; konumu birkaç metre sapabilir."
        )
        if (sonuc.adimlar.any { engelYakinindaMi(it.kenar, aktifEngeller) })
            uyarilar.add("Rota, onaylanmış bir engel bildiriminin yakınından geçiyor.")

        sonRotaId++
        return Rota(
            sonRotaId, baslangic.id, hedef.id, ad, noktalar, uyarilar, merdivenler, toplamMesafe,
            sure, (uygunOran.coerceIn(0.0, 100.0)), merdivenVar
        )
    }

    companion object {
        const val ENGEL_ETKI_MESAFESI = 25.0
        private var sonRotaId = 0
        fun engelYakinindaMi(kenar: YolKenari, aktifEngeller: List<EngelNoktasi>): Boolean =
            aktifEngeller.any { engel ->
                engel.nokta.parcayaUzaklikMetre(kenar.baslangic.nokta, kenar.bitis.nokta).first < ENGEL_ETKI_MESAFESI
            }
    }
}

class EnKisaRotaYontemi : RotaYontemi("En Kısa Rota") {
    override val yurumeHiziMetreDakika = 80.0
    override fun aciklamaGetir() =
        "Kampüs yol ağındaki en kısa yürüyüş güzergâhı hesaplanır. Merdivenli yollar da kullanılabilir."
}

open class EngelsizRotaYontemi(ad: String = "Engelsiz Rota (En Kısa)") : RotaYontemi(ad) {
    override val yurumeHiziMetreDakika = 60.0
    override fun aciklamaGetir() =
        "Merdivenli yollar, toprak/çakıl yollar ve onaylanmış engellerin bulunduğu bölümler kullanılmaz. Bunların dışındaki en kısa güzergâh seçilir."
    override fun uyariGetir() =
        "Kampüs verisinde eğim ve rampa bilgisi bulunmadığından eğimli bölümler hesaba katılamaz."
    override fun bulunamadiMesajiGetir() =
        "Bu iki nokta arasında merdivensiz ve kaplamalı bir bağlantı bulunamadı: kampüs verisine göre aradaki yollar merdivenli, toprak/çakıl ya da onaylanmış bir engelin yakınında. Merdivenli yolları da kullanan \"En Kısa Rota\"yı seçebilirsiniz."
    override val engelYanindanGecebilirMi = false
    override fun kenarKullanilabilirMi(kenar: YolKenari) = !kenar.merdivenMi && !kenar.kaplamasizMi
}

class AracYolundanUzakRotaYontemi : EngelsizRotaYontemi("Engelsiz Rota (Araç Yolundan Uzak)") {
    override fun aciklamaGetir() =
        "Merdivensiz ve kaplamalı yollar arasından yaya yollarını tercih eder. Araçların kullandığı sokak ve servis yolları ancak belirgin biçimde kısa olduğunda kullanılır; caddelerden daha da uzak durulur."
    override fun kenarMaliyetCarpani(kenar: YolKenari): Double = when {
        kenar.yayaYoluMu -> 1.0
        kenar.anaCaddeMi -> 2.0
        else -> 1.5
    }
}

class KayitliYolRotaYontemi : EngelsizRotaYontemi("Engelsiz Rota (Haritada Kayıtlı Yollar)") {
    override fun aciklamaGetir() =
        "Merdivensiz ve kaplamalı yollar arasından OpenStreetMap'te kayıtlı olanları tercih eder. Kullanıcıların çizerek bildirdiği yollar (yüzeyi ve tam konumu doğrulanmamış) ancak belirgin biçimde kısa olduğunda kullanılır."
    override fun kenarMaliyetCarpani(kenar: YolKenari) = if (kenar.kullaniciEklemesiMi) 2.0 else 1.0
}

object RotaYontemleri {
    val tumu: List<RotaYontemi> = listOf(
        EnKisaRotaYontemi(), EngelsizRotaYontemi(), AracYolundanUzakRotaYontemi(), KayitliYolRotaYontemi()
    )
}

fun mesafeMetni(metre: Double): String =
    if (metre >= 1000) String.format(Locale("tr", "TR"), "%.1f km", metre / 1000)
    else String.format(Locale("tr", "TR"), "%.0f m", metre)

fun rotaAdimSayisi(rota: Rota) = max(1, kotlin.math.ceil(rota.tahminiSureDakika).toInt())
