package com.fatma.accessMap.data

import android.content.Context
import com.fatma.accessMap.core.EngelNoktasi
import com.fatma.accessMap.core.KampusKonumlari
import com.fatma.accessMap.core.Konum
import com.fatma.accessMap.core.Rota
import com.fatma.accessMap.core.RotaYontemi
import java.io.File
import java.text.SimpleDateFormat
import java.util.Date
import java.util.Locale

class AppRepository(context: Context) {
    private val appContext = context.applicationContext
    private val depo = VeriDeposu(context)
    val yolAgi: com.fatma.accessMap.core.YolAgi by lazy {
        appContext.assets.open("kampus_yol_agi.json").bufferedReader().use {
            com.fatma.accessMap.core.YolAgi.jsonDanOlustur(it.readText())
        }
    }
    private var data = AppData()
    var aktifKullaniciId: Int? = null
        private set
    var yuklendi = false
        private set

    val aktifKullanici: Kullanici?
        get() = aktifKullaniciId?.let { id -> data.kullanicilar.firstOrNull { it.id == id } }

    val bozukDosyaYedegi: File? get() = depo.bozukDosyaYedegi

    fun yukle() {
        data = depo.yukle()
        if (data.kullanicilar.none { it.yonetici }) {
            val admin = Kullanici(
                id = yeniKullaniciId(), adSoyad = "Sistem Yöneticisi",
                email = VARSAYILAN_YONETICI_EPOSTA,
                sifreHash = ParolaHasher.hashle(VARSAYILAN_YONETICI_PAROLA),
                gorevAlani = "Engel bildirimlerinin incelenmesi", yonetici = true
            )
            data = data.copy(kullanicilar = data.kullanicilar + admin)
            depo.kaydet(data)
        }
        try { suresiDolanEngelleriKapat() } catch (_: Exception) { }
        yuklendi = true
    }

    private fun commit(yeni: AppData) {
        depo.kaydet(yeni)
        data = yeni
    }

    private fun yeniKullaniciId() = (data.kullanicilar.maxOfOrNull { it.id } ?: 0) + 1
    private fun yeniBildirimId() = (data.engelBildirimleri.maxOfOrNull { it.id } ?: 0) + 1
    private fun yeniEngelId() = (data.engeller.maxOfOrNull { it.id } ?: 0) + 1
    private fun yeniBildirimKaydiId() = (data.bildirimler.maxOfOrNull { it.id } ?: 0) + 1

    // ---------- Kullanıcı işlemleri ----------

    fun kayitOl(adSoyad: String, email: String, parola: String, parolaTekrar: String): Kullanici {
        if (adSoyad.isBlank() || email.isBlank() || parola.isEmpty() || parolaTekrar.isEmpty())
            throw DogrulamaHatasi("Lütfen bütün alanları doldurun.")
        parolaKurallariniKontrolEt(parola)
        if (parola != parolaTekrar) throw DogrulamaHatasi("Girdiğiniz parolalar birbiriyle aynı değil.")
        epostaKullanilabilirMi(email, null)
        val ad = adSoyad.trim()
        if (ad.length < 3) throw DogrulamaHatasi("Ad soyad en az 3 karakter olmalıdır.")
        val mail = epostaDogrula(email)
        val yeni = Kullanici(
            id = yeniKullaniciId(), adSoyad = ad, email = mail,
            sifreHash = ParolaHasher.hashle(parola)
        )
        commit(data.copy(kullanicilar = data.kullanicilar + yeni))
        return yeni
    }

    fun girisYap(email: String, parola: String): Kullanici {
        if (email.isBlank() || parola.isEmpty()) throw DogrulamaHatasi("E-posta ve parola alanlarını doldurun.")
        val kullanici = epostaIleBul(email.trim())
        if (kullanici == null || !ParolaHasher.dogrula(parola, kullanici.sifreHash))
            throw DogrulamaHatasi("E-posta veya parola hatalı.")
        return kullanici
    }

    fun oturumBaslat(kullanici: Kullanici) { aktifKullaniciId = kullanici.id }
    fun oturumKapat() { aktifKullaniciId = null }

    fun kullaniciGetir(): Kullanici = aktifKullanici
        ?: throw IllegalStateException("Bu işlem için giriş yapmanız gerekir.")

