package com.fatma.accessMap

import android.os.Bundle
import androidx.activity.ComponentActivity
import androidx.activity.compose.setContent
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.material3.Surface
import androidx.compose.ui.Modifier
import com.fatma.accessMap.ui.AccessMapApp
import com.fatma.accessMap.ui.theme.AccessMapTheme
import com.fatma.accessMap.ui.theme.Tema

class MainActivity : ComponentActivity() {
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        setContent {
            AccessMapTheme {
                Surface(Modifier.fillMaxSize(), color = Tema.ArkaPlan) {
                    AccessMapApp()
                }
            }
        }
    }
}
