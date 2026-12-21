package com.fatma.accessMap.ui.theme

import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Typography
import androidx.compose.material3.lightColorScheme
import androidx.compose.runtime.Composable
import androidx.compose.ui.text.TextStyle
import androidx.compose.ui.text.font.FontFamily
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.sp

private val Renkler = lightColorScheme(
    primary = Tema.Birincil,
    onPrimary = Tema.Kart,
    primaryContainer = Tema.BirincilAcik,
    onPrimaryContainer = Tema.Metin,
    secondary = Tema.IkincilMetin,
    onSecondary = Tema.Kart,
    background = Tema.ArkaPlan,
    onBackground = Tema.Metin,
    surface = Tema.Kart,
    onSurface = Tema.Metin,
    onSurfaceVariant = Tema.IkincilMetin,
    outline = Tema.KenarlikKoyu,
    outlineVariant = Tema.Kenarlik,
    error = Tema.Hata,
    onError = Tema.Kart,
    errorContainer = Tema.HataAcik,
    onErrorContainer = Tema.Hata
)

private val Tipografi = Typography(
    bodyLarge = TextStyle(fontFamily = FontFamily.Default, fontWeight = FontWeight.Normal, fontSize = 15.sp, lineHeight = 22.sp),
    bodyMedium = TextStyle(fontFamily = FontFamily.Default, fontWeight = FontWeight.Normal, fontSize = 14.sp, lineHeight = 20.sp),
    bodySmall = TextStyle(fontFamily = FontFamily.Default, fontWeight = FontWeight.Normal, fontSize = 12.sp, lineHeight = 17.sp),
    titleLarge = TextStyle(fontFamily = FontFamily.Default, fontWeight = FontWeight.Bold, fontSize = 21.sp, lineHeight = 28.sp),
    titleMedium = TextStyle(fontFamily = FontFamily.Default, fontWeight = FontWeight.SemiBold, fontSize = 17.sp, lineHeight = 24.sp),
    titleSmall = TextStyle(fontFamily = FontFamily.Default, fontWeight = FontWeight.SemiBold, fontSize = 15.sp, lineHeight = 21.sp),
    labelLarge = TextStyle(fontFamily = FontFamily.Default, fontWeight = FontWeight.SemiBold, fontSize = 14.sp, lineHeight = 20.sp),
    labelMedium = TextStyle(fontFamily = FontFamily.Default, fontWeight = FontWeight.Medium, fontSize = 12.sp, lineHeight = 17.sp)
)

@Composable
fun AccessMapTheme(content: @Composable () -> Unit) {
    MaterialTheme(colorScheme = Renkler, typography = Tipografi, content = content)
}
