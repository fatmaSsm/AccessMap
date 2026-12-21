package com.fatma.accessMap.ui

import androidx.compose.foundation.BorderStroke
import androidx.compose.foundation.background
import androidx.compose.foundation.border
import androidx.compose.foundation.clickable
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.size
import androidx.compose.foundation.layout.width
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.text.KeyboardOptions
import androidx.compose.material3.AlertDialog
import androidx.compose.material3.Button
import androidx.compose.material3.ButtonDefaults
import androidx.compose.material3.Checkbox
import androidx.compose.material3.CheckboxDefaults
import androidx.compose.material3.DropdownMenu
import androidx.compose.material3.DropdownMenuItem
import androidx.compose.material3.HorizontalDivider
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.OutlinedButton
import androidx.compose.material3.OutlinedTextField
import androidx.compose.material3.OutlinedTextFieldDefaults
import androidx.compose.material3.Surface
import androidx.compose.material3.Text
import androidx.compose.material3.TextButton
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.remember
import androidx.compose.runtime.setValue
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.input.KeyboardType
import androidx.compose.ui.text.input.PasswordVisualTransformation
import androidx.compose.ui.text.input.VisualTransformation
import androidx.compose.ui.unit.Dp
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.fatma.accessMap.ui.theme.Tema

enum class MesajTuru { Bilgi, Basari, Uyari, Hata }

fun mesajRengi(tur: MesajTuru): Color = when (tur) {
    MesajTuru.Basari -> Tema.Basari
    MesajTuru.Uyari -> Tema.Uyari
    MesajTuru.Hata -> Tema.Hata
    MesajTuru.Bilgi -> Tema.IkincilMetin
}

fun mesajSembolu(tur: MesajTuru): String = when (tur) {
    MesajTuru.Basari -> "✓ "
    MesajTuru.Uyari, MesajTuru.Hata -> "⚠ "
    MesajTuru.Bilgi -> "ℹ "
}

@Composable
fun AppCard(
    modifier: Modifier = Modifier,
    padding: Dp = 16.dp,
    borderColor: Color = Tema.Kenarlik,
    background: Color = Tema.Kart,
    content: @Composable () -> Unit
) {
    Surface(
        modifier = modifier,
        shape = RoundedCornerShape(12.dp),
        color = background,
        border = BorderStroke(1.dp, borderColor),
        shadowElevation = 0.dp
    ) {
        Box(Modifier.padding(padding)) { content() }
    }
}

@Composable
fun PrimaryButton(text: String, onClick: () -> Unit, modifier: Modifier = Modifier, enabled: Boolean = true) {
    Button(
        onClick = onClick, enabled = enabled, modifier = modifier.height(46.dp),
        shape = RoundedCornerShape(8.dp),
        colors = ButtonDefaults.buttonColors(
            containerColor = Tema.Birincil, contentColor = Color.White,
            disabledContainerColor = Tema.PasifArkaPlan, disabledContentColor = Tema.PasifMetin
        )
    ) { Text(text, fontWeight = FontWeight.SemiBold, fontSize = 14.sp) }
}

@Composable
fun SecondaryButton(text: String, onClick: () -> Unit, modifier: Modifier = Modifier, enabled: Boolean = true) {
    OutlinedButton(
        onClick = onClick, enabled = enabled, modifier = modifier.height(46.dp),
        shape = RoundedCornerShape(8.dp),
        border = BorderStroke(1.dp, if (enabled) Tema.KenarlikKoyu else Tema.Kenarlik),
        colors = ButtonDefaults.outlinedButtonColors(
            containerColor = Color.Transparent, contentColor = Tema.Metin,
            disabledContentColor = Tema.PasifMetin
        )
    ) { Text(text, fontWeight = FontWeight.SemiBold, fontSize = 14.sp) }
}

@Composable
fun DangerButton(text: String, onClick: () -> Unit, modifier: Modifier = Modifier, enabled: Boolean = true) {
    OutlinedButton(
        onClick = onClick, enabled = enabled, modifier = modifier.height(46.dp),
        shape = RoundedCornerShape(8.dp),
        border = BorderStroke(1.dp, if (enabled) Tema.Hata else Tema.Kenarlik),
        colors = ButtonDefaults.outlinedButtonColors(
            containerColor = Color.Transparent, contentColor = Tema.Hata,
            disabledContentColor = Tema.PasifMetin
        )
    ) { Text(text, fontWeight = FontWeight.SemiBold, fontSize = 14.sp) }
}

@Composable
fun LinkButton(text: String, onClick: () -> Unit, modifier: Modifier = Modifier) {
    TextButton(onClick = onClick, modifier = modifier) {
        Text(text, color = Tema.Birincil, fontWeight = FontWeight.SemiBold)
    }
}

@Composable
fun FieldLabel(text: String) {
    Text(text, color = Tema.Metin, fontSize = 13.sp, fontWeight = FontWeight.Medium, modifier = Modifier.padding(bottom = 5.dp))
}

