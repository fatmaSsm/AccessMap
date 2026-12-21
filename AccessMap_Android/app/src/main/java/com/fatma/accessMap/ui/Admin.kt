package com.fatma.accessMap.ui

import android.graphics.BitmapFactory
import androidx.compose.foundation.Image
import androidx.compose.foundation.background
import androidx.compose.foundation.border
import androidx.compose.foundation.clickable
import androidx.compose.foundation.horizontalScroll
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
import androidx.compose.foundation.layout.heightIn
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.width
import androidx.compose.foundation.lazy.LazyColumn
import androidx.compose.foundation.lazy.items
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.verticalScroll
import androidx.compose.material3.AlertDialog
import androidx.compose.material3.Text
import androidx.compose.material3.TextButton
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableIntStateOf
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.produceState
import androidx.compose.runtime.remember
import androidx.compose.runtime.rememberCoroutineScope
import androidx.compose.runtime.setValue
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.graphics.asImageBitmap
import androidx.compose.ui.layout.ContentScale
import androidx.compose.ui.platform.LocalContext
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.style.TextOverflow
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import androidx.compose.ui.window.Dialog
import androidx.compose.ui.window.DialogProperties
import com.fatma.accessMap.core.KampusKonumlari
import com.fatma.accessMap.data.AppRepository
import com.fatma.accessMap.data.EngelBildirimi
import com.fatma.accessMap.data.Tarih
import com.fatma.accessMap.ui.theme.Tema
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.launch
import kotlinx.coroutines.withContext
import java.io.File
import java.util.Locale

private const val FILTRE_TUMU = "Tümü"
private const val FILTRE_AKTIF = "Aktif engeller"

