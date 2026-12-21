package com.fatma.accessMap.ui

import androidx.compose.foundation.background
import androidx.compose.foundation.border
import androidx.compose.foundation.clickable
import androidx.compose.foundation.horizontalScroll
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.size
import androidx.compose.foundation.layout.width
import androidx.compose.foundation.layout.widthIn
import androidx.compose.foundation.lazy.LazyColumn
import androidx.compose.foundation.lazy.items
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.shape.CircleShape
import androidx.compose.foundation.shape.RoundedCornerShape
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
import androidx.compose.ui.draw.clip
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.style.TextOverflow
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.fatma.accessMap.data.AppRepository
import com.fatma.accessMap.data.Bildirim
import com.fatma.accessMap.data.Tarih
import com.fatma.accessMap.ui.theme.Tema
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.launch
import kotlinx.coroutines.withContext

@Composable
private fun FiltreButonu(metin: String, secili: Boolean, onClick: () -> Unit) {
    Box(
        Modifier.clip(RoundedCornerShape(18.dp))
            .background(if (secili) Tema.BirincilAcik else Tema.Kart)
            .border(1.dp, if (secili) Tema.Birincil else Tema.KenarlikKoyu, RoundedCornerShape(18.dp))
            .clickable(onClick = onClick).padding(horizontal = 14.dp, vertical = 8.dp)
    ) { Text(metin, color = if (secili) Tema.Birincil else Tema.Metin, fontWeight = if (secili) FontWeight.SemiBold else FontWeight.Normal, fontSize = 13.sp) }
}

@Composable
fun NotificationsScreen(repo: AppRepository, version: Int, bump: () -> Unit) {
    val scope = rememberCoroutineScope()
    val kullanici = repo.aktifKullanici ?: return
    var filtre by remember { mutableIntStateOf(0) }
    var mesaj by remember { mutableStateOf<String?>(null) }

    fun filtreParametre(): Pair<Boolean, String?> = when (filtre) {
        1 -> true to null
        2 -> false to Bildirim.TurRota
        3 -> false to Bildirim.TurEngel
        else -> false to null
    }
    val (okunmamis, tur) = filtreParametre()
    val liste = remember(version, filtre) { repo.kullaniciBildirimleri(kullanici.id, okunmamis, tur) }
    val okunmamisSayi = remember(version) { repo.okunmamisSayisi(kullanici.id) }

    fun islem(yap: () -> Unit) {
        scope.launch {
            try {
                withContext(Dispatchers.IO) { yap() }
                bump()
            } catch (e: Exception) { mesaj = "İşlem kaydedilemedi: ${e.message}" }
        }
    }

    Column(Modifier.fillMaxSize().background(Tema.ArkaPlan)) {
        Column(Modifier.fillMaxWidth().widthIn(max = 960.dp).align(Alignment.CenterHorizontally).padding(horizontal = 16.dp, vertical = 14.dp)) {
            SectionHeader("Bildirimler", "Engel bildirimlerinizin durumu ve oluşturduğunuz rotalar.")
            Spacer(Modifier.height(12.dp))
            Row(Modifier.fillMaxWidth(), verticalAlignment = Alignment.CenterVertically) {
                Row(
                    Modifier.weight(1f).horizontalScroll(rememberScrollState()),
                    horizontalArrangement = Arrangement.spacedBy(6.dp)
                ) {
                    FiltreButonu("Tümü", filtre == 0) { filtre = 0 }
                    FiltreButonu("Okunmadı", filtre == 1) { filtre = 1 }
                    FiltreButonu("Rota", filtre == 2) { filtre = 2 }
                    FiltreButonu("Engel", filtre == 3) { filtre = 3 }
                }
                Spacer(Modifier.width(8.dp))
                SecondaryButton("Tümünü okundu işaretle", {
                    islem { repo.tumunuOkunduIsaretle(kullanici.id) }
                }, Modifier.widthIn(max = 210.dp), enabled = okunmamisSayi > 0)
            }
            Spacer(Modifier.height(12.dp))
            if (liste.isEmpty()) {
                Box(Modifier.fillMaxWidth().padding(top = 48.dp), contentAlignment = Alignment.Center) {
                    Text("Bu filtrede gösterilecek bildirim yok.", color = Tema.IkincilMetin)
                }
            } else {
                LazyColumn(Modifier.fillMaxWidth(), verticalArrangement = Arrangement.spacedBy(10.dp)) {
                    items(liste, key = { it.id }) { bildirim ->
                        BildirimKarti(bildirim, onOkundu = {
                            islem { repo.okunduIsaretle(bildirim.id) }
                        })
                    }
                }
            }
        }
    }
    mesaj?.let { InfoDialog("Bir sorun oluştu", it) { mesaj = null } }
}

@Composable
private fun BildirimKarti(bildirim: Bildirim, onOkundu: () -> Unit) {
    AppCard(Modifier.fillMaxWidth(), padding = 0.dp, borderColor = if (bildirim.okunduMu) Tema.Kenarlik else Tema.KenarlikKoyu) {
        Row(Modifier.fillMaxWidth().padding(14.dp), verticalAlignment = Alignment.Top) {
            Box(
                Modifier.size(42.dp).clip(CircleShape).background(Tema.BirincilAcik),
                contentAlignment = Alignment.Center
            ) {
                Text(
                    when (bildirim.bildirimTuru) {
                        Bildirim.TurEngel -> "!"
                        Bildirim.TurRota -> "➜"
                        else -> "i"
                    },
                    color = Tema.Birincil, fontWeight = FontWeight.Bold, fontSize = 18.sp
                )
            }
            Spacer(Modifier.width(12.dp))
            Column(Modifier.weight(1f)) {
                Row(verticalAlignment = Alignment.CenterVertically) {
                    Text(bildirim.baslik, color = Tema.Metin, fontWeight = FontWeight.SemiBold, fontSize = 15.sp, modifier = Modifier.weight(1f, fill = false))
                    if (!bildirim.okunduMu) {
                        Spacer(Modifier.width(8.dp))
                        Text("● Yeni", color = Tema.Birincil, fontWeight = FontWeight.Bold, fontSize = 11.sp)
                    }
                }
                Text(bildirim.mesaj, color = Tema.Metin, fontSize = 13.sp, maxLines = 2, overflow = TextOverflow.Ellipsis, modifier = Modifier.padding(top = 3.dp))
                Text(Tarih.bildirimTarihi(bildirim.tarih), color = Tema.IkincilMetin, fontSize = 11.sp, modifier = Modifier.padding(top = 4.dp))
                if (!bildirim.okunduMu) {
                    LinkButton("✓ Okundu işaretle", onOkundu, Modifier.padding(top = 0.dp))
                }
            }
        }
    }
}