@Composable
fun AppTextField(
    value: String, onValueChange: (String) -> Unit, modifier: Modifier = Modifier,
    placeholder: String = "", label: String? = null, isPassword: Boolean = false,
    keyboardType: KeyboardType = KeyboardType.Text, singleLine: Boolean = true,
    enabled: Boolean = true, maxLength: Int = Int.MAX_VALUE
) {
    Column(modifier) {
        if (label != null) FieldLabel(label)
        OutlinedTextField(
            value = value, onValueChange = { if (it.length <= maxLength) onValueChange(it) },
            modifier = Modifier.fillMaxWidth(), enabled = enabled, singleLine = singleLine,
            placeholder = { if (placeholder.isNotEmpty()) Text(placeholder, color = Tema.PasifMetin) },
            visualTransformation = if (isPassword) PasswordVisualTransformation() else VisualTransformation.None,
            keyboardOptions = KeyboardOptions(keyboardType = keyboardType),
            shape = RoundedCornerShape(6.dp),
            colors = OutlinedTextFieldDefaults.colors(
                focusedBorderColor = Tema.Birincil, unfocusedBorderColor = Tema.KenarlikKoyu,
                disabledBorderColor = Tema.Kenarlik, focusedContainerColor = Color(0xFFFAF8FF),
                unfocusedContainerColor = Tema.Kart, disabledContainerColor = Tema.PasifArkaPlan,
                focusedTextColor = Tema.Metin, unfocusedTextColor = Tema.Metin, cursorColor = Tema.Birincil
            )
        )
    }
}

@Composable
fun <T> DropdownField(
    label: String?, selected: T?, options: List<T>, optionLabel: (T) -> String,
    onSelect: (T) -> Unit, modifier: Modifier = Modifier, placeholder: String = "Seçin"
) {
    var acik by remember { mutableStateOf(false) }
    Column(modifier) {
        if (label != null) FieldLabel(label)
        Box {
            Surface(
                modifier = Modifier.fillMaxWidth().height(54.dp).clickable { acik = true },
                shape = RoundedCornerShape(6.dp), color = Tema.Kart,
                border = BorderStroke(1.dp, if (acik) Tema.Birincil else Tema.KenarlikKoyu)
            ) {
                Row(Modifier.padding(horizontal = 14.dp), verticalAlignment = Alignment.CenterVertically) {
                    Text(
                        selected?.let(optionLabel) ?: placeholder,
                        color = if (selected == null) Tema.PasifMetin else Tema.Metin,
                        modifier = Modifier.weight(1f), maxLines = 1
                    )
                    Text("▾", color = Tema.IkincilMetin, fontSize = 16.sp)
                }
            }
            DropdownMenu(expanded = acik, onDismissRequest = { acik = false }, containerColor = Tema.Kart) {
                options.forEach { secenek ->
                    DropdownMenuItem(
                        text = { Text(optionLabel(secenek), color = Tema.Metin) },
                        onClick = { onSelect(secenek); acik = false }
                    )
                }
            }
        }
    }
}

@Composable
fun CheckRow(text: String, checked: Boolean, onCheckedChange: (Boolean) -> Unit, enabled: Boolean = true, modifier: Modifier = Modifier) {
    Row(
        modifier = modifier.fillMaxWidth().clickable(enabled = enabled) { onCheckedChange(!checked) }.padding(vertical = 2.dp),
        verticalAlignment = Alignment.CenterVertically
    ) {
        Checkbox(
            checked = checked, onCheckedChange = onCheckedChange, enabled = enabled,
            colors = CheckboxDefaults.colors(
                checkedColor = Tema.Birincil, uncheckedColor = Tema.KenarlikKoyu,
                disabledCheckedColor = Tema.PasifMetin, disabledUncheckedColor = Tema.Kenarlik
            )
        )
        Text(text, color = if (enabled) Tema.Metin else Tema.PasifMetin, fontSize = 14.sp)
    }
}

@Composable
fun StatusLine(text: String, tur: MesajTuru, modifier: Modifier = Modifier) {
    if (text.isEmpty()) return
    Text(mesajSembolu(tur) + text, color = mesajRengi(tur), fontSize = 13.sp, lineHeight = 19.sp, modifier = modifier)
}

@Composable
fun InfoDialog(title: String, message: String, onDismiss: () -> Unit) {
    AlertDialog(
        onDismissRequest = onDismiss, containerColor = Tema.Kart,
        title = { Text("AccessMap – $title", fontWeight = FontWeight.SemiBold, color = Tema.Metin) },
        text = { Text(message, color = Tema.Metin) },
        confirmButton = { TextButton(onClick = onDismiss) { Text("Tamam", color = Tema.Birincil, fontWeight = FontWeight.SemiBold) } }
    )
}

@Composable
fun ConfirmDialog(title: String, message: String, onConfirm: () -> Unit, onDismiss: () -> Unit, confirmText: String = "Evet", danger: Boolean = false) {
    AlertDialog(
        onDismissRequest = onDismiss, containerColor = Tema.Kart,
        title = { Text("AccessMap – $title", fontWeight = FontWeight.SemiBold, color = Tema.Metin) },
        text = { Text(message, color = Tema.Metin) },
        confirmButton = {
            TextButton(onClick = { onConfirm(); onDismiss() }) {
                Text(confirmText, color = if (danger) Tema.Hata else Tema.Birincil, fontWeight = FontWeight.SemiBold)
            }
        },
        dismissButton = { TextButton(onClick = onDismiss) { Text("Vazgeç", color = Tema.IkincilMetin) } }
    )
}

@Composable
fun SectionHeader(title: String, subtitle: String? = null) {
    Column {
        Text(title, style = MaterialTheme.typography.titleLarge, color = Tema.Metin)
        if (subtitle != null) Text(subtitle, color = Tema.IkincilMetin, fontSize = 14.sp, modifier = Modifier.padding(top = 4.dp))
    }
}

@Composable
fun ThinDivider(modifier: Modifier = Modifier) {
    HorizontalDivider(modifier, thickness = 1.dp, color = Tema.Kenarlik)
}
