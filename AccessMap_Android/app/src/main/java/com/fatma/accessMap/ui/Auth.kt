@file:OptIn(androidx.compose.material3.ExperimentalMaterial3Api::class)

package com.fatma.accessMap.ui

import androidx.compose.foundation.Image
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
import androidx.compose.foundation.layout.safeDrawingPadding
import androidx.compose.foundation.layout.width
import androidx.compose.foundation.layout.widthIn
import androidx.compose.foundation.rememberScrollState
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
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.layout.ContentScale
import androidx.compose.ui.res.painterResource
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.input.KeyboardType
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.fatma.accessMap.R
import com.fatma.accessMap.data.AppRepository
import com.fatma.accessMap.data.DogrulamaHatasi
import com.fatma.accessMap.ui.theme.Tema
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.launch
import kotlinx.coroutines.withContext

@Composable
private fun AuthLogo(modifier: Modifier = Modifier, fill: Boolean = false) {
    Image(
        painter = painterResource(R.drawable.form1_logo),
        contentDescription = "AccessMap",
        contentScale = if (fill) ContentScale.Crop else ContentScale.Fit,
        modifier = modifier
    )
}

@Composable
fun LoginScreen(repo: AppRepository, onLoggedIn: () -> Unit, onRegister: () -> Unit) {
    var email by remember { mutableStateOf("") }
    var parola by remember { mutableStateOf("") }
    var goster by remember { mutableStateOf(false) }
    var hata by remember { mutableStateOf("") }
    var yukleniyor by remember { mutableStateOf(false) }
    val scope = rememberCoroutineScope()

    fun girisYap() {
        if (yukleniyor) return
        hata = ""
        yukleniyor = true
        scope.launch {
            try {
                val k = withContext(Dispatchers.IO) { repo.girisYap(email, parola) }
                repo.oturumBaslat(k)
                onLoggedIn()
            } catch (e: DogrulamaHatasi) {
                hata = e.message ?: "Giriş yapılamadı."
            } catch (e: Exception) {
                hata = e.message ?: "Giriş yapılamadı."
            } finally { yukleniyor = false }
        }
    }

    BoxWithConstraints(Modifier.fillMaxSize().background(Tema.ArkaPlan).safeDrawingPadding()) {
        val genis = maxWidth >= 760.dp
        if (genis) {
            Row(Modifier.fillMaxSize()) {
                Box(Modifier.weight(0.48f).fillMaxHeight().background(Tema.BirincilAcik).padding(24.dp), contentAlignment = Alignment.Center) {
                    AuthLogo(Modifier.fillMaxSize(), fill = true)
                }
                Box(Modifier.weight(0.52f).fillMaxHeight().verticalScroll(rememberScrollState()).padding(32.dp), contentAlignment = Alignment.Center) {
                    LoginForm(email, { email = it }, parola, { parola = it }, goster, { goster = it }, hata, yukleniyor, ::girisYap, onRegister)
                }
            }
        } else {
            Column(
                Modifier.fillMaxSize().verticalScroll(rememberScrollState()).padding(horizontal = 20.dp, vertical = 16.dp),
                horizontalAlignment = Alignment.CenterHorizontally
            ) {
                AuthLogo(Modifier.height(150.dp).fillMaxWidth(), fill = false)
                Spacer(Modifier.height(14.dp))
                LoginForm(email, { email = it }, parola, { parola = it }, goster, { goster = it }, hata, yukleniyor, ::girisYap, onRegister)
            }
        }
    }
}

@Composable
private fun LoginForm(
    email: String, onEmail: (String) -> Unit, parola: String, onParola: (String) -> Unit,
    goster: Boolean, onGoster: (Boolean) -> Unit, hata: String, yukleniyor: Boolean,
    onLogin: () -> Unit, onRegister: () -> Unit
) {
    Column(Modifier.widthIn(max = 440.dp).fillMaxWidth(), horizontalAlignment = Alignment.Start) {
        Text("Hoş Geldiniz!", style = androidx.compose.material3.MaterialTheme.typography.titleLarge, color = Tema.Metin)
        Text("AccessMap hesabınıza giriş yapın.", color = Tema.IkincilMetin, modifier = Modifier.padding(top = 4.dp, bottom = 16.dp))
        AppCard(Modifier.fillMaxWidth()) {
            Column {
                AppTextField(email, onEmail, Modifier.fillMaxWidth(), placeholder = "ornek@posta.mu.edu.tr", label = "E-posta", keyboardType = KeyboardType.Email, maxLength = 120)
                Spacer(Modifier.height(12.dp))
                AppTextField(parola, onParola, Modifier.fillMaxWidth(), placeholder = "Parolanız", label = "Parola", isPassword = !goster, maxLength = 64)
                CheckRow("Parolayı göster", goster, onGoster, modifier = Modifier.padding(top = 4.dp))
                if (hata.isNotEmpty()) StatusLine(hata, MesajTuru.Hata, Modifier.padding(vertical = 6.dp))
                PrimaryButton(if (yukleniyor) "Giriş yapılıyor..." else "Giriş Yap", onLogin, Modifier.fillMaxWidth().padding(top = 8.dp), enabled = !yukleniyor)
                LinkButton("Hesabın yok mu? Hesap oluştur", onRegister, Modifier.fillMaxWidth().padding(top = 4.dp))
            }
        }
        Text("Muğla Sıtkı Koçman Üniversitesi", color = Tema.IkincilMetin, fontSize = 12.sp, modifier = Modifier.padding(top = 14.dp).align(Alignment.CenterHorizontally))
    }
}