@Composable
fun AdminScreen(repo: AppRepository, version: Int, bump: () -> Unit, onMaps: () -> Unit) {
    val scope = rememberCoroutineScope()
    val kullanici = repo.aktifKullanici
    if (kullanici == null || !kullanici.bildirimIncelemeYetkisiVarMi) {
        Box(Modifier.fillMaxSize().background(Tema.ArkaPlan), contentAlignment = Alignment.Center) {
            AppCard(Modifier.padding(20.dp)) {
                Column(horizontalAlignment = Alignment.CenterHorizontally) {
                    Text("Bu sayfayı yalnızca yetkili yöneticiler görüntüleyebilir.", color = Tema.Metin)
                    PrimaryButton("Haritaya Dön", onMaps, Modifier.padding(top = 12.dp))
                }
            }
        }
        return
    }

    var menu by remember { mutableIntStateOf(0) }
    var filtre by remember { mutableStateOf(FILTRE_TUMU) }
    var seciliId by remember { mutableStateOf<Int?>(null) }
    var mesajBaslik by remember { mutableStateOf("") }
    var mesajMetin by remember { mutableStateOf<String?>(null) }
    var onaySuresiBildirim by remember { mutableStateOf<EngelBildirimi?>(null) }
    var reddetBildirim by remember { mutableStateOf<EngelBildirimi?>(null) }
    var giderildiBildirim by remember { mutableStateOf<EngelBildirimi?>(null) }
    var fotoYolu by remember { mutableStateOf<String?>(null) }

    val tumBildirimler = remember(version) { repo.bildirimleriListele(null) }
    val liste = remember(version, filtre) {
        if (filtre == FILTRE_AKTIF) {
            val simdi = System.currentTimeMillis()
            repo.bildirimleriListele(EngelBildirimi.DurumOnaylandi)
                .filter { b -> repo.bildirimeAitEngel(b.id)?.gecerliMi(simdi) == true }
        } else repo.bildirimleriListele(if (filtre == FILTRE_TUMU) null else filtre)
    }
    val secili = liste.firstOrNull { it.id == seciliId }

    fun menuSec(index: Int) {
        menu = index
        seciliId = null
        if (index == 0) filtre = FILTRE_TUMU
        if (index == 1) filtre = EngelBildirimi.DurumBekliyor
    }

    fun islem(yap: () -> Unit, basari: String) {
        scope.launch {
            try {
                withContext(Dispatchers.IO) { yap() }
                bump()
                mesajBaslik = "İşlem başarılı"; mesajMetin = basari
            } catch (e: Exception) {
                mesajBaslik = "Bir sorun oluştu"; mesajMetin = e.message ?: "İşlem yapılamadı."
            }
        }
    }

    val basliklar = listOf("Genel Bakış", "Bekleyenler", "Kullanıcılar", "Haritaya Dön")
    val altBasliklar = listOf(
        "Kullanıcıların gönderdiği engel bildirimlerini inceleyin ve yönetin.",
        "Onay veya ret bekleyen engel bildirimleri.",
        "Sistemde kayıtlı kullanıcılar (salt okunur).",
        ""
    )
    val aktifBaslik = when (menu) { 0 -> "Genel Bakış"; 1 -> "Bekleyen Bildirimler"; else -> "Kullanıcılar" }

    Column(Modifier.fillMaxSize().background(Tema.ArkaPlan)) {
        Column(Modifier.fillMaxWidth().padding(horizontal = 14.dp, vertical = 12.dp)) {
            Text(aktifBaslik, style = androidx.compose.material3.MaterialTheme.typography.titleLarge, color = Tema.Metin)
            if (altBasliklar[menu].isNotEmpty()) Text(altBasliklar[menu], color = Tema.IkincilMetin, fontSize = 13.sp, modifier = Modifier.padding(top = 2.dp))
            Spacer(Modifier.height(10.dp))
            Row(Modifier.fillMaxWidth().horizontalScroll(rememberScrollState()), horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                basliklar.forEachIndexed { i, b ->
                    val sec = menu == i
                    Box(
                        Modifier.background(if (sec) Tema.BirincilAcik else Tema.Kart, RoundedCornerShape(8.dp))
                            .border(1.dp, if (sec) Tema.Birincil else Tema.KenarlikKoyu, RoundedCornerShape(8.dp))
                            .clickable { if (i == 3) onMaps() else menuSec(i) }
                            .padding(horizontal = 14.dp, vertical = 9.dp)
                    ) { Text(b, color = if (sec) Tema.Birincil else Tema.Metin, fontWeight = if (sec) FontWeight.SemiBold else FontWeight.Normal, fontSize = 13.sp) }
                }
            }
            StatsRow(total = tumBildirimler.size, bekleyen = tumBildirimler.count { it.bekliyorMu }, onaylanan = tumBildirimler.count { it.durum == EngelBildirimi.DurumOnaylandi })
        }

        if (menu == 2) {
            val kullanicilar = remember(version) { repo.tumKullanicilar(kullanici) }
            LazyColumn(
                Modifier.fillMaxSize().padding(horizontal = 14.dp),
                verticalArrangement = Arrangement.spacedBy(8.dp),
                contentPadding = androidx.compose.foundation.layout.PaddingValues(bottom = 16.dp)
            ) {
                items(kullanicilar, key = { it.id }) { k ->
                    AppCard(Modifier.fillMaxWidth(), padding = 12.dp) {
                        Column {
                            Row(verticalAlignment = Alignment.CenterVertically) {
                                Text("#${k.id}", color = Tema.IkincilMetin, fontSize = 12.sp, modifier = Modifier.width(42.dp))
                                Text(k.adSoyad, color = Tema.Metin, fontWeight = FontWeight.SemiBold, fontSize = 14.sp, modifier = Modifier.weight(1f))
                                Text(k.rolAdi, color = Tema.Birincil, fontSize = 12.sp, fontWeight = FontWeight.Medium)
                            }
                            Text(k.email, color = Tema.Metin, fontSize = 13.sp, modifier = Modifier.padding(start = 42.dp, top = 3.dp))
                            Text("Kayıt Tarihi: ${Tarih.gun(k.kayitTarihi)}", color = Tema.IkincilMetin, fontSize = 12.sp, modifier = Modifier.padding(start = 42.dp, top = 2.dp))
                        }
                    }
                }
            }
        } else {
            BoxWithConstraints(Modifier.fillMaxSize()) {
                val genis = maxWidth >= 920.dp
                val icerik: @Composable () -> Unit = {
                    Column(Modifier.fillMaxWidth()) {
                        DropdownField(
                            "Durum", filtre,
                            listOf(FILTRE_TUMU, EngelBildirimi.DurumBekliyor, EngelBildirimi.DurumOnaylandi, FILTRE_AKTIF, EngelBildirimi.DurumReddedildi),
                            { it }, { filtre = it }, Modifier.fillMaxWidth().padding(horizontal = 14.dp)
                        )
                        Spacer(Modifier.height(8.dp))
                        if (liste.isEmpty()) {
                            Text("Bu filtrede gösterilecek bildirim yok.", color = Tema.IkincilMetin, modifier = Modifier.padding(14.dp))
                        } else {
                            LazyColumn(
                                Modifier.fillMaxSize(), verticalArrangement = Arrangement.spacedBy(8.dp),
                                contentPadding = androidx.compose.foundation.layout.PaddingValues(horizontal = 14.dp, vertical = 4.dp)
                            ) {
                                items(liste, key = { it.id }) { b ->
                                    BildirimSatiri(
                                        b, repo, secili = b.id == seciliId,
                                        onClick = { seciliId = b.id }
                                    )
                                }
                            }
                        }
                    }
                }
                if (genis) {
                    Row(Modifier.fillMaxSize()) {
                        Box(Modifier.weight(1f).fillMaxHeight()) { icerik() }
                        Column(Modifier.width(390.dp).fillMaxHeight().verticalScroll(rememberScrollState()).padding(top = 62.dp, end = 14.dp, bottom = 14.dp)) {
                            DetayKarti(
                                repo = repo, bildirim = secili,
                                onOnayla = { onaySuresiBildirim = it },
                                onReddet = { reddetBildirim = it },
                                onGiderildi = { giderildiBildirim = it },
                                onFotograf = { fotoYolu = it.fotografYolu }
                            )
                        }
                    }
                } else {
                    Column(Modifier.fillMaxSize()) {
                        Box(Modifier.weight(1f).fillMaxWidth()) { icerik() }
                        if (secili != null) {
                            Column(Modifier.fillMaxWidth().heightIn(max = 350.dp).verticalScroll(rememberScrollState()).padding(horizontal = 14.dp, vertical = 8.dp)) {
                                DetayKarti(
                                    repo = repo, bildirim = secili,
                                    onOnayla = { onaySuresiBildirim = it },
                                    onReddet = { reddetBildirim = it },
                                    onGiderildi = { giderildiBildirim = it },
                                    onFotograf = { fotoYolu = it.fotografYolu }
                                )
                            }
                        }
                    }
                }
            }
        }
    }

    mesajMetin?.let { metin ->
        InfoDialog(mesajBaslik.ifEmpty { "Bilgi" }, metin) { mesajMetin = null }
    }

    onaySuresiBildirim?.let { b ->
        var sureIndex by remember(b.id) { mutableIntStateOf(0) }
        val konumAdi = KampusKonumlari.bul(b.konumId)?.ad ?: "Kampüs"
        AlertDialog(
            onDismissRequest = { onaySuresiBildirim = null }, containerColor = Tema.Kart,
            title = { Text("AccessMap – Bildirimi Onayla", color = Tema.Metin, fontWeight = FontWeight.SemiBold) },
            text = {
                Column {
                    Text("#${b.id} · ${b.engelTuru} · $konumAdi\n\nOnaylanan engel haritaya eklenir ve rotalar bu noktadan kaçınır.", color = Tema.Metin, fontSize = 13.sp)
                    Spacer(Modifier.height(12.dp))
                    DropdownField(
                        "Engel ne kadar süre geçerli olsun?", sureIndex,
                        AppRepository.ENGEL_SURELERI.indices.toList(), { AppRepository.ENGEL_SURELERI[it].ad },
                        { sureIndex = it }
                    )
                    Text(
                        "Süre dolunca engel kendiliğinden kalkar. Sorun daha önce çözülürse \"Engel Giderildi\" ile hemen kaldırabilirsiniz.",
                        color = Tema.IkincilMetin, fontSize = 12.sp, modifier = Modifier.padding(top = 8.dp)
                    )
                }
            },
            confirmButton = {
                TextButton(onClick = {
                    val sure = AppRepository.ENGEL_SURELERI[sureIndex]
                    val hedef = b
                    onaySuresiBildirim = null
                    val basari = if (sure.sureMs == null) "Bildirim onaylandı. Engel haritaya ve rota hesabına eklendi (süresiz)."
                    else "Bildirim onaylandı. Engel ${Tarih.tarihUzun(System.currentTimeMillis() + sure.sureMs)} tarihine kadar rotalarda dikkate alınacak."
                    islem({ repo.incele(repo.kullaniciGetir(), hedef.id, true, sure.sureMs) }, basari)
                }) { Text("Onayla", color = Tema.Birincil, fontWeight = FontWeight.SemiBold) }
            },
            dismissButton = { TextButton(onClick = { onaySuresiBildirim = null }) { Text("Vazgeç", color = Tema.IkincilMetin) } }
        )
    }

    reddetBildirim?.let { b ->
        ConfirmDialog("Onay", "Seçili bildirimi reddetmek istediğinize emin misiniz?", {
            islem({ repo.incele(repo.kullaniciGetir(), b.id, false) }, "Bildirim reddedildi.")
        }, { reddetBildirim = null })
    }
    giderildiBildirim?.let { b ->
        ConfirmDialog("Onay", "Bu engelin giderildiğini onaylıyor musunuz? Engel rotalardan kaldırılacak.", {
            islem({ repo.engelGiderildi(repo.kullaniciGetir(), b.id) }, "Engel giderildi olarak işaretlendi.")
        }, { giderildiBildirim = null })
    }
    fotoYolu?.let { yol -> PhotoDialog(yol) { fotoYolu = null } }
}