    fun profilGuncelle(kullaniciId: Int, adSoyad: String, email: String, telefon: String) {
        val k = data.kullanicilar.firstOrNull { it.id == kullaniciId }
            ?: throw DogrulamaHatasi("Kullanıcı bulunamadı.")
        epostaKullanilabilirMi(email, k.id)
        val ad = adSoyad.trim()
        if (ad.length < 3) throw DogrulamaHatasi("Ad soyad en az 3 karakter olmalıdır.")
        val mail = epostaDogrula(email)
        val tel = telefon.trim()
        if (tel.isNotEmpty() && !TELEFON_DESENI.matches(tel))
            throw DogrulamaHatasi("Telefon numarası 10-16 rakamdan oluşmalıdır (örn. 05xx xxx xx xx).")
        val guncel = k.copy(adSoyad = ad, email = mail, telefon = tel)
        commit(data.copy(kullanicilar = data.kullanicilar.map { if (it.id == k.id) guncel else it }))
    }

    fun tercihleriKaydet(kullaniciId: Int, merdivensizRota: Boolean) {
        commit(data.copy(kullanicilar = data.kullanicilar.map {
            if (it.id == kullaniciId) it.copy(merdivensizRota = merdivensizRota) else it
        }))
    }

    fun parolaDegistir(kullaniciId: Int, mevcutParola: String, yeniParola: String, yeniParolaTekrar: String) {
        val k = data.kullanicilar.firstOrNull { it.id == kullaniciId }
            ?: throw DogrulamaHatasi("Kullanıcı bulunamadı.")
        if (mevcutParola.isEmpty() || yeniParola.isEmpty() || yeniParolaTekrar.isEmpty())
            throw DogrulamaHatasi("Parola değiştirmek için üç alanı da doldurun.")
        if (!ParolaHasher.dogrula(mevcutParola, k.sifreHash))
            throw DogrulamaHatasi("Mevcut parolanız hatalı.")
        parolaKurallariniKontrolEt(yeniParola)
        if (yeniParola != yeniParolaTekrar) throw DogrulamaHatasi("Yeni parolalar birbiriyle aynı değil.")
        if (yeniParola == mevcutParola) throw DogrulamaHatasi("Yeni parola mevcut paroladan farklı olmalıdır.")
        val guncel = k.copy(sifreHash = ParolaHasher.hashle(yeniParola))
        commit(data.copy(kullanicilar = data.kullanicilar.map { if (it.id == k.id) guncel else it }))
    }

    fun tumKullanicilar(isteyen: Kullanici): List<Kullanici> {
        if (!isteyen.bildirimIncelemeYetkisiVarMi)
            throw SecurityException("Kullanıcı listesini görüntüleme yetkiniz yok.")
        return data.kullanicilar.sortedBy { it.kayitTarihi }
    }

    fun kullaniciBul(id: Int): Kullanici? = data.kullanicilar.firstOrNull { it.id == id }

    private fun epostaIleBul(email: String) =
        data.kullanicilar.firstOrNull { it.email.equals(email, ignoreCase = true) }

    private fun epostaKullanilabilirMi(email: String, haricId: Int?) {
        val mevcut = epostaIleBul(email.trim())
        if (mevcut != null && mevcut.id != haricId)
            throw DogrulamaHatasi("Bu e-posta adresiyle kayıtlı bir hesap zaten var.")
    }

    private fun epostaDogrula(email: String): String {
        val temiz = email.trim()
        if (temiz.isEmpty() || !EPOSTA_DESENI.matches(temiz))
            throw DogrulamaHatasi("Geçerli bir e-posta adresi giriniz.")
        return temiz.lowercase(Locale.ROOT)
    }

    private fun parolaKurallariniKontrolEt(parola: String) {
        if (parola.length < 8) throw DogrulamaHatasi("Parola en az 8 karakter olmalıdır.")
        if (parola.none { it.isLetter() } || parola.none { it.isDigit() })
            throw DogrulamaHatasi("Parola en az bir harf ve bir rakam içermelidir.")
    }

    // ---------- Engel bildirimleri ----------

