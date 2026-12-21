package com.fatma.accessMap.ui

import androidx.compose.foundation.background
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.BoxWithConstraints
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.fillMaxHeight
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.width
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.verticalScroll
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableIntStateOf
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.remember
import androidx.compose.runtime.rememberCoroutineScope
import androidx.compose.runtime.setValue
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.fatma.accessMap.core.KampusKonumlari
import com.fatma.accessMap.core.Konum
import com.fatma.accessMap.core.Rota
import com.fatma.accessMap.core.RotaYontemi
import com.fatma.accessMap.core.RotaYontemleri
import com.fatma.accessMap.core.mesafeMetni
import com.fatma.accessMap.core.rotaAdimSayisi
import com.fatma.accessMap.data.AppRepository
import com.fatma.accessMap.ui.theme.Tema
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.launch
import kotlinx.coroutines.withContext
import kotlin.math.max

@Composable
fun HomeScreen(repo: AppRepository, version: Int, bump: () -> Unit) {
    val scope = rememberCoroutineScope()
    val kullanici = repo.aktifKullanici
    val konumlar = remember { KampusKonumlari.tumu }
    var baslangic by remember { mutableStateOf(KampusKonumlari.bul(1)) }
    var hedef by remember { mutableStateOf(KampusKonumlari.bul(22)) }
    var yontem by remember { mutableStateOf(RotaYontemleri.tumu[if (kullanici?.merdivensizRota == true) 1 else 0]) }
    var arama by remember { mutableStateOf("") }
    var durum by remember { mutableStateOf("Henüz rota oluşturulmadı.") }
    var durumTuru by remember { mutableStateOf(MesajTuru.Bilgi) }
    var rota by remember { mutableStateOf<Rota?>(null) }
    var rotaBaslangic by remember { mutableStateOf<Konum?>(null) }
    var rotaHedef by remember { mutableStateOf<Konum?>(null) }
    var odakId by remember { mutableStateOf<Int?>(null) }
    var odakSayaci by remember { mutableIntStateOf(0) }
    var hesaplaniyor by remember { mutableStateOf(false) }
    val engeller = remember(version) { repo.aktifEngeller() }

    fun konumAra() {
        val aranan = arama.trim()
        if (aranan.isEmpty()) {
            durum = "Aramak için bir konum adı yazın."; durumTuru = MesajTuru.Uyari; return
        }
        val sonuclar = KampusKonumlari.ara(aranan)
        if (sonuclar.isEmpty()) {
            durum = "\"$aranan\" ile eşleşen bir kampüs konumu bulunamadı."; durumTuru = MesajTuru.Uyari; return
        }
        val bulunan = sonuclar.first()
        hedef = bulunan
        val ek = if (sonuclar.size > 1) " (${sonuclar.size} sonuçtan ilki)" else ""
        durum = "\"${bulunan.ad}\" hedef olarak seçildi$ek."; durumTuru = MesajTuru.Bilgi
        odakId = bulunan.id; odakSayaci++
    }

    fun rotaOlustur() {
        if (hesaplaniyor) return
        val b = baslangic; val h = hedef
        if (b == null) { durum = "Lütfen bir başlangıç noktası seçin."; durumTuru = MesajTuru.Uyari; return }
        if (h == null) { durum = "Lütfen bir hedef noktası seçin."; durumTuru = MesajTuru.Uyari; return }
        if (b.id == h.id) { durum = "Başlangıç ve hedef aynı olamaz. Lütfen farklı bir hedef seçin."; durumTuru = MesajTuru.Uyari; return }
        hesaplaniyor = true
        scope.launch {
            try {
                val sonuc = withContext(Dispatchers.IO) {
                    val r = yontem.rotaOlustur(repo.yolAgi, b, h, repo.aktifEngelNoktalari())
                    if (r != null) repo.rotaGecmisineEkle(r, yontem, b, h)
                    r
                }
                if (sonuc == null) {
                    rota = null; rotaBaslangic = null; rotaHedef = null
                    durum = yontem.bulunamadiMesajiGetir(); durumTuru = MesajTuru.Uyari
                } else {
                    rota = sonuc; rotaBaslangic = b; rotaHedef = h
                    durum = "${b.ad} → ${h.ad} (${yontem.ad})"; durumTuru = MesajTuru.Basari
                }
                bump()
            } catch (e: Exception) {
                durum = "Rota hesaplanırken bir hata oluştu: ${e.message}"; durumTuru = MesajTuru.Hata
            } finally { hesaplaniyor = false }
        }
    }

    fun rotayiTemizle() {
        rota = null; rotaBaslangic = null; rotaHedef = null
        durum = "Rota temizlendi."; durumTuru = MesajTuru.Bilgi
    }

    val harita: @Composable (Modifier) -> Unit = { mod ->
        CampusMap(
            modifier = mod.fillMaxWidth(),
            locations = konumlar,
            obstacles = engeller,
            route = rota, routeStart = rotaBaslangic, routeEnd = rotaHedef,
            focusedLocationId = odakId, focusNonce = odakSayaci,
            onLocationClick = { k ->
                hedef = k
                durum = "Hedef olarak \"${k.ad}\" seçildi."; durumTuru = MesajTuru.Bilgi
            }
        )
    }

    val aramaCubugu: @Composable () -> Unit = {
        AppCard(Modifier.fillMaxWidth().padding(10.dp), padding = 8.dp) {
            Row(verticalAlignment = Alignment.CenterVertically, horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                AppTextField(arama, { arama = it }, Modifier.weight(1f), placeholder = "Bina, fakülte veya konum ara...", maxLength = 60)
                PrimaryButton("Ara", { konumAra() }, Modifier.width(76.dp))
            }
        }
    }

    val panel: @Composable () -> Unit = {
        Column(Modifier.fillMaxWidth().padding(12.dp), verticalArrangement = Arrangement.spacedBy(12.dp)) {
            AppCard(Modifier.fillMaxWidth()) {
                Column {
                    Text("Rota Planla", style = androidx.compose.material3.MaterialTheme.typography.titleMedium, color = Tema.Metin, modifier = Modifier.padding(bottom = 10.dp))
                    DropdownField("Başlangıç noktası", baslangic, konumlar, { it.ad }, { baslangic = it })
                    Spacer(Modifier.height(10.dp))
                    DropdownField("Hedef noktası", hedef, konumlar, { it.ad }, { hedef = it })
                    Spacer(Modifier.height(10.dp))
                    DropdownField("Rota tercihi", yontem, RotaYontemleri.tumu, { it.ad }, { yontem = it })
                    Text(yontem.aciklamaGetir(), color = Tema.IkincilMetin, fontSize = 12.sp, lineHeight = 17.sp, modifier = Modifier.padding(top = 6.dp))
                    Spacer(Modifier.height(12.dp))
                    Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                        PrimaryButton(if (hesaplaniyor) "Hesaplanıyor..." else "Rota Oluştur", { rotaOlustur() }, Modifier.weight(1f), enabled = !hesaplaniyor)
                        SecondaryButton("Rotayı temizle", { rotayiTemizle() }, Modifier.weight(1f), enabled = rota != null)
                    }
                    Spacer(Modifier.height(10.dp))
                    StatusLine(durum, durumTuru)
                }
            }

            AppCard(Modifier.fillMaxWidth()) {
                Column {
                    Text("Rota Özeti", style = androidx.compose.material3.MaterialTheme.typography.titleMedium, color = Tema.Metin)
                    Spacer(Modifier.height(8.dp))
                    val r = rota
                    if (r == null) {
                        Text("Mesafe: —", color = Tema.Metin, modifier = Modifier.padding(vertical = 2.dp))
                        Text("Tahmini süre: —", color = Tema.Metin, modifier = Modifier.padding(vertical = 2.dp))
                        Text("Merdiven: —", color = Tema.Metin, modifier = Modifier.padding(vertical = 2.dp))
                    } else {
                        Text("Mesafe: ${mesafeMetni(r.mesafeMetre)}", color = Tema.Metin, fontWeight = FontWeight.Medium, modifier = Modifier.padding(vertical = 2.dp))
                        Text(
                            "Tahmini süre: ${max(1, rotaAdimSayisi(r))} dk",
                            color = Tema.Metin, modifier = Modifier.padding(vertical = 2.dp)
                        )
                        Text("Ortalama ${String.format("%.0f", yontem.yurumeHiziMetreDakika)} m/dk hız varsayımıyla hesaplanmıştır.", color = Tema.IkincilMetin, fontSize = 11.sp)
                        Text(
                            (if (r.merdivenIceriyorMu) "⚠ Merdiven: Var" else "✓ Merdiven: Yok") +
                                "\nMerdivensiz ve kaplamalı yol oranı: %${String.format("%.0f", r.erisilebilirlikPuani)}",
                            color = Tema.Metin, modifier = Modifier.padding(top = 6.dp, bottom = 6.dp)
                        )
                        val uyarilar = r.uyarilar + yontem.uyariGetir() +
                            "Kesikli çizgiler bina merkezi ile en yakın yol arasındaki yaklaşık bağlantıdır."
                        uyarilar.distinct().forEach { u ->
                            Text("• $u", color = Tema.Metin, fontSize = 12.sp, lineHeight = 18.sp, modifier = Modifier.padding(vertical = 2.dp))
                        }
                    }
                    Spacer(Modifier.height(10.dp))
                    Text(
                        "İpucu: Haritadaki mor noktalara tıklayarak hedefi doğrudan seçebilirsiniz.",
                        color = Tema.IkincilMetin, fontSize = 12.sp
                    )
                }
            }
        }
    }

    BoxWithConstraints(Modifier.fillMaxSize().background(Tema.ArkaPlan)) {
        val genis = maxWidth >= 900.dp
        if (genis) {
            Row(Modifier.fillMaxSize()) {
                Column(Modifier.weight(1f).fillMaxHeight()) {
                    aramaCubugu()
                    harita(Modifier.weight(1f).padding(horizontal = 10.dp).padding(bottom = 10.dp))
                }
                Column(Modifier.width(380.dp).fillMaxHeight().verticalScroll(rememberScrollState())) { panel() }
            }
        } else {
            Column(Modifier.fillMaxSize().verticalScroll(rememberScrollState())) {
                aramaCubugu()
                harita(Modifier.height(390.dp).padding(horizontal = 10.dp))
                panel()
            }
        }
    }
}
