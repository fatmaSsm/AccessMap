package com.fatma.accessMap.ui

import android.graphics.BitmapFactory
import androidx.activity.compose.rememberLauncherForActivityResult
import androidx.activity.result.contract.ActivityResultContracts
import androidx.compose.foundation.Image
import androidx.compose.foundation.background
import androidx.compose.foundation.border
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
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.verticalScroll
import androidx.compose.material3.Text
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
import androidx.compose.ui.graphics.asImageBitmap
import androidx.compose.ui.layout.ContentScale
import androidx.compose.ui.platform.LocalContext
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.fatma.accessMap.core.KampusKonumlari
import com.fatma.accessMap.core.Konum
import com.fatma.accessMap.core.Koordinat
import com.fatma.accessMap.data.AppRepository
import com.fatma.accessMap.data.DogrulamaHatasi
import com.fatma.accessMap.ui.theme.Tema
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.launch
import kotlinx.coroutines.withContext
import java.io.File
import java.util.Locale

@Composable
fun ReportScreen(repo: AppRepository, version: Int, bump: () -> Unit) {
    val context = LocalContext.current
    val scope = rememberCoroutineScope()
    val konumlar = remember { KampusKonumlari.tumu }
    var engelTuru by remember { mutableStateOf<String?>(null) }
    var aciliyet by remember { mutableStateOf("Normal") }
    var konum by remember { mutableStateOf<Konum?>(null) }
    var aciklama by remember { mutableStateOf("") }
    var nokta by remember { mutableStateOf<Koordinat?>(null) }
    var fotoyol by remember { mutableStateOf<String?>(null) }
    var fotoHata by remember { mutableStateOf("") }
    var hata by remember { mutableStateOf("") }
    var mesaj by remember { mutableStateOf<String?>(null) }
    var odakId by remember { mutableStateOf<Int?>(null) }
    var odakSayaci by remember { mutableIntStateOf(0) }
    var gonderiliyor by remember { mutableStateOf(false) }
    val engeller = remember(version) { repo.aktifEngeller() }

    val fotoSecici = rememberLauncherForActivityResult(ActivityResultContracts.GetContent()) { uri ->
        if (uri == null) return@rememberLauncherForActivityResult
        fotoHata = ""
        scope.launch {
            val dosya = withContext(Dispatchers.IO) {
                try {
                    val mime = context.contentResolver.getType(uri)
                    if (mime != "image/jpeg" && mime != "image/png") return@withContext null
                    val uzanti = if (mime == "image/png") "png" else "jpg"
                    val hedef = File(context.cacheDir, "secili_fotograf_${System.currentTimeMillis()}.$uzanti")
                    context.contentResolver.openInputStream(uri)?.use { giris ->
                        hedef.outputStream().use { cikis ->
                            val tampon = ByteArray(8192); var toplam = 0L
                            while (true) {
                                val n = giris.read(tampon); if (n < 0) break
                                toplam += n
                                if (toplam > AppRepository.EN_BUYUK_FOTOGRAF) { hedef.delete(); return@withContext null }
                                cikis.write(tampon, 0, n)
                            }
                        }
                    } ?: run { hedef.delete(); return@withContext null }
                    val opts = BitmapFactory.Options().apply { inJustDecodeBounds = true }
                    BitmapFactory.decodeFile(hedef.absolutePath, opts)
                    if (opts.outWidth <= 0 || opts.outHeight <= 0) { hedef.delete(); return@withContext null }
                    hedef.absolutePath
                } catch (_: Exception) { null }
            }
            if (dosya == null) {
                fotoHata = "Fotoğraf en fazla 5 MB olabilir ve geçerli bir JPG veya PNG olmalıdır."
            } else {
                fotoyol = dosya
            }
        }
    }

    val fotoBitmap by produceState<androidx.compose.ui.graphics.ImageBitmap?>(null, fotoyol) {
        value = null
        val yol = fotoyol ?: return@produceState
        value = withContext(Dispatchers.IO) {
            try { BitmapFactory.decodeFile(yol)?.asImageBitmap() } catch (_: Exception) { null }
        }
    }

    fun temizle() {
        engelTuru = null; aciliyet = "Normal"; konum = null; aciklama = ""
        nokta = null; fotoyol = null; fotoHata = ""; hata = ""; odakId = null
    }

    fun gonder() {
        if (gonderiliyor) return
        hata = ""
        gonderiliyor = true
        scope.launch {
            try {
                withContext(Dispatchers.IO) {
                    repo.bildirimGonder(
                        repo.kullaniciGetir(), konum, nokta, engelTuru, aciliyet, aciklama, fotoyol
                    )
                }
                mesaj = "Engel bildiriminiz alındı. Yönetici incelemesinden sonra size bildirim gönderilecek."
                temizle()
                bump()
            } catch (e: DogrulamaHatasi) {
                hata = e.message ?: "Bildirim gönderilemedi."
            } catch (e: Exception) {
                hata = "Bildirim kaydedilemedi: ${e.message}"
            } finally { gonderiliyor = false }
        }
    }

    val harita: @Composable (Modifier) -> Unit = { mod ->
        CampusMap(
            modifier = mod,
            locations = konumlar, obstacles = engeller,
            selectionMode = true, selectedObstaclePoint = nokta,
            focusedLocationId = odakId, focusNonce = odakSayaci,
            onMapClick = { secilen ->
                nokta = secilen
                val enYakin = KampusKonumlari.enYakin(secilen)
                konum = enYakin
            },
            onLocationClick = { k ->
                konum = k
                if (nokta == null) { odakId = k.id; odakSayaci++ }
            }
        )
    }

    val form: @Composable () -> Unit = {
        Column(Modifier.fillMaxWidth().padding(12.dp), verticalArrangement = Arrangement.spacedBy(10.dp)) {
            Text("Engel Bildir", style = androidx.compose.material3.MaterialTheme.typography.titleLarge, color = Tema.Metin)
            AppCard(Modifier.fillMaxWidth()) {
                Column {
                    DropdownField("Engel türü", engelTuru, AppRepository.ENGEL_TURLERI, { it }, { engelTuru = it })
                    Spacer(Modifier.height(10.dp))
                    DropdownField("Aciliyet durumu", aciliyet, AppRepository.ACILIYET_SEVIYELERI, { it }, { aciliyet = it })
                    Spacer(Modifier.height(10.dp))
                    DropdownField("Yakındaki kampüs konumu", konum, konumlar, { it.ad }, { secim ->
                        konum = secim
                        if (nokta == null) { odakId = secim.id; odakSayaci++ }
                    })
                    val secilen = nokta
                    Text(
                        if (secilen == null) "⚠ Haritaya tıklayarak engelin yerini işaretleyin."
                        else "✓ İşaretlenen nokta: $secilen (${KampusKonumlari.enYakin(secilen).ad} yakını)",
                        color = if (secilen == null) Tema.Uyari else Tema.Basari,
                        fontSize = 12.sp, modifier = Modifier.padding(top = 8.dp)
                    )
                    Spacer(Modifier.height(10.dp))
                    FieldLabel("Açıklama")
                    AppTextField(
                        aciklama, { aciklama = it }, Modifier.fillMaxWidth().heightIn(min = 110.dp),
                        placeholder = "Engelin durumunu ve konumunu kısaca anlatın...", singleLine = false, maxLength = 300
                    )
                    val uzunluk = aciklama.trim().length
                    Text(
                        "$uzunluk / 300 karakter (en az 10)",
                        color = if (uzunluk in 1..9) Tema.Uyari else Tema.IkincilMetin, fontSize = 11.sp,
                        modifier = Modifier.padding(top = 4.dp)
                    )
                    Spacer(Modifier.height(8.dp))
                    FieldLabel("Fotoğraf (isteğe bağlı)")
                    Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                        SecondaryButton("Fotoğraf Seç", { try { fotoSecici.launch("image/*") } catch (_: Exception) { fotoHata = "Fotoğraf seçici açılamadı." } }, Modifier.weight(1f))
                        SecondaryButton("Fotoğrafı Kaldır", { fotoyol = null; fotoHata = "" }, Modifier.weight(1f), enabled = fotoyol != null)
                    }
                    if (fotoHata.isNotEmpty()) StatusLine(fotoHata, MesajTuru.Uyari, Modifier.padding(top = 6.dp))
                    if (fotoyol != null) {
                        Box(
                            Modifier.fillMaxWidth().height(180.dp).padding(top = 8.dp)
                                .background(Tema.ArkaPlan, RoundedCornerShape(8.dp)).border(1.dp, Tema.Kenarlik, RoundedCornerShape(8.dp)),
                            contentAlignment = Alignment.Center
                        ) {
                            val bm = fotoBitmap
                            if (bm != null) Image(bm, "Seçilen fotoğraf", Modifier.fillMaxSize().padding(4.dp), contentScale = ContentScale.Fit)
                            else Text("Önizleme yükleniyor...", color = Tema.IkincilMetin, fontSize = 12.sp)
                        }
                    }
                    if (hata.isNotEmpty()) StatusLine(hata, MesajTuru.Hata, Modifier.padding(top = 8.dp))
                    PrimaryButton(if (gonderiliyor) "Gönderiliyor..." else "Bildirimi Gönder", ::gonder, Modifier.fillMaxWidth().padding(top = 10.dp), enabled = !gonderiliyor)
                }
            }
        }
    }

    BoxWithConstraints(Modifier.fillMaxSize().background(Tema.ArkaPlan)) {
        if (maxWidth >= 900.dp) {
            Row(Modifier.fillMaxSize()) {
                Column(Modifier.width(450.dp).fillMaxHeight().verticalScroll(rememberScrollState())) { form() }
                Box(Modifier.weight(1f).fillMaxHeight().padding(10.dp)) {
                    AppCard(Modifier.fillMaxSize(), padding = 0.dp) {
                        Box(Modifier.fillMaxSize()) {
                            harita(Modifier.fillMaxSize())
                            Box(Modifier.align(Alignment.TopStart).padding(10.dp).background(Tema.Kart, RoundedCornerShape(6.dp)).padding(horizontal = 10.dp, vertical = 6.dp)) {
                                Text("Konum Seçimi", color = Tema.Metin, fontWeight = FontWeight.SemiBold, fontSize = 13.sp)
                            }
                        }
                    }
                }
            }
        } else {
            Column(Modifier.fillMaxSize().verticalScroll(rememberScrollState())) {
                Box(Modifier.padding(10.dp).fillMaxWidth().height(320.dp)) {
                    AppCard(Modifier.fillMaxSize(), padding = 0.dp) {
                        Box(Modifier.fillMaxSize()) {
                            harita(Modifier.fillMaxSize())
                            Box(Modifier.align(Alignment.TopStart).padding(10.dp).background(Tema.Kart, RoundedCornerShape(6.dp)).padding(horizontal = 10.dp, vertical = 6.dp)) {
                                Text("Konum Seçimi", color = Tema.Metin, fontWeight = FontWeight.SemiBold, fontSize = 13.sp)
                            }
                        }
                    }
                }
                form()
            }
        }
    }

    mesaj?.let { InfoDialog("İşlem başarılı", it) { mesaj = null } }
}
