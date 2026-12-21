package com.fatma.accessMap.ui

import androidx.activity.compose.BackHandler
import androidx.compose.foundation.Image
import androidx.compose.foundation.background
import androidx.compose.foundation.clickable
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.BoxWithConstraints
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.fillMaxHeight
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.imePadding
import androidx.compose.foundation.layout.navigationBarsPadding
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.size
import androidx.compose.foundation.layout.statusBarsPadding
import androidx.compose.foundation.layout.width
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.verticalScroll
import androidx.compose.material3.DrawerValue
import androidx.compose.material3.ModalDrawerSheet
import androidx.compose.material3.ModalNavigationDrawer
import androidx.compose.material3.Text
import androidx.compose.material3.rememberDrawerState
import androidx.compose.runtime.Composable
import androidx.compose.runtime.LaunchedEffect
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableIntStateOf
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.remember
import androidx.compose.runtime.rememberCoroutineScope
import androidx.compose.runtime.setValue
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.draw.clip
import androidx.compose.ui.res.painterResource
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.style.TextOverflow
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.fatma.accessMap.R
import com.fatma.accessMap.data.AppRepository
import com.fatma.accessMap.ui.theme.Tema
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.launch
import kotlinx.coroutines.withContext

enum class Sayfa(val baslik: String) {
    AnaSayfa("AccessMap · Kampüs Haritası"),
    EngelBildir("AccessMap · Engel Bildir"),
    Bildirimler("AccessMap · Bildirimler"),
    Profil("AccessMap · Profilim"),
    Admin("AccessMap · Yönetici Paneli")
}

@Composable
fun AccessMapApp() {
    val context = androidx.compose.ui.platform.LocalContext.current.applicationContext
    val repo = remember { AppRepository(context) }
    var yuklendi by remember { mutableStateOf(false) }
    var baslangicHatasi by remember { mutableStateOf<String?>(null) }
    var yedekUyarisi by remember { mutableStateOf<String?>(null) }
    var version by remember { mutableIntStateOf(0) }
    var kayitEkrani by remember { mutableStateOf(false) }
    var hosGeldin by remember { mutableStateOf<String?>(null) }
    val bump: () -> Unit = { version++ }

    LaunchedEffect(Unit) {
        try {
            withContext(Dispatchers.IO) { repo.yukle() }
            yedekUyarisi = repo.bozukDosyaYedegi?.let {
                "Veri dosyası okunamadığı için yeni bir dosya oluşturuldu.\nEski dosya silinmedi, şu adla saklandı:\n${it.absolutePath}"
            }
        } catch (e: Exception) {
            baslangicHatasi = "Uygulama verileri yüklenemedi:\n${e.message}"
        }
        yuklendi = true
        version++
    }

    Box(Modifier.fillMaxSize().background(Tema.ArkaPlan)) {
        if (!yuklendi) {
            Box(Modifier.fillMaxSize(), contentAlignment = Alignment.Center) { Text("Yükleniyor...", color = Tema.IkincilMetin) }
        } else if (baslangicHatasi != null) {
            Box(Modifier.fillMaxSize().padding(24.dp), contentAlignment = Alignment.Center) {
                AppCard { Text(baslangicHatasi ?: "", color = Tema.Hata) }
            }
        } else {
            val kullanici = remember(version) { repo.aktifKullanici }
            if (kullanici == null) {
                if (kayitEkrani) {
                    RegisterScreen(repo, onBack = { kayitEkrani = false }, onRegistered = { ad ->
                        kayitEkrani = false
                        hosGeldin = "Hoş geldiniz, $ad! Hesabınız oluşturuldu."
                        version++
                    })
                } else {
                    LoginScreen(repo, onLoggedIn = { version++ }, onRegister = { kayitEkrani = true })
                }
            } else {
                MainShell(repo, kullanici, version, bump, onLoggedOut = { version++ })
            }
        }
    }

    yedekUyarisi?.let { InfoDialog("Dikkat", it) { yedekUyarisi = null } }
    hosGeldin?.let { InfoDialog("İşlem başarılı", it) { hosGeldin = null } }
}

