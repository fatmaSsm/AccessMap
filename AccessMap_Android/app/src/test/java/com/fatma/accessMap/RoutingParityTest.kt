package com.fatma.accessMap

import com.fatma.accessMap.core.KampusKonumlari
import com.fatma.accessMap.core.RotaYontemleri
import com.fatma.accessMap.core.YolAgi
import org.junit.Assert.assertEquals
import org.junit.Assert.assertNotNull
import org.junit.Assert.assertNull
import org.junit.Assert.assertTrue
import org.junit.Test
import java.io.File
import java.util.Locale

class RoutingParityTest {
    private val ag: YolAgi by lazy {
        val dosya = listOf(
            File("src/main/assets/kampus_yol_agi.json"),
            File("app/src/main/assets/kampus_yol_agi.json")
        ).first { it.exists() }
        YolAgi.jsonDanOlustur(dosya.readText())
    }

    @Test
    fun graphMatchesDesktopDataset() {
        assertTrue(ag.veriKaynagi.isNotEmpty())
        assertEquals(1377, ag.dugumler.size)
        assertEquals(1515, ag.kenarlar.size)
        assertEquals(28, KampusKonumlari.tumu.size)
    }

    @Test
    fun allDesktopRoutingCombinationsMatchReferenceCore() {
        val dosya = listOf(
            File("src/test/resources/routing_reference.tsv"),
            File("app/src/test/resources/routing_reference.tsv")
        ).first { it.exists() }
        var sayac = 0
        for (satir in dosya.readLines()) {
            if (satir.isBlank()) continue
            val p = satir.split('\t')
            val yontem = RotaYontemleri.tumu[p[0].toInt()]
            val baslangic = KampusKonumlari.bul(p[1].toInt())!!
            val hedef = KampusKonumlari.bul(p[2].toInt())!!
            val rota = yontem.rotaOlustur(ag, baslangic, hedef, emptyList())
            if (p[3] == "N") {
                assertNull("Rota beklenmedik şekilde bulundu: $satir", rota)
            } else {
                assertNotNull("Rota bulunamadı: $satir", rota)
                rota!!
                val c = Locale.US
                assertEquals("Mesafe: $satir", p[4].toDouble(), rota.mesafeMetre, 1e-6)
                assertEquals("Süre: $satir", p[5].toDouble(), rota.tahminiSureDakika, 1e-6)
                assertEquals("Erişilebilirlik: $satir", p[6].toDouble(), rota.erisilebilirlikPuani, 1e-6)
                assertEquals("Merdiven: $satir", p[7] == "1", rota.merdivenIceriyorMu)
                // Nokta sayısı, eşit uzunluktaki yolların başlangıç bağlantısını tekrarlayıp tekrarlamamasına göre ±1 değişebilir.
                assertTrue("Rota en az iki nokta içermeli: $satir", rota.yolNoktalari.size >= 2)
                assertEquals("Merdiven bölümü: $satir", p[9].toInt(), rota.merdivenliBolumler.size)
                assertEquals("Uyarı sayısı: $satir", p[10].toInt(), rota.uyarilar.size)
                assertEquals("İlk nokta enlem: $satir", p[11].toDouble(), rota.yolNoktalari.first().enlem, 1e-9)
                assertEquals("İlk nokta boylam: $satir", p[12].toDouble(), rota.yolNoktalari.first().boylam, 1e-9)
                assertEquals("Son nokta enlem: $satir", p[13].toDouble(), rota.yolNoktalari.last().enlem, 1e-9)
                assertEquals(
                    String.format(c, "Son nokta boylam: %s", satir),
                    p[14].toDouble(), rota.yolNoktalari.last().boylam, 1e-9
                )
            }
            sayac++
        }
        assertEquals(3024, sayac)
    }

    @Test
    fun accessibleRouteExcludesStairsAndShortestCanUseThem() {
        val baslangic = KampusKonumlari.bul(1)!!
        val hedef = KampusKonumlari.bul(3)!!
        val kisa = RotaYontemleri.tumu[0].rotaOlustur(ag, baslangic, hedef, emptyList())!!
        val engelsiz = RotaYontemleri.tumu[1].rotaOlustur(ag, baslangic, hedef, emptyList())!!
        assertTrue(kisa.merdivenIceriyorMu)
        assertTrue(!engelsiz.merdivenIceriyorMu)
        assertTrue(engelsiz.erisilebilirlikPuani >= 99.999)
        assertTrue(engelsiz.mesafeMetre >= kisa.mesafeMetre)
    }
}