    fun bildirimGonder(
        gonderen: Kullanici, konum: Konum?, nokta: com.fatma.accessMap.core.Koordinat?,
        engelTuru: String?, aciliyet: String?, aciklama: String, fotografDosyasi: String?
    ): EngelBildirimi {
        if (engelTuru.isNullOrBlank()) throw DogrulamaHatasi("Lütfen engel türünü seçin.")
        if (konum == null) throw DogrulamaHatasi("Lütfen engelin yakınındaki kampüs konumunu seçin.")
        if (nokta == null) throw DogrulamaHatasi("Lütfen haritaya tıklayarak engelin yerini işaretleyin.")
        if (aciklama.isBlank() || aciklama.trim().length < 10)
            throw DogrulamaHatasi("Açıklama en az 10 karakter olmalıdır.")
        if (aciklama.trim().length > 300) throw DogrulamaHatasi("Açıklama en fazla 300 karakter olabilir.")
        if (aciliyet.isNullOrBlank() || aciliyet !in ACILIYET_SEVIYELERI)
            throw DogrulamaHatasi("Lütfen aciliyet durumunu seçin.")

        val id = yeniBildirimId()
        var kopyaYol = ""
        if (!fotografDosyasi.isNullOrBlank()) kopyaYol = fotografiKopyala(fotografDosyasi, id)
        val bildirim = EngelBildirimi(
            id = id, kullaniciId = gonderen.id, konumId = konum.id, engelTuru = engelTuru,
            aciklama = aciklama.trim(), aciliyet = aciliyet, fotografYolu = kopyaYol,
            enlem = nokta.enlem, boylam = nokta.boylam
        )
        val yeniKayit = Bildirim(
            id = yeniBildirimKaydiId(), kullaniciId = gonderen.id, baslik = "Engel bildiriminiz alındı",
            mesaj = "${konum.ad} yakınındaki \"$engelTuru\" bildiriminiz yönetici onayı bekliyor.",
            bildirimTuru = Bildirim.TurEngel
        )
        try {
            commit(data.copy(
                engelBildirimleri = data.engelBildirimleri + bildirim,
                bildirimler = data.bildirimler + yeniKayit
            ))
        } catch (e: Exception) {
            if (kopyaYol.isNotEmpty()) File(kopyaYol).delete()
            throw e
        }
        return bildirim
    }

    private fun fotografiKopyala(kaynak: String, bildirimId: Int): String {
        val kaynakDosya = File(kaynak)
        if (!kaynakDosya.exists()) throw DogrulamaHatasi("Seçilen fotoğraf dosyası bulunamadı.")
        if (kaynakDosya.length() > EN_BUYUK_FOTOGRAF) throw DogrulamaHatasi("Fotoğraf en fazla 5 MB olabilir.")
        val klasor = File(depo.klasorYolu, "Fotograflar").apply { mkdirs() }
        val uzanti = kaynakDosya.extension.lowercase(Locale.ROOT).ifEmpty { "jpg" }
        val hedef = File(klasor, "engel_$bildirimId.$uzanti")
        kaynakDosya.copyTo(hedef, overwrite = true)
        return hedef.absolutePath
    }

    fun bildirimleriListele(durum: String?): List<EngelBildirimi> =
        data.engelBildirimleri.filter { durum == null || it.durum == durum }.sortedByDescending { it.bildirimTarihi }

    fun incele(inceleyen: Kullanici, bildirimId: Int, onayla: Boolean, sureMs: Long? = null) {
        if (!inceleyen.bildirimIncelemeYetkisiVarMi)
            throw SecurityException("Engel bildirimlerini inceleme yetkiniz yok.")
        if (sureMs != null && sureMs <= 0) throw DogrulamaHatasi("Engel süresi sıfırdan büyük olmalıdır.")
        val bildirim = data.engelBildirimleri.firstOrNull { it.id == bildirimId }
            ?: throw DogrulamaHatasi("Bildirim bulunamadı.")
        if (!bildirim.bekliyorMu) throw DogrulamaHatasi("Bu bildirim daha önce incelenmiş.")
        val konumAdi = KampusKonumlari.bul(bildirim.konumId)?.ad ?: "Kampüs"
        val simdi = System.currentTimeMillis()
        val bitis = if (onayla) sureMs?.let { simdi + it } else null
        val yeniDurum = if (onayla) EngelBildirimi.DurumOnaylandi else EngelBildirimi.DurumReddedildi
        val guncelBildirim = bildirim.copy(durum = yeniDurum, inceleyenYoneticiId = inceleyen.id)
        var engeller = data.engeller
        if (onayla) {
            val engel = Engel(
                id = yeniEngelId(), konumId = bildirim.konumId, engelTuru = bildirim.engelTuru,
                aciklama = bildirim.aciklama, aciliyet = bildirim.aciliyet, enlem = bildirim.enlem,
                boylam = bildirim.boylam, kaynakBildirimId = bildirim.id, bitisTarihi = bitis
            )
            engeller = engeller + engel
        }
        val sureMetni = if (bitis == null) "" else " Engel ${Tarih.tarihUzun(bitis)} tarihine kadar dikkate alınacak."
        val yeniKayit = Bildirim(
            id = yeniBildirimKaydiId(), kullaniciId = bildirim.kullaniciId,
            baslik = if (onayla) "Engel bildiriminiz onaylandı" else "Engel bildiriminiz reddedildi",
            mesaj = if (onayla) "$konumAdi yakınındaki bildiriminiz onaylandı. Rotalar artık bu noktadan kaçınacak.$sureMetni"
            else "$konumAdi yakınındaki bildiriminiz incelendi ve onaylanmadı.",
            bildirimTuru = Bildirim.TurEngel
        )
        commit(data.copy(
            engelBildirimleri = data.engelBildirimleri.map { if (it.id == bildirim.id) guncelBildirim else it },
            engeller = engeller,
            bildirimler = data.bildirimler + yeniKayit
        ))
    }