@Composable
private fun StatsRow(total: Int, bekleyen: Int, onaylanan: Int) {
    Row(Modifier.fillMaxWidth().padding(top = 10.dp), horizontalArrangement = Arrangement.spacedBy(8.dp)) {
        StatCard("Toplam bildirim", total.toString(), Modifier.weight(1f))
        StatCard("⏳ İnceleme bekliyor", bekleyen.toString(), Modifier.weight(1f))
        StatCard("✓ Onaylanan bildirim", onaylanan.toString(), Modifier.weight(1f))
    }
}

@Composable
private fun StatCard(etiket: String, sayi: String, modifier: Modifier = Modifier) {
    AppCard(modifier, padding = 10.dp) {
        Column {
            Text(sayi, color = Tema.Birincil, fontWeight = FontWeight.Bold, fontSize = 22.sp)
            Text(etiket, color = Tema.IkincilMetin, fontSize = 11.sp, maxLines = 2)
        }
    }
}

@Composable
private fun BildirimSatiri(b: EngelBildirimi, repo: AppRepository, secili: Boolean, onClick: () -> Unit) {
    val konum = KampusKonumlari.bul(b.konumId)?.ad ?: "—"
    val bildiren = repo.kullaniciBul(b.kullaniciId)?.adSoyad ?: "Silinmiş kullanıcı"
    AppCard(
        Modifier.fillMaxWidth().clickable(onClick = onClick),
        padding = 12.dp,
        borderColor = if (secili) Tema.Birincil else Tema.Kenarlik,
        background = if (secili) Tema.BirincilAcik else Tema.Kart
    ) {
        Column {
            Row(verticalAlignment = Alignment.CenterVertically) {
                Text("#${b.id}", color = Tema.IkincilMetin, fontSize = 12.sp, modifier = Modifier.width(36.dp))
                Text(b.engelTuru, color = Tema.Metin, fontWeight = FontWeight.SemiBold, fontSize = 14.sp, modifier = Modifier.weight(1f))
                Text(repo.durumMetni(b), color = if (b.bekliyorMu) Tema.Uyari else if (b.durum == EngelBildirimi.DurumReddedildi) Tema.Hata else Tema.Basari, fontSize = 11.sp, fontWeight = FontWeight.Medium)
            }
            Text("Konum: $konum · Aciliyet: ${b.aciliyet}", color = Tema.Metin, fontSize = 12.sp, modifier = Modifier.padding(start = 36.dp, top = 3.dp))
            Text("Bildiren: $bildiren · ${Tarih.kisaca(b.bildirimTarihi)}", color = Tema.IkincilMetin, fontSize = 11.sp, modifier = Modifier.padding(start = 36.dp, top = 2.dp))
        }
    }
}