@Composable
fun RegisterScreen(repo: AppRepository, onBack: () -> Unit, onRegistered: (String) -> Unit) {
    var adSoyad by remember { mutableStateOf("") }
    var email by remember { mutableStateOf("") }
    var parola by remember { mutableStateOf("") }
    var parolaTekrar by remember { mutableStateOf("") }
    var hata by remember { mutableStateOf("") }
    var yukleniyor by remember { mutableStateOf(false) }
    val scope = rememberCoroutineScope()

    fun kayitOl() {
        if (yukleniyor) return
        hata = ""
        yukleniyor = true
        scope.launch {
            try {
                val yeni = withContext(Dispatchers.IO) { repo.kayitOl(adSoyad, email, parola, parolaTekrar) }
                repo.oturumBaslat(yeni)
                onRegistered(yeni.adSoyad)
            } catch (e: DogrulamaHatasi) {
                hata = e.message ?: "Kayıt olunamadı."
            } catch (e: Exception) {
                hata = e.message ?: "Kayıt olunamadı."
            } finally { yukleniyor = false }
        }
    }

    val form: @Composable () -> Unit = {
        Column(Modifier.widthIn(max = 460.dp).fillMaxWidth()) {
            Text("Hesap Oluştur", style = androidx.compose.material3.MaterialTheme.typography.titleLarge, color = Tema.Metin)
            Text("AccessMap'e katılmak için bilgilerinizi girin.", color = Tema.IkincilMetin, modifier = Modifier.padding(top = 4.dp, bottom = 16.dp))
            AppCard(Modifier.fillMaxWidth()) {
                Column {
                    AppTextField(adSoyad, { adSoyad = it }, Modifier.fillMaxWidth(), placeholder = "Adınız ve soyadınız", label = "Ad Soyad", maxLength = 80)
                    Spacer(Modifier.height(10.dp))
                    AppTextField(email, { email = it }, Modifier.fillMaxWidth(), placeholder = "ornek@posta.mu.edu.tr", label = "E-posta", keyboardType = KeyboardType.Email, maxLength = 120)
                    Spacer(Modifier.height(10.dp))
                    AppTextField(parola, { parola = it }, Modifier.fillMaxWidth(), placeholder = "En az 8 karakter", label = "Parola", isPassword = true, maxLength = 64)
                    Text("En az 8 karakter; en az bir harf ve bir rakam içermeli.", color = Tema.IkincilMetin, fontSize = 11.sp, modifier = Modifier.padding(top = 4.dp))
                    Spacer(Modifier.height(8.dp))
                    AppTextField(parolaTekrar, { parolaTekrar = it }, Modifier.fillMaxWidth(), placeholder = "Parolanızı tekrar girin", label = "Parola tekrar", isPassword = true, maxLength = 64)
                    if (hata.isNotEmpty()) StatusLine(hata, MesajTuru.Hata, Modifier.padding(top = 8.dp))
                    PrimaryButton(if (yukleniyor) "Kayıt olunuyor..." else "Kayıt Ol", ::kayitOl, Modifier.fillMaxWidth().padding(top = 12.dp), enabled = !yukleniyor)
                    LinkButton("Zaten hesabın var mı? Giriş yap", onBack, Modifier.fillMaxWidth().padding(top = 4.dp))
                }
            }
        }
    }

    BoxWithConstraints(Modifier.fillMaxSize().background(Tema.ArkaPlan).safeDrawingPadding()) {
        if (maxWidth >= 760.dp) {
            Row(Modifier.fillMaxSize()) {
                Box(Modifier.weight(0.46f).fillMaxHeight().background(Tema.BirincilAcik).padding(24.dp), contentAlignment = Alignment.Center) {
                    Image(painterResource(R.drawable.register_art), "AccessMap", Modifier.fillMaxSize(), contentScale = ContentScale.Crop)
                }
                Box(Modifier.weight(0.54f).fillMaxHeight().verticalScroll(rememberScrollState()).padding(28.dp), contentAlignment = Alignment.Center) { form() }
            }
        } else {
            Column(Modifier.fillMaxSize().verticalScroll(rememberScrollState()).padding(horizontal = 20.dp, vertical = 16.dp), horizontalAlignment = Alignment.CenterHorizontally) {
                Image(painterResource(R.drawable.register_art), "AccessMap", Modifier.height(150.dp).fillMaxWidth(), contentScale = ContentScale.Fit)
                Spacer(Modifier.height(12.dp))
                form()
            }
        }
    }
}
