package com.fatma.accessMap.ui

import android.content.Context
import android.graphics.BitmapFactory
import android.graphics.Paint
import androidx.compose.foundation.Canvas
import androidx.compose.foundation.background
import androidx.compose.foundation.border
import androidx.compose.foundation.clickable
import androidx.compose.foundation.gestures.detectTapGestures
import androidx.compose.foundation.gestures.detectTransformGestures
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.size
import androidx.compose.foundation.layout.width
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.runtime.LaunchedEffect
import androidx.compose.runtime.derivedStateOf
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableFloatStateOf
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.remember
import androidx.compose.runtime.rememberCoroutineScope
import androidx.compose.runtime.setValue
import androidx.compose.runtime.snapshotFlow
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.draw.clip
import androidx.compose.ui.geometry.CornerRadius
import androidx.compose.ui.geometry.Offset
import androidx.compose.ui.geometry.Size as GeomSize
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.graphics.ImageBitmap
import androidx.compose.ui.graphics.Path
import androidx.compose.ui.graphics.PathEffect
import androidx.compose.ui.graphics.StrokeCap
import androidx.compose.ui.graphics.StrokeJoin
import androidx.compose.ui.graphics.asImageBitmap
import androidx.compose.ui.graphics.drawscope.Stroke
import androidx.compose.ui.graphics.nativeCanvas
import androidx.compose.ui.input.pointer.pointerInput
import androidx.compose.ui.layout.onSizeChanged
import androidx.compose.ui.platform.LocalContext
import androidx.compose.ui.platform.LocalDensity
import androidx.compose.ui.semantics.contentDescription
import androidx.compose.ui.semantics.semantics
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.IntOffset
import androidx.compose.ui.unit.IntSize
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.fatma.accessMap.core.EngelNoktasi
import com.fatma.accessMap.core.Konum
import com.fatma.accessMap.core.Koordinat
import com.fatma.accessMap.core.Rota
import com.fatma.accessMap.core.KampusKonumlari
import com.fatma.accessMap.data.Engel
import com.fatma.accessMap.ui.theme.Tema
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.async
import kotlinx.coroutines.awaitAll
import kotlinx.coroutines.coroutineScope
import kotlinx.coroutines.launch
import kotlinx.coroutines.withContext
import java.io.File
import java.net.HttpURLConnection
import java.net.URL
import kotlin.math.atan
import kotlin.math.cos
import kotlin.math.floor
import kotlin.math.ln
import kotlin.math.log2
import kotlin.math.max
import kotlin.math.min
import kotlin.math.pow
import kotlin.math.roundToInt
import kotlin.math.sinh
import kotlin.math.tan

private data class TileKey(val z: Int, val x: Int, val y: Int)

private const val MIN_ZOOM = 14f
private const val MAX_ZOOM = 20f
private val TILE_URL = "https://basemaps.cartocdn.com/rastertiles/voyager/%d/%d/%d.png?key=cb1_4tl7_1_fe51e61929318746d1da3314"

private fun worldSize(z: Float): Double = 256.0 * 2.0.pow(z.toDouble())
private fun lngToWorldX(lng: Double): Double = (lng + 180.0) / 360.0
private fun latToWorldY(lat: Double): Double {
    val rad = Math.toRadians(lat)
    return (1.0 - ln(tan(rad) + 1.0 / cos(rad)) / Math.PI) / 2.0
}
private fun worldXToLng(x: Double): Double = x * 360.0 - 180.0
private fun worldYToLat(y: Double): Double = Math.toDegrees(atan(sinh(Math.PI * (1.0 - 2.0 * y))))

private fun coordToWorld(c: Koordinat, z: Float): Offset {
    val s = worldSize(z)
    return Offset((lngToWorldX(c.boylam) * s).toFloat(), (latToWorldY(c.enlem) * s).toFloat())
}
private fun worldToCoord(w: Offset, z: Float): Koordinat {
    val s = worldSize(z)
    return Koordinat(
        worldYToLat((w.y / s).toDouble()).coerceIn(-85.0, 85.0),
        worldXToLng((w.x / s).toDouble())
    )
}