    fun suresiDolanEngelleriKapat(): Int {
        val simdi = System.currentTimeMillis()
        val dolanlar = data.engeller.filter { it.aktifMi && it.suresiDolduMu(simdi) }
        if (dolanlar.isEmpty()) return 0
        val engeller = data.engeller.map { e -> if (e in dolanlar) e.copy(aktifMi = false) else e }
        val yeniKayitlar = ArrayList<Bildirim>()
        var sonId = yeniBildirimKaydiId()
        for (engel in dolanlar) {
            val bildirim = data.engelBildirimleri.firstOrNull { it.id == engel.kaynakBildirimId } ?: continue
            val konumAdi = KampusKonumlari.bul(engel.konumId)?.ad ?: "Kampüs"
            yeniKayitlar.add(Bildirim(
                id = sonId++, kullaniciId = bildirim.kullaniciId, baslik = "Engelin süresi doldu",
                mesaj = "$konumAdi yakınındaki \"${engel.engelTuru}\" engelinin süresi doldu; rotalar artık bu noktayı yeniden kullanabilir.",
                bildirimTuru = Bildirim.TurEngel
            ))
        }
        commit(data.copy(engeller = engeller, bildirimler = data.bildirimler + yeniKayitlar))
        return dolanlar.size
    }

    fun engelGiderildi(inceleyen: Kullanici, bildirimId: Int) {
        if (!inceleyen.bildirimIncelemeYetkisiVarMi)
            throw SecurityException("Engel bildirimlerini inceleme yetkiniz yok.")
        val engel = bildirimeAitEngel(bildirimId)
        if (engel == null || !engel.gecerliMi()) throw DogrulamaHatasi("Bu bildirime ait aktif bir engel yok.")
        val bildirim = data.engelBildirimleri.firstOrNull { it.id == bildirimId }
            ?: throw DogrulamaHatasi("Bildirim bulunamadı.")
        val konumAdi = KampusKonumlari.bul(bildirim.konumId)?.ad ?: "Kampüs"
        val yeniKayit = Bildirim(
            id = yeniBildirimKaydiId(), kullaniciId = bildirim.kullaniciId, baslik = "Bildirdiğiniz engel giderildi",
            mesaj = "$konumAdi yakınındaki \"${bildirim.engelTuru}\" engeli giderildi olarak işaretlendi.",
            bildirimTuru = Bildirim.TurEngel
        )
        commit(data.copy(
            engeller = data.engeller.map { if (it.id == engel.id) it.copy(aktifMi = false) else it },
            bildirimler = data.bildirimler + yeniKayit
        ))
    }

    fun aktifEngeller(): List<Engel> {
        val simdi = System.currentTimeMillis()
        return data.engeller.filter { it.gecerliMi(simdi) }
    }

    fun aktifEngelNoktalari(): List<EngelNoktasi> =
        aktifEngeller().map { EngelNoktasi(it.enlem, it.boylam) }

    fun bildirimeAitEngel(bildirimId: Int): Engel? =
        data.engeller.firstOrNull { it.kaynakBildirimId == bildirimId }

