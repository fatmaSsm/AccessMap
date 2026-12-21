package com.fatma.accessMap.ui

import androidx.compose.foundation.background
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.BoxWithConstraints
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.size
import androidx.compose.foundation.layout.width
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.shape.CircleShape
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.verticalScroll
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.remember
import androidx.compose.runtime.rememberCoroutineScope
import androidx.compose.runtime.setValue
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.draw.clip
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.input.KeyboardType
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.fatma.accessMap.data.AppRepository
import com.fatma.accessMap.data.DogrulamaHatasi
import com.fatma.accessMap.data.Tarih
import com.fatma.accessMap.ui.theme.Tema
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.launch
import kotlinx.coroutines.withContext

private fun basHarfler(adSoyad: String): String {
    val parcalar = adSoyad.split(' ').filter { it.isNotBlank() }
    if (parcalar.isEmpty()) return "?"
    val tr = java.util.Locale("tr", "TR")
    val ilk = parcalar.first().substring(0, 1).uppercase(tr)
    val son = if (parcalar.size > 1) parcalar.last().substring(0, 1).uppercase(tr) else ""
    return ilk + son
}

@Composable
fun ProfileScreen(repo: AppRepository, version: Int, bump: () -> Unit) {
    val scope = rememberCoroutineScope()
    val kullanici = repo.aktifKullanici ?: return
    var adSoyad by remember(kullanici.id) { mutableStateOf(kullanici.adSoyad) }
    var email by remember(kullanici.id) { mutableStateOf(kullanici.email) }
    var telefon by remember(kullanici.id) { mutableStateOf(kullanici.telefon) }
    var merdivensiz by remember(kullanici.id) { mutableStateOf(kullanici.merdivensizRota) }
    var profilDurum by remember { mutableStateOf("") }
    var profilTuru by remember { mutableStateOf(MesajTuru.Bilgi) }
    var tercihDurum by remember { mutableStateOf("") }
    var mevcutSifre by remember { mutableStateOf("") }
    var yeniSifre by remember { mutableStateOf("") }
    var yeniSifreTekrar by remember { mutableStateOf("") }
    var sifreDurum by remember { mutableStateOf("") }
    var sifreTuru by remember { mutableStateOf(MesajTuru.Bilgi) }

    fun islem(hataAl: (String, MesajTuru) -> Unit, yap: () -> Unit, basarida: () -> Unit) {
        scope.launch {
            try {
                withContext(Dispatchers.IO) { yap() }
                basarida()
                bump()
            } catch (e: DogrulamaHatasi) {
                hataAl(e.message ?: "İşlem yapılamadı.", MesajTuru.Hata)
            } catch (e: Exception) {
                hataAl(e.message ?: "İşlem yapılamadı.", MesajTuru.Hata)
            }
        }
    }

    val ozet: @Composable () -> Unit = {
        AppCard(Modifier.fillMaxWidth()) {
            Row(verticalAlignment = Alignment.CenterVertically) {
                Box(Modifier.size(76.dp).clip(CircleShape).background(Tema.BirincilAcik), contentAlignment = Alignment.Center) {
                    Text(basHarfler(kullanici.adSoyad), color = Tema.Birincil, fontWeight = FontWeight.Bold, fontSize = 26.sp)
                }
                Spacer(Modifier.width(16.dp))
                Column(Modifier.weight(1f)) {
                    Text(kullanici.adSoyad, color = Tema.Metin, fontWeight = FontWeight.Bold, fontSize = 19.sp)
                    Text(kullanici.email, color = Tema.IkincilMetin, fontSize = 13.sp, modifier = Modifier.padding(top = 2.dp))
                    Box(Modifier.padding(top = 6.dp).background(Tema.BirincilAcik, RoundedCornerShape(12.dp)).padding(horizontal = 10.dp, vertical = 3.dp)) {
                        Text(kullanici.rolAdi, color = Tema.Birincil, fontSize = 12.sp, fontWeight = FontWeight.Medium)
                    }
                    Text("Kayıt tarihi: ${Tarih.profilTarihi(kullanici.kayitTarihi)}", color = Tema.IkincilMetin, fontSize = 12.sp, modifier = Modifier.padding(top = 5.dp))
                }
            }
        }
    }

    val kisisel: @Composable () -> Unit = {
        AppCard(Modifier.fillMaxWidth()) {
            Column {
                Text("Kişisel Bilgiler", style = androidx.compose.material3.MaterialTheme.typography.titleMedium, color = Tema.Metin, modifier = Modifier.padding(bottom = 10.dp))
                AppTextField(adSoyad, { adSoyad = it }, Modifier.fillMaxWidth(), label = "Ad Soyad", maxLength = 80)
                Spacer(Modifier.height(10.dp))
                AppTextField(email, { email = it }, Modifier.fillMaxWidth(), label = "E-posta", keyboardType = KeyboardType.Email, maxLength = 120)
                Spacer(Modifier.height(10.dp))
                AppTextField(telefon, { telefon = it }, Modifier.fillMaxWidth(), label = "Telefon (isteğe bağlı)", placeholder = "05xx xxx xx xx", keyboardType = KeyboardType.Phone, maxLength = 16)
                Spacer(Modifier.height(12.dp))
                PrimaryButton("Bilgileri Güncelle", {
                    profilDurum = ""
                    islem({ m, t -> profilDurum = m; profilTuru = t }, {
                        repo.profilGuncelle(kullanici.id, adSoyad, email, telefon)
                    }, {
                        profilDurum = "Bilgileriniz güncellendi."; profilTuru = MesajTuru.Basari
                    })
                }, Modifier.fillMaxWidth())
                StatusLine(profilDurum, profilTuru, Modifier.padding(top = 8.dp))
            }
        }
    }

    val parola: @Composable () -> Unit = {
        Column(verticalArrangement = Arrangement.spacedBy(12.dp)) {
            AppCard(Modifier.fillMaxWidth()) {
                Column {
                    Text("Erişilebilirlik Tercihleri", style = androidx.compose.material3.MaterialTheme.typography.titleMedium, color = Tema.Metin)
                    CheckRow("Merdivenli yollardan kaçın", merdivensiz, { merdivensiz = it }, modifier = Modifier.padding(top = 4.dp))
                    CheckRow("Rampa bulunan yolları tercih et", kullanici.rampaTercihi, {}, enabled = false)
                    CheckRow("Az eğimli yolları tercih et", kullanici.azEgimliRota, {}, enabled = false)
                    Text(
                        "ℹ Kampüs yol verisinde rampa ve eğim bilgisi olmadığı için bu iki tercih devre dışıdır.",
                        color = Tema.IkincilMetin, fontSize = 12.sp, modifier = Modifier.padding(vertical = 6.dp)
                    )
                    PrimaryButton("Tercihi Kaydet", {
                        tercihDurum = ""
                        islem({ m, _ -> tercihDurum = "" }, {
                            repo.tercihleriKaydet(kullanici.id, merdivensiz)
                        }, { tercihDurum = "Tercihiniz kaydedildi." })
                    }, Modifier.fillMaxWidth())
                    if (tercihDurum.isNotEmpty()) StatusLine(tercihDurum, MesajTuru.Basari, Modifier.padding(top = 8.dp))
                }
            }
            AppCard(Modifier.fillMaxWidth()) {
                Column {
                    Text("Parola Değiştir", style = androidx.compose.material3.MaterialTheme.typography.titleMedium, color = Tema.Metin, modifier = Modifier.padding(bottom = 10.dp))
                    AppTextField(mevcutSifre, { mevcutSifre = it }, Modifier.fillMaxWidth(), label = "Mevcut parola", isPassword = true, maxLength = 64)
                    Spacer(Modifier.height(10.dp))
                    AppTextField(yeniSifre, { yeniSifre = it }, Modifier.fillMaxWidth(), label = "Yeni parola (en az 8 karakter, harf ve rakam)", isPassword = true, maxLength = 64)
                    Spacer(Modifier.height(10.dp))
                    AppTextField(yeniSifreTekrar, { yeniSifreTekrar = it }, Modifier.fillMaxWidth(), label = "Yeni parola tekrar", isPassword = true, maxLength = 64)
                    Spacer(Modifier.height(12.dp))
                    PrimaryButton("Parolayı Değiştir", {
                        sifreDurum = ""
                        islem({ m, t -> sifreDurum = m; sifreTuru = t }, {
                            repo.parolaDegistir(kullanici.id, mevcutSifre, yeniSifre, yeniSifreTekrar)
                        }, {
                            mevcutSifre = ""; yeniSifre = ""; yeniSifreTekrar = ""
                            sifreDurum = "Parolanız değiştirildi."; sifreTuru = MesajTuru.Basari
                        })
                    }, Modifier.fillMaxWidth())
                    StatusLine(sifreDurum, sifreTuru, Modifier.padding(top = 8.dp))
                }
            }
        }
    }

    BoxWithConstraints(Modifier.fillMaxSize().background(Tema.ArkaPlan)) {
        val genis = maxWidth >= 900.dp
        Column(
            Modifier.fillMaxSize().verticalScroll(rememberScrollState()).padding(14.dp),
            verticalArrangement = Arrangement.spacedBy(12.dp)
        ) {
            Column(Modifier.fillMaxWidth().padding(bottom = 2.dp)) {
                Text("Profilim", style = androidx.compose.material3.MaterialTheme.typography.titleLarge, color = Tema.Metin)
                Text("Hesap bilgileriniz, erişilebilirlik tercihleriniz ve parolanız.", color = Tema.IkincilMetin, fontSize = 13.sp)
            }
            ozet()
            if (genis) {
                Row(Modifier.fillMaxWidth(), horizontalArrangement = Arrangement.spacedBy(12.dp)) {
                    Column(Modifier.weight(1f)) { kisisel() }
                    Column(Modifier.weight(1f)) { parola() }
                }
            } else {
                kisisel()
                parola()
            }
            Spacer(Modifier.height(8.dp))
        }
    }
}