private suspend fun loadTile(context: Context, key: TileKey): ImageBitmap? = withContext(Dispatchers.IO) {
    try {
        val klasor = File(context.cacheDir, "maptiles").apply { mkdirs() }
        val dosya = File(klasor, "${key.z}_${key.x}_${key.y}.png")
        val gecerli = dosya.exists() && dosya.length() > 0 &&
            System.currentTimeMillis() - dosya.lastModified() < 7L * 86_400_000L
        val bytes = if (gecerli) dosya.readBytes() else {
            val baglanti = (URL(String.format(TILE_URL, key.z, key.x, key.y)).openConnection() as HttpURLConnection)
            baglanti.connectTimeout = 8000; baglanti.readTimeout = 10000
            baglanti.setRequestProperty("User-Agent", "AccessMap/1.0 (Android)")
            try {
                if (baglanti.responseCode != 200) return@withContext null
                baglanti.inputStream.use { giris ->
                    val veri = giris.readBytes()
                    dosya.writeBytes(veri)
                    veri
                }
            } finally { baglanti.disconnect() }
        }
        val bitmap = BitmapFactory.decodeByteArray(bytes, 0, bytes.size) ?: return@withContext null
        bitmap.asImageBitmap()
    } catch (_: Exception) {
        null
    }
}

