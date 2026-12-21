package com.fatma.accessMap

import com.fatma.accessMap.core.KampusKonumlari
import com.fatma.accessMap.data.ParolaHasher
import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class PasswordHashTest {
    @Test
    fun verifiesKnownPbkdf2HmacSha256Vector() {
        // RFC 7914 uyumlu PBKDF2-HMAC-SHA256("password", "salt", 2, 32) vektörü.
        val hash = "PBKDF2\$2\$c2FsdA==\$rk0Mla9rRtMtCt/5KPBt0CowP47zwlHf1uLYWpVHTEM="
        assertTrue(ParolaHasher.dogrula("password", hash))
        assertFalse(ParolaHasher.dogrula("yanlis", hash))
        assertFalse(ParolaHasher.dogrula("password", "bozuk-hash"))
    }

    @Test
    fun generatesDifferentSaltedHashesThatVerify() {
        val a = ParolaHasher.hashle("GizliParola1")
        val b = ParolaHasher.hashle("GizliParola1")
        assertTrue(a.startsWith("PBKDF2\$100000\$"))
        assertTrue(a != b)
        assertTrue(ParolaHasher.dogrula("GizliParola1", a))
        assertTrue(ParolaHasher.dogrula("GizliParola1", b))
        assertFalse(ParolaHasher.dogrula("GizliParola2", a))
    }

    @Test
    fun searchIgnoresTurkishCaseAndDiacritics() {
        assertEquals(2, KampusKonumlari.ara("muhendislik").first().id)
        assertEquals(2, KampusKonumlari.ara("MÜHENDİSLİK").first().id)
        assertTrue(KampusKonumlari.ara("fakülte").isNotEmpty())
        assertTrue(KampusKonumlari.ara("").isEmpty())
    }
}