@Composable
private fun DetayKarti(
    repo: AppRepository, bildirim: EngelBildirimi?,
    onOnayla: (EngelBildirimi) -> Unit, onReddet: (EngelBildirimi) -> Unit,
    onGiderildi: (EngelBildirimi) -> Unit, onFotograf: (EngelBildirimi) -> Unit
) {
    val engel = bildirim?.let { repo.bildirimeAitEngel(it.id) }
    val gecerli = engel?.gecerliMi() == true
    val fotoVar = bildirim != null && bildirim.fotografYolu.isNotEmpty() && File(bildirim.fotografYolu).exists()
    AppCard(Modifier.fillMaxWidth()) {
        Column {
            Text("Bildirim Ayrıntısı", style = androidx.compose.material3.MaterialTheme.typography.titleMedium, color = Tema.Metin)
            Spacer(Modifier.height(8.dp))
            if (bildirim == null) {
                Text("Ayrıntıları görmek için tablodan bir bildirim seçin.", color = Tema.IkincilMetin, fontSize = 13.sp)
            } else {
                val foto = if (bildirim.fotografYolu.isEmpty()) "Fotoğraf yok" else "Fotoğraf var"
                val sure = if (engel == null) "" else if (engel.bitisTarihi == null) " · Süresiz engel"
                else " · Bitiş: ${Tarih.tarihUzun(engel.bitisTarihi)}"
                Text(
                    "#${bildirim.id} · ${bildirim.engelTuru} · ${bildirim.aciliyet} aciliyet · $foto$sure",
                    color = Tema.Metin, fontWeight = FontWeight.Medium, fontSize = 13.sp
                )
                Text("Açıklama: ${bildirim.aciklama}", color = Tema.Metin, fontSize = 13.sp, modifier = Modifier.padding(top = 6.dp))
                Text(
                    "Konum: ${String.format(Locale.US, "%.5f", bildirim.enlem)}, ${String.format(Locale.US, "%.5f", bildirim.boylam)}",
                    color = Tema.Metin, fontSize = 13.sp, modifier = Modifier.padding(top = 4.dp)
                )
                Text("Durum: ${repo.durumMetni(bildirim)}", color = Tema.IkincilMetin, fontSize = 12.sp, modifier = Modifier.padding(top = 6.dp))
            }
            Spacer(Modifier.height(12.dp))
            Row(Modifier.fillMaxWidth(), horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                PrimaryButton("Onayla", { bildirim?.let(onOnayla) }, Modifier.weight(1f), enabled = bildirim?.bekliyorMu == true)
                DangerButton("Reddet", { bildirim?.let(onReddet) }, Modifier.weight(1f), enabled = bildirim?.bekliyorMu == true)
            }
            Spacer(Modifier.height(8.dp))
            Row(Modifier.fillMaxWidth(), horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                SecondaryButton("Engel Giderildi", { bildirim?.let(onGiderildi) }, Modifier.weight(1.4f), enabled = gecerli)
                SecondaryButton("Fotoğrafı Aç", { bildirim?.let(onFotograf) }, Modifier.weight(1f), enabled = fotoVar)
            }
        }
    }
}

@Composable
private fun PhotoDialog(yol: String, onDismiss: () -> Unit) {
    val context = LocalContext.current
    val resim by produceState<androidx.compose.ui.graphics.ImageBitmap?>(null, yol) {
        value = withContext(Dispatchers.IO) {
            try {
                val f = File(yol)
                if (f.exists()) BitmapFactory.decodeFile(f.absolutePath)?.asImageBitmap() else null
            } catch (_: Exception) { null }
        }
    }
    Dialog(onDismissRequest = onDismiss, properties = DialogProperties(usePlatformDefaultWidth = false)) {
        Box(Modifier.fillMaxSize().background(Color.Black)) {
            val bm = resim
            if (bm != null) Image(bm, "Engel fotoğrafı", Modifier.fillMaxSize().padding(16.dp), contentScale = ContentScale.Fit)
            else Text("Fotoğraf dosyası bulunamadı.", color = Color.White, modifier = Modifier.align(Alignment.Center))
            SecondaryButton("Kapat", onDismiss, Modifier.align(Alignment.TopEnd).padding(16.dp))
        }
    }
}