@Composable
fun CampusMap(
    modifier: Modifier = Modifier,
    locations: List<Konum> = KampusKonumlari.tumu,
    obstacles: List<Engel> = emptyList(),
    route: Rota? = null,
    routeStart: Konum? = null,
    routeEnd: Konum? = null,
    selectionMode: Boolean = false,
    selectedObstaclePoint: Koordinat? = null,
    focusedLocationId: Int? = null,
    focusNonce: Int = 0,
    onLocationClick: (Konum) -> Unit = {},
    onMapClick: (Koordinat) -> Unit = {}
) {
    val context = LocalContext.current
    val scope = rememberCoroutineScope()
    val density = LocalDensity.current
    var center by remember { mutableStateOf(Koordinat(37.1660, 28.3745)) }
    var zoom by remember { mutableFloatStateOf(16f) }
    var boyut by remember { mutableStateOf(IntSize.Zero) }
    var tiles by remember { mutableStateOf<Map<TileKey, ImageBitmap>>(emptyMap()) }
    var ilkSigdirma by remember { mutableStateOf(false) }
    var tileHatasi by remember { mutableStateOf(0) }
    var tileBasarili by remember { mutableStateOf(0) }
    var bant by remember { mutableStateOf(false) }
    var tooltipId by remember { mutableStateOf<Int?>(null) }
    var seciliEngel by remember { mutableStateOf<Engel?>(null) }

    fun ekranNoktasi(c: Koordinat): Offset {
        if (boyut.width == 0 || boyut.height == 0) return Offset.Zero
        val cw = coordToWorld(center, zoom)
        val w = coordToWorld(c, zoom)
        return Offset(w.x - cw.x + boyut.width / 2f, w.y - cw.y + boyut.height / 2f)
    }

    fun alandanKoordinat(nokta: Offset): Koordinat {
        val cw = coordToWorld(center, zoom)
        val w = Offset(cw.x + nokta.x - boyut.width / 2f, cw.y + nokta.y - boyut.height / 2f)
        return worldToCoord(w, zoom)
    }

    fun sigdir(noktalar: List<Koordinat>, altBoslukDp: Float = 80f) {
        if (boyut.width == 0 || boyut.height == 0 || noktalar.isEmpty()) return
        val minLng = noktalar.minOf { it.boylam }; val maxLng = noktalar.maxOf { it.boylam }
        val minY = noktalar.minOf { latToWorldY(it.enlem) }; val maxY = noktalar.maxOf { latToWorldY(it.enlem) }
        val dx = max(0.00001, lngToWorldX(maxLng) - lngToWorldX(minLng))
        val dy = max(0.00001, maxY - minY)
        val padding = 36f
        val altBosluk = altBoslukDp * density.density
        val scaleX = (boyut.width - padding * 2) / (dx * 256.0)
        val scaleY = (boyut.height - padding - altBosluk) / (dy * 256.0)
        val yeniZoom = (log2(min(scaleX, scaleY))).toFloat().coerceIn(MIN_ZOOM, 18f)
        val merkezX = (lngToWorldX(minLng) + lngToWorldX(maxLng)) / 2.0
        val merkezY = (minY + maxY) / 2.0
        center = Koordinat(worldYToLat(merkezY), worldXToLng(merkezX))
        zoom = yeniZoom
    }

    LaunchedEffect(boyut, locations) {
        if (!ilkSigdirma && boyut.width > 0 && boyut.height > 0 && locations.isNotEmpty()) {
            sigdir(locations.map { it.koordinat }, 36f)
            ilkSigdirma = true
        }
    }

    LaunchedEffect(route, boyut) {
        if (route != null && route.yolNoktalari.isNotEmpty() && boyut.width > 0)
            sigdir(route.yolNoktalari, 110f)
    }

    LaunchedEffect(focusedLocationId, focusNonce, boyut) {
        if (focusNonce > 0 && focusedLocationId != null && boyut.width > 0) {
            val k = locations.firstOrNull { it.id == focusedLocationId } ?: return@LaunchedEffect
            center = k.koordinat; zoom = 18f; tooltipId = k.id
        }
    }

    val gorunurKareler by remember {
        derivedStateOf {
            if (boyut.width == 0 || boyut.height == 0) emptyList() else {
                val z = zoom.roundToInt().coerceIn(14, 20)
                val tileWorld = 256.0 * 2.0.pow((zoom - z).toDouble())
                val cw = coordToWorld(center, zoom)
                val sol = cw.x - boyut.width / 2f; val ust = cw.y - boyut.height / 2f
                val minX = floor(sol / tileWorld).toInt(); val maxX = floor((sol + boyut.width) / tileWorld).toInt()
                val minY = floor(ust / tileWorld).toInt(); val maxY = floor((ust + boyut.height) / tileWorld).toInt()
                val n = 1 shl z
                val liste = ArrayList<TileKey>()
                for (x in minX..maxX) for (y in minY..maxY) {
                    if (y !in 0 until n) continue
                    val sariliX = ((x % n) + n) % n
                    liste.add(TileKey(z, sariliX, y))
                }
                liste
            }
        }
    }

    LaunchedEffect(gorunurKareler) {
        val istenen = gorunurKareler.toSet()
        if (istenen.isEmpty()) return@LaunchedEffect
        tiles = tiles.filterKeys { it.z == istenen.first().z && it in istenen || it in istenen }.let { eski ->
            if (eski.size > 80) eski.entries.toList().takeLast(80).associate { it.key to it.value } else eski
        }
        val eksik = istenen.filter { !tiles.containsKey(it) }
        if (eksik.isEmpty()) return@LaunchedEffect
        val sonuclar = coroutineScope {
            eksik.map { key -> async { key to loadTile(context, key) } }.awaitAll()
        }
        val yeni = tiles.toMutableMap()
        var basarili = 0; var hatali = 0
        for ((key, resim) in sonuclar) {
            if (resim != null) { yeni[key] = resim; basarili++ } else hatali++
        }
        tiles = yeni
        if (basarili > 0) {
            tileBasarili += basarili
            if (bant) { bant = false; tileHatasi = 0 }
        }
        if (hatali > 0 && basarili == 0) {
            tileHatasi += hatali
            if (tileHatasi >= 3 && tileBasarili == 0) bant = true
        }
    }

    Box(
        modifier.clip(RoundedCornerShape(8.dp)).background(Color(0xFFE8E4F4))
            .semantics { contentDescription = "Muğla Sıtkı Koçman Üniversitesi kampüs haritası" }
            .onSizeChanged { boyut = it }
            .pointerInput(boyut) {
                detectTapGestures { nokta ->
                    val eskiEngel = seciliEngel
                    seciliEngel = null
                    // Önce engel işaretçileri
                    val engelHit = obstacles.firstOrNull { e ->
                        (ekranNoktasi(Koordinat(e.enlem, e.boylam)) - nokta).getDistance() <= 20f * density.density
                    }
                    if (engelHit != null) { seciliEngel = engelHit; return@detectTapGestures }
                    val konumHit = locations.firstOrNull { k ->
                        (ekranNoktasi(k.koordinat) - nokta).getDistance() <= 18f * density.density
                    }
                    if (konumHit != null) { onLocationClick(konumHit); return@detectTapGestures }
                    if (eskiEngel != null) return@detectTapGestures
                    if (selectionMode) onMapClick(alandanKoordinat(nokta))
                }
            }
            .pointerInput(boyut) {
                detectTransformGestures { centroid, pan, zoomChange, _ ->
                    if (boyut.width == 0 || boyut.height == 0) return@detectTransformGestures
                    val yeniZoom = (zoom * zoomChange).coerceIn(MIN_ZOOM, MAX_ZOOM)
                    val ekranMerkez = Offset(boyut.width / 2f, boyut.height / 2f)
                    val eskiMerkezDunya = coordToWorld(center, zoom)
                    val odakDunyaEski = eskiMerkezDunya + (centroid - ekranMerkez)
                    val odakKoordinat = worldToCoord(odakDunyaEski, zoom)
                    val odakDunyaYeni = coordToWorld(odakKoordinat, yeniZoom)
                    val yeniMerkezDunya = odakDunyaYeni - centroid - pan + ekranMerkez
                    center = worldToCoord(yeniMerkezDunya, yeniZoom)
                    zoom = yeniZoom
                }
            }
    ) {
        Canvas(Modifier.fillMaxSize()) {
            val cw = coordToWorld(center, zoom)
            val ekranMerkez = Offset(size.width / 2f, size.height / 2f)
            val z = zoom.roundToInt().coerceIn(14, 20)
            val tileWorld = 256.0 * 4.0.pow(0.0) * 2.0.pow((zoom - z).toDouble()).toFloat()

            for (key in gorunurKareler) {
                val resim = tiles[key] ?: continue
                val dunyaX = key.x.toFloat() * tileWorld
                val dunyaY = key.y.toFloat() * tileWorld
                val sol = (dunyaX - cw.x + ekranMerkez.x).roundToInt()
                val ust = (dunyaY - cw.y + ekranMerkez.y).roundToInt()
                val boy = (tileWorld + 1f).roundToInt()
                drawImage(resim, dstOffset = IntOffset(sol, ust), dstSize = IntSize(boy, boy))
            }

            fun ekran(c: Koordinat): Offset {
                val w = coordToWorld(c, zoom)
                return Offset(w.x - cw.x + ekranMerkez.x, w.y - cw.y + ekranMerkez.y)
            }

            fun cizgi(noktalar: List<Koordinat>, renk: Color, kalinlik: Float, efekt: PathEffect? = null) {
                if (noktalar.size < 2) return
                val path = Path()
                val ilk = ekran(noktalar[0])
                path.moveTo(ilk.x, ilk.y)
                for (i in 1 until noktalar.size) {
                    val p = ekran(noktalar[i]); path.lineTo(p.x, p.y)
                }
                drawPath(path, renk, style = Stroke(kalinlik, cap = StrokeCap.Round, join = StrokeJoin.Round, pathEffect = efekt))
            }

            if (route != null && route.yolNoktalari.size >= 2) {
                val n = route.yolNoktalari
                val baglantiEfekti = PathEffect.dashPathEffect(floatArrayOf(4f * density.density, 6f * density.density))
                cizgi(listOf(n[0], n[1]), Color(0xFF5E5873), 3f * density.density, baglantiEfekti)
                cizgi(listOf(n[n.size - 2], n[n.size - 1]), Color(0xFF5E5873), 3f * density.density, baglantiEfekti)
                val yol = n.subList(1, n.size - 1)
                cizgi(yol, Color.White.copy(alpha = 0.9f), 9f * density.density)
                cizgi(yol, Tema.Birincil, 5f * density.density)
                val merdivenEfekti = PathEffect.dashPathEffect(floatArrayOf(2f * density.density, 7f * density.density))
                for (m in route.merdivenliBolumler) cizgi(listOf(m.first, m.second), Tema.Hata, 5f * density.density, merdivenEfekti)
            }

            // Kampüs konum noktaları
            for (k in locations) {
                val p = ekran(k.koordinat)
                drawCircle(Color.White, 6f * density.density, p)
                drawCircle(Tema.Birincil, 6f * density.density, p, style = Stroke(2f * density.density))
            }

            // Onaylanmış engeller
            val yaziBoya = Paint(Paint.ANTI_ALIAS_FLAG).apply {
                color = android.graphics.Color.WHITE; textAlign = Paint.Align.CENTER
                textSize = 15f * density.density; typeface = android.graphics.Typeface.DEFAULT_BOLD
            }
            for (e in obstacles) {
                val p = ekran(Koordinat(e.enlem, e.boylam))
                val yari = 10f * density.density
                drawRoundRect(Tema.Hata, Offset(p.x - yari, p.y - yari), GeomSize(yari * 2, yari * 2), CornerRadius(4f * density.density))
                drawCircle(Color.White, yari, p, style = Stroke(1.5f * density.density))
                val metinY = p.y - (yaziBoya.ascent() + yaziBoya.descent()) / 2
                drawContext.canvas.nativeCanvas.drawText("!", p.x, metinY, yaziBoya)
            }

            // Rota başlangıç/hedef pinleri
            fun pin(c: Koordinat, harf: String, renk: Color) {
                val p = ekran(c)
                drawCircle(Color.White, 15f * density.density, p)
                drawCircle(renk, 13f * density.density, p)
                val boya = Paint(Paint.ANTI_ALIAS_FLAG).apply {
                    color = android.graphics.Color.WHITE; textAlign = Paint.Align.CENTER
                    textSize = 13f * density.density; typeface = android.graphics.Typeface.DEFAULT_BOLD
                }
                val metinY = p.y - (boya.ascent() + boya.descent()) / 2
                drawContext.canvas.nativeCanvas.drawText(harf, p.x, metinY, boya)
            }
            if (routeStart != null) pin(routeStart.koordinat, "A", Tema.Basari)
            if (routeEnd != null) pin(routeEnd.koordinat, "B", Tema.Birincil)

            // Engel bildiriminde seçilen nokta
            if (selectedObstaclePoint != null) {
                val p = ekran(selectedObstaclePoint)
                val yari = 13f * density.density
                drawRoundRect(Tema.Uyari, Offset(p.x - yari, p.y - yari), GeomSize(yari * 2, yari * 2), CornerRadius(6f * density.density))
                drawRect(Color.White, Offset(p.x - yari, p.y - yari), GeomSize(yari * 2, yari * 2), style = Stroke(2f * density.density))
                val boya = Paint(Paint.ANTI_ALIAS_FLAG).apply {
                    color = android.graphics.Color.WHITE; textAlign = Paint.Align.CENTER
                    textSize = 17f * density.density; typeface = android.graphics.Typeface.DEFAULT_BOLD
                }
                val metinY = p.y - (boya.ascent() + boya.descent()) / 2
                drawContext.canvas.nativeCanvas.drawText("!", p.x, metinY, boya)
            }

            // Odaklanılan konumun etiketi
            val odak = tooltipId?.let { id -> locations.firstOrNull { it.id == id } }
            if (odak != null) {
                val p = ekran(odak.koordinat)
                val boya = Paint(Paint.ANTI_ALIAS_FLAG).apply {
                    color = android.graphics.Color.WHITE; textAlign = Paint.Align.CENTER
                    textSize = 12f * density.density; typeface = android.graphics.Typeface.DEFAULT
                }
                val genislik = boya.measureText(odak.ad) + 20f * density.density
                val x = p.x.coerceIn(genislik / 2, size.width - genislik / 2)
                val y = (p.y - 34f * density.density).coerceAtLeast(38f * density.density)
                drawRoundRect(Color(0xE61E1A2E), Offset(x - genislik / 2, y - 16f * density.density), GeomSize(genislik, 24f * density.density), CornerRadius(6f * density.density))
                drawContext.canvas.nativeCanvas.drawText(odak.ad, x, y, boya)
            }
        }

        if (bant) {
            Box(Modifier.align(Alignment.TopCenter).padding(10.dp).background(Color(0xFFFFF8E6), RoundedCornerShape(8.dp))
                .border(1.dp, Color(0xFFF0D9A8), RoundedCornerShape(8.dp)).padding(horizontal = 12.dp, vertical = 8.dp)) {
                Text("Harita altlığı yüklenemedi; internet bağlantınızı kontrol edin. Rota çizimi yine de çalışır.", color = Color(0xFF6B4100), fontSize = 12.sp)
            }
        }

        seciliEngel?.let { e ->
            Box(Modifier.align(Alignment.TopCenter).padding(10.dp).background(Tema.Kart, RoundedCornerShape(8.dp))
                .border(1.dp, Tema.KenarlikKoyu, RoundedCornerShape(8.dp)).padding(10.dp)) {
                Column {
                    Text("Engel: ${e.engelTuru}", color = Tema.Metin, fontWeight = FontWeight.Bold, fontSize = 13.sp)
                    Text(e.aciklama, color = Tema.Metin, fontSize = 12.sp)
                }
            }
        }

        // Yakınlaştırma kontrolleri
        Column(Modifier.align(Alignment.CenterEnd).padding(10.dp), verticalArrangement = Arrangement.spacedBy(6.dp)) {
            listOf("+" to 0.5f, "−" to -0.5f).forEach { (harf, fark) ->
                Box(
                    Modifier.size(38.dp).clip(RoundedCornerShape(8.dp)).background(Tema.Kart)
                        .border(1.dp, Tema.KenarlikKoyu, RoundedCornerShape(8.dp))
                        .clickable { zoom = (zoom + fark).coerceIn(MIN_ZOOM, MAX_ZOOM) },
                    contentAlignment = Alignment.Center
                ) { Text(harf, color = Tema.Metin, fontSize = 21.sp, fontWeight = FontWeight.Bold) }
            }
        }

        // Açıklama kutusu
        if (!selectionMode) {
            Column(Modifier.align(Alignment.BottomStart).padding(10.dp).background(Tema.Kart, RoundedCornerShape(8.dp))
                .border(1.dp, Tema.Kenarlik, RoundedCornerShape(8.dp)).padding(horizontal = 10.dp, vertical = 8.dp)) {
                LejantSatiri(Tema.Birincil, "Rota (yol ağı)")
                LejantSatiri(Tema.IkincilMetin, "Bina bağlantısı (yaklaşık)", dashed = true)
                LejantSatiri(Tema.Hata, "Merdivenli bölüm", dotted = true)
                Row(verticalAlignment = Alignment.CenterVertically) {
                    Text("!", color = Tema.Hata, fontWeight = FontWeight.Bold, fontSize = 13.sp, modifier = Modifier.width(30.dp))
                    Text("Onaylanmış engel", color = Tema.Metin, fontSize = 11.sp)
                }
            }
        }

        Box(Modifier.align(Alignment.BottomEnd).padding(4.dp).background(Color.White.copy(alpha = 0.85f), RoundedCornerShape(4.dp)).padding(horizontal = 4.dp, vertical = 1.dp)) {
            Text("© OpenStreetMap katkıcıları © CARTO", color = Tema.IkincilMetin, fontSize = 8.sp)
        }
    }
}

@Composable
private fun LejantSatiri(renk: Color, metin: String, dashed: Boolean = false, dotted: Boolean = false) {
    Row(verticalAlignment = Alignment.CenterVertically) {
        Canvas(Modifier.width(30.dp).padding(end = 4.dp).size(width = 26.dp, height = 10.dp)) {
            val efekt = when {
                dotted -> PathEffect.dashPathEffect(floatArrayOf(2f, 5f))
                dashed -> PathEffect.dashPathEffect(floatArrayOf(5f, 5f))
                else -> null
            }
            drawLine(renk, Offset(0f, size.height / 2), Offset(size.width, size.height / 2), strokeWidth = 3.dp.toPx(), pathEffect = efekt)
        }
        Text(metin, color = Tema.Metin, fontSize = 11.sp)
    }
}