@Composable
private fun MainShell(
    repo: AppRepository, kullanici: com.fatma.accessMap.data.Kullanici,
    version: Int, bump: () -> Unit, onLoggedOut: () -> Unit
) {
    var sayfa by remember { mutableStateOf(Sayfa.AnaSayfa) }
    var cikisOnay by remember { mutableStateOf(false) }
    val drawerState = rememberDrawerState(DrawerValue.Closed)
    val scope = rememberCoroutineScope()
    val okunmamis = remember(version) { repo.okunmamisSayisi(kullanici.id) }

    BackHandler(enabled = sayfa != Sayfa.AnaSayfa) { sayfa = Sayfa.AnaSayfa }

    fun sayfaSec(yeni: Sayfa) {
        sayfa = yeni
        scope.launch { drawerState.close() }
    }

    val sidebar: @Composable () -> Unit = {
        Sidebar(
            kullanici = kullanici, aktif = sayfa, okunmamis = okunmamis,
            onSec = ::sayfaSec, onCikis = { cikisOnay = true }
        )
    }

    val icerik: @Composable () -> Unit = {
        when (sayfa) {
            Sayfa.AnaSayfa -> HomeScreen(repo, version, bump)
            Sayfa.EngelBildir -> ReportScreen(repo, version, bump)
            Sayfa.Bildirimler -> NotificationsScreen(repo, version, bump)
            Sayfa.Profil -> ProfileScreen(repo, version, bump)
            Sayfa.Admin -> AdminScreen(repo, version, bump, onMaps = { sayfa = Sayfa.AnaSayfa })
        }
    }

    BoxWithConstraints(Modifier.fillMaxSize().background(Tema.ArkaPlan)) {
        val genis = maxWidth >= 900.dp
        if (genis) {
            Row(Modifier.fillMaxSize()) {
                Box(Modifier.width(250.dp).fillMaxHeight()) { sidebar() }
                Column(Modifier.weight(1f).fillMaxHeight()) {
                    UstCubuk(sayfa.baslik, onMenu = null)
                    Box(Modifier.weight(1f).fillMaxWidth().navigationBarsPadding().imePadding()) { icerik() }
                }
            }
        } else {
            ModalNavigationDrawer(
                drawerState = drawerState,
                drawerContent = {
                    ModalDrawerSheet(drawerContainerColor = Tema.Kart, modifier = Modifier.width(290.dp)) { sidebar() }
                }
            ) {
                Column(Modifier.fillMaxSize().background(Tema.ArkaPlan)) {
                    UstCubuk(sayfa.baslik, onMenu = { scope.launch { drawerState.open() } })
                    Box(Modifier.weight(1f).fillMaxWidth().navigationBarsPadding().imePadding()) { icerik() }
                }
            }
        }
    }

    cikisOnay.let { onay ->
        if (onay) {
            ConfirmDialog("Onay", "Oturumu kapatmak istediğinize emin misiniz?", {
                repo.oturumKapat()
                onLoggedOut()
            }, { cikisOnay = false })
        }
    }
}

@Composable
private fun UstCubuk(baslik: String, onMenu: (() -> Unit)?) {
    Column(Modifier.fillMaxWidth().background(Tema.Kart)) {
        Row(
            Modifier.fillMaxWidth().statusBarsPadding().height(56.dp).padding(horizontal = 8.dp),
            verticalAlignment = Alignment.CenterVertically
        ) {
            if (onMenu != null) {
                Box(Modifier.size(44.dp).clip(RoundedCornerShape(8.dp)).clickable { onMenu() }, contentAlignment = Alignment.Center) {
                    Text("☰", color = Tema.Metin, fontSize = 22.sp)
                }
                Spacer(Modifier.width(4.dp))
            } else {
                Spacer(Modifier.width(12.dp))
            }
            Text(baslik, color = Tema.Metin, fontWeight = FontWeight.SemiBold, fontSize = 16.sp, maxLines = 1, overflow = TextOverflow.Ellipsis)
        }
        ThinDivider()
    }
}

@Composable
private fun Sidebar(
    kullanici: com.fatma.accessMap.data.Kullanici, aktif: Sayfa, okunmamis: Int,
    onSec: (Sayfa) -> Unit, onCikis: () -> Unit
) {
    Column(
        Modifier.fillMaxSize().background(Tema.Kart).statusBarsPadding().navigationBarsPadding()
            .verticalScroll(rememberScrollState()).padding(vertical = 12.dp)
    ) {
        Image(
            painterResource(R.drawable.logo_mark), "AccessMap",
            Modifier.size(108.dp).align(Alignment.CenterHorizontally)
        )
        Spacer(Modifier.height(4.dp))
        Text(kullanici.adSoyad, color = Tema.Metin, fontWeight = FontWeight.SemiBold, fontSize = 15.sp, maxLines = 1, overflow = TextOverflow.Ellipsis, modifier = Modifier.padding(horizontal = 16.dp))
        Text(kullanici.rolAdi, color = Tema.IkincilMetin, fontSize = 12.sp, modifier = Modifier.padding(horizontal = 16.dp, vertical = 2.dp))
        Spacer(Modifier.height(10.dp))
        ThinDivider()
        Spacer(Modifier.height(8.dp))

        KenarOge("Ana Sayfa", aktif == Sayfa.AnaSayfa) { onSec(Sayfa.AnaSayfa) }
        KenarOge("Engel Bildir", aktif == Sayfa.EngelBildir) { onSec(Sayfa.EngelBildir) }
        KenarOge(if (okunmamis > 0) "Bildirimler ($okunmamis)" else "Bildirimler", aktif == Sayfa.Bildirimler) { onSec(Sayfa.Bildirimler) }
        KenarOge("Profil", aktif == Sayfa.Profil) { onSec(Sayfa.Profil) }
        if (kullanici.bildirimIncelemeYetkisiVarMi) {
            KenarOge("Yönetici Paneli", aktif == Sayfa.Admin) { onSec(Sayfa.Admin) }
        }
        Spacer(Modifier.height(10.dp))
        ThinDivider()
        Spacer(Modifier.height(8.dp))
        KenarOge("Çıkış Yap", secili = false, renk = Tema.Hata, onClick = onCikis)
    }
}

@Composable
private fun KenarOge(metin: String, secili: Boolean, renk: androidx.compose.ui.graphics.Color = Tema.Metin, onClick: () -> Unit) {
    Row(
        Modifier.fillMaxWidth().background(if (secili) Tema.BirincilAcik else Tema.Kart).clickable { onClick() }
            .padding(horizontal = 16.dp, vertical = 13.dp),
        verticalAlignment = Alignment.CenterVertically
    ) {
        Box(Modifier.width(3.dp).height(22.dp).background(if (secili) Tema.Birincil else Tema.Kart))
        Spacer(Modifier.width(10.dp))
        Text(metin, color = if (secili) Tema.Birincil else renk, fontWeight = if (secili) FontWeight.Bold else FontWeight.Normal, fontSize = 14.sp)
    }
}