    fun durumMetni(bildirim: EngelBildirimi): String {
        if (bildirim.durum == EngelBildirimi.DurumBekliyor) return "⏳ Bekliyor"
        if (bildirim.durum == EngelBildirimi.DurumReddedildi) return "✕ Reddedildi"
        val engel = bildirimeAitEngel(bildirim.id) ?: return "✓ Onaylandı"
        if (engel.suresiDolduMu()) return "✓ Süresi doldu"
        if (!engel.aktifMi) return "✓ Giderildi"
        return if (engel.bitisTarihi == null) "✓ Onaylandı (aktif engel)"
        else "✓ Aktif · bitiş ${SimpleDateFormat("dd.MM HH:mm", Locale("tr", "TR")).format(Date(engel.bitisTarihi))}"
    }

    // ---------- Kullanıcı bildirimleri ----------

    fun bildirimOlustur(
        kullaniciId: Int, baslik: String, mesaj: String, tur: String, okunmusOlarak: Boolean = false
    ) {
        val yeni = Bildirim(
            id = yeniBildirimKaydiId(), kullaniciId = kullaniciId,
            baslik = baslik.trim(), mesaj = mesaj.trim(), bildirimTuru = tur, okunduMu = okunmusOlarak
        )
        commit(data.copy(bildirimler = data.bildirimler + yeni))
    }

    fun rotaGecmisineEkle(rota: Rota, yontem: RotaYontemi, baslangic: Konum, hedef: Konum) {
        val k = aktifKullanici ?: return
        try {
            bildirimOlustur(
                k.id, "Rota oluşturuldu",
                "${baslangic.ad} → ${hedef.ad} · ${yontem.ad} · ${com.fatma.accessMap.core.mesafeMetni(rota.mesafeMetre)}",
                Bildirim.TurRota, okunmusOlarak = true
            )
        } catch (_: Exception) { }
    }

    fun kullaniciBildirimleri(kullaniciId: Int, sadeceOkunmamis: Boolean, tur: String?): List<Bildirim> =
        data.bildirimler
            .filter { it.kullaniciId == kullaniciId }
            .filter { !sadeceOkunmamis || !it.okunduMu }
            .filter { tur == null || it.bildirimTuru == tur }
            .sortedByDescending { it.tarih }

    fun okunmamisSayisi(kullaniciId: Int): Int =
        data.bildirimler.count { it.kullaniciId == kullaniciId && !it.okunduMu }

    fun okunduIsaretle(bildirimId: Int) {
        val b = data.bildirimler.firstOrNull { it.id == bildirimId } ?: return
        if (b.okunduMu) return
        commit(data.copy(bildirimler = data.bildirimler.map { if (it.id == bildirimId) it.copy(okunduMu = true) else it }))
    }

    fun tumunuOkunduIsaretle(kullaniciId: Int) {
        if (data.bildirimler.none { it.kullaniciId == kullaniciId && !it.okunduMu }) return
        commit(data.copy(bildirimler = data.bildirimler.map {
            if (it.kullaniciId == kullaniciId) it.copy(okunduMu = true) else it
        }))
    }

    companion object {
        const val VARSAYILAN_YONETICI_EPOSTA = "yonetici@accessmap.local"
        const val VARSAYILAN_YONETICI_PAROLA = "Yonetici2026"
        const val EN_BUYUK_FOTOGRAF = 5L * 1024 * 1024
        private val EPOSTA_DESENI = Regex("^[^@\\s]+@[^@\\s]+\\.[^@\\s]+$")
        private val TELEFON_DESENI = Regex("^\\+?[0-9 ]{10,16}$")

        val ENGEL_TURLERI = listOf(
            "Merdiven / basamak", "Rampa sorunu", "Kaldırım veya yol hasarı", "İnşaat / kazı çalışması",
            "Yola park etmiş araç", "Kapalı veya dar giriş", "Asansör arızası", "Diğer"
        )
        val ACILIYET_SEVIYELERI = listOf("Düşük", "Normal", "Yüksek")
        data class SureSecenegi(val ad: String, val sureMs: Long?)
        val ENGEL_SURELERI = listOf(
            SureSecenegi("Süresiz (giderildi denene kadar)", null),
            SureSecenegi("1 gün", 86_400_000L),
            SureSecenegi("3 gün", 3 * 86_400_000L),
            SureSecenegi("1 hafta", 7 * 86_400_000L),
            SureSecenegi("2 hafta", 14 * 86_400_000L),
            SureSecenegi("1 ay", 30 * 86_400_000L)
        )
    }
}
