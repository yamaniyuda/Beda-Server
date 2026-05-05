# Dokumentasi: Batu Gelinding

## Daftar Isi
1. [Gambaran Umum](#gambaran-umum)
2. [Arsitektur Scene](#arsitektur-scene)
3. [Struktur Folder](#struktur-folder)
4. [Penjelasan Setiap Script](#penjelasan-setiap-script)
5. [Cara Setup Pertama Kali](#cara-setup-pertama-kali)
6. [Cara Menambah Level Baru](#cara-menambah-level-baru)
7. [Sistem Input](#sistem-input)
8. [Alur Data Antar Script](#alur-data-antar-script)
9. [Troubleshooting](#troubleshooting)

---

## Gambaran Umum

**Batu Gelinding** adalah game mobile (Android) di mana pemain menggelindingkan bola untuk mengumpulkan objek di terrain. Game ini mendukung dua mode kontrol:
- **Gyro** — miringkan HP (portrait)
- **Joystick** — dual joystick di layar (landscape)

---

## Arsitektur Scene

```
Build Index │ Nama File              │ Isi
───────────┼────────────────────────┼──────────────────────────────────────
    0      │ Assets/Scenes/MainMenu │ Layar judul, pilih level, pengaturan
    1      │ Assets/Scenes/Level1   │ Level 1 (game world + UI in-game)
    2      │ Assets/Scenes/Level2   │ Level 2 (game world + UI in-game)
    3      │ Assets/Scenes/Level3   │ Level 3 (game world + UI in-game)
```

### Kenapa dipisah per scene?

**Scene 0 (MainMenu)** tidak memuat terrain, player, atau aset game sama sekali.
Ini artinya:
- Loading awal cepat (tidak perlu load semua game world)
- Menu mudah didesain tanpa gangguan GameObject game
- Mengganti isi level cukup buka scene levelnya saja

**Scene 1-3 (Level)** berisi:
- Semua GameObject game (Player, Terrain, Camera, dll.)
- Canvas UI in-game (HUD, Pause, Joystick, Win screen)
- `GameUIManager` dan `LevelManager`

### Cara pindah antar scene

```
MainMenu → Level1 : MenuManager.LoadLevel1()  → SceneManager.LoadScene(1)
Level1   → MainMenu: GameUIManager.BackToMenu() → SceneManager.LoadScene(0)
Level1   → Level1   : GameUIManager.RestartLevel() → SceneManager.LoadScene(1)
```

---

## Struktur Folder

```
Assets/
├── Script/                  ← SEMUA script game ada di sini
│   ├── CameraFollow.cs      ← Kamera ikut player
│   ├── CollectiblePoint.cs  ← Objek yang bisa dikumpulkan
│   ├── DistanceCuller.cs    ← Matikan renderer yang jauh (optimasi)
│   ├── Follower.cs          ← NPC yang mengikuti player
│   ├── GameSettings.cs      ← Data global (mode input, dll.)
│   ├── GameUIManager.cs     ← UI in-game (HUD, Pause, Win, Joystick)
│   ├── LevelManager.cs      ← Spawn collectible, deteksi menang
│   ├── MenuManager.cs       ← UI menu utama (Scene 0 saja)
│   ├── MobileOptimizer.cs   ← Optimasi performa HP
│   ├── PlayerMovement.cs    ← Kontrol gerak bola player
│   └── Spawner.cs           ← Spawn test object
│
├── Editor/
│   ├── GameSceneSetup.cs    ← Script untuk membuat semua scene otomatis
│   └── SetAppIcon.cs        ← Set icon aplikasi Android
│
├── Scenes/                  ← File scene (dibuat oleh GameSceneSetup)
│   ├── MainMenu.unity
│   ├── Level1.unity
│   ├── Level2.unity
│   └── Level3.unity
│
├── DOKUMENTASI.md           ← File ini
└── BOKI/, PolyOne/, ...     ← Asset pihak ketiga (jangan diubah)
```

---

## Penjelasan Setiap Script

### `GameSettings.cs` — Data Global
Script **static** (tidak perlu di-attach ke GameObject). Menyimpan data yang diakses semua script.

```
GameSettings.Mode          → InputMode.Gyro atau InputMode.Joystick
GameSettings.JoystickInput → Vector2 arah joystick kiri (gerak)
GameSettings.CameraInput   → Vector2 arah joystick kanan (kamera)
GameSettings.JumpPressed   → bool, true saat tombol jump ditekan
GameSettings.Save()        → simpan ke PlayerPrefs
GameSettings.Load()        → load dari PlayerPrefs
```

**Tidak perlu diubah** kecuali menambah pengaturan baru.

---

### `MenuManager.cs` — UI Menu Utama (Scene 0)
Di-attach ke GameObject di Scene MainMenu. Mengatur tampilan panel menu.

**Panel yang dikelola:**
```
PanelMainMenu    → tampil saat buka game
PanelLevelSelect → tampil saat klik MAIN
PanelSettings    → tampil saat klik PENGATURAN
```

**Method penting (dipanggil oleh tombol di Inspector):**
```
ShowMainMenu()         → tampilkan menu utama
ShowLevelSelect()      → tampilkan pilih level
ShowSettingsFromMenu() → buka pengaturan
GoBackFromSettings()   → kembali dari pengaturan
LoadLevel1()           → muat Scene 1
LoadLevel2()           → muat Scene 2
LoadLevel3()           → muat Scene 3
OnSelectGyro()         → set mode Gyro
OnSelectJoystick()     → set mode Joystick
```

---

### `GameUIManager.cs` — UI In-Game (Scene 1/2/3)
Di-attach ke GameObject di setiap Level scene. Singleton — bisa diakses dari script lain via `GameUIManager.Instance`.

**Panel yang dikelola:**
```
PanelHUD      → counter kumpulkan + tombol pause
PanelPause    → menu saat di-pause
PanelSettings → pengaturan (bisa dibuka dari pause)
PanelJoystick → dual joystick + tombol jump (mode joystick saja)
PanelWin      → tampil saat level selesai
```

**Method untuk LevelManager:**
```csharp
GameUIManager.Instance.UpdateCounter(collected, required);
// Panggil setiap kali player mengumpulkan 1 item

GameUIManager.Instance.ShowWin();
// Panggil saat player sudah cukup mengumpulkan
```

**Method tombol (dipanggil dari Inspector):**
```
PauseGame()            → pause & tampilkan PanelPause
ResumeGame()           → lanjut main
RestartLevel()         → restart scene saat ini
BackToMenu()           → kembali ke Scene 0
ShowSettingsFromPause()→ buka pengaturan dari pause
GoBackFromSettings()   → kembali ke pause
OnSelectGyro()         → ganti ke mode Gyro
OnSelectJoystick()     → ganti ke mode Joystick
OnJumpPressed()        → set GameSettings.JumpPressed = true
```

---

### `LevelManager.cs` — Manajemen Level
Di-attach ke satu GameObject kosong di setiap Level scene.

**Inspector:**
```
Total Spawn  → jumlah total collectible yang di-spawn (default: 10)
             → pemain harus kumpulkan SETENGAHNYA untuk menang
```

**Cara kerja:**
1. `Start()` → spawn collectible secara acak di atas terrain
2. `OnCollect()` → dipanggil oleh `CollectiblePoint` saat disentuh player
3. Jika `collected >= required` → panggil `GameUIManager.Instance.ShowWin()`

**Spawn system:**
- Raycast dari atas (y=300) ke bawah untuk cari permukaan terrain
- Hanya spawn di permukaan datar (normal.y >= 0.7)
- Margin 10% dari tepi terrain agar tidak spawn di pinggir

---

### `PlayerMovement.cs` — Gerak Player
Di-attach ke GameObject bola player. Butuh Collider dan Rigidbody.

**Inspector:**
```
Move Speed  → kecepatan gerak (default: 5)
Sensitivity → sensitivitas gyro (default: 3)
Dead Zone   → minimum tilt sebelum bergerak (default: 0.08)
Fall Threshold → posisi Y jatuh = game over (default: -5)
```

**Input:**
```
Editor/PC   → WASD atau Arrow Keys
Android     → Gyro (miring HP)
```

---

### `CameraFollow.cs` — Kamera Mengikuti Player
Di-attach ke Camera GameObject.

**Inspector:**
```
Target          → Transform bola player
Distance        → jarak kamera dari player (default: 8)
Height          → ketinggian kamera (default: 5)
Horizontal Smooth → kelancaran gerak horizontal (default: 0.15)
Vertical Smooth → stabilizer vertikal (default: 0.6, makin besar makin stabil)
Rotation Speed  → kecepatan putar kamera (default: 3)
Far Clip Plane  → jarak render maksimal (default: 150, untuk optimasi)
```

**Perilaku:**
- Mode Gyro: kamera otomatis mengikuti arah gerak player
- Mode Joystick: kamera dikontrol joystick kanan

---

### `CollectiblePoint.cs` — Objek Koleksi
Di-attach otomatis oleh `LevelManager` ke setiap sphere yang di-spawn. Tidak perlu setup manual.

**Perilaku:**
- Berputar dan pulse (naik-turun)
- Saat disentuh player: memanggil `LevelManager.OnCollect()` lalu menghapus dirinya

---

### `Follower.cs` — NPC Pengikut
Di-attach ke NPC yang bisa mengikuti player.

**Inspector:**
```
Follow Speed   → kecepatan mengejar
Stop Distance  → jarak berhenti dari target
```

**Cara kerja:**
- Saat player menyentuh Follower → `PlayerMovement` memanggil `StartFollowing()`
- NPC mengikuti ekor player (atau follower terakhir)

---

### `DistanceCuller.cs` — Optimasi Performa
Di-attach ke satu GameObject kosong. Mematikan Renderer objek yang jauh dari player secara otomatis.

**Inspector:**
```
Player      → Transform bola player
Cull Dist   → jarak maksimal sebelum renderer dimatikan (default: 100)
```

---

### `MobileOptimizer.cs` — Optimasi HP
Di-attach ke satu GameObject kosong. Otomatis mengatur kualitas grafis untuk HP.

**Inspector:**
```
Target FPS    → target frame rate (default: 30)
Shadow Quality→ kualitas bayangan (0=off, 1=low, 2=medium)
```

---

### `GameSceneSetup.cs` — Editor Utility
**Bukan script game** — hanya berjalan di Unity Editor. Membuat semua scene otomatis.

**Cara pakai:**
```
Unity Editor → menu Tools → Batu Gelinding → Buat Semua Scene
```

---

## Cara Setup Pertama Kali

### Langkah 1 — Buat Semua Scene
Buka Unity Editor, lalu:
```
Menu bar → Tools → Batu Gelinding → Buat Semua Scene
```
Ini akan membuat 4 scene di `Assets/Scenes/` dan menambahkannya ke Build Settings secara otomatis.

### Langkah 2 — Isi Level1 dengan Game World
Setelah scene dibuat, buka `Level1`:
```
Project window → Assets/Scenes/Level1.unity → double click
```

Kemudian pindahkan semua GameObject game dari scene lama ke Level1:
- Player (bola)
- Terrain
- Camera (dengan CameraFollow script)
- Lighting
- MobileOptimizer (satu empty GameObject)
- DistanceCuller (satu empty GameObject)
- LevelManager (satu empty GameObject)

### Langkah 3 — Setup LevelManager di Level1
Di Hierarchy, cari `LevelManager` lalu di Inspector:
```
Total Spawn → set jumlah collectible (misal: 20)
```

### Langkah 4 — Setup CameraFollow
Pastikan Camera punya script `CameraFollow` dengan field `Target` diisi Transform bola player.

### Langkah 5 — Test
Klik Play di Scene Level1. Game langsung mulai (skip menu). Untuk test lengkap dengan menu, play di Scene MainMenu.

---

## Cara Menambah Level Baru

### Contoh: Menambah Level 4

**1. Buat scene baru:**
```
File → New Scene → Save As → Assets/Scenes/Level4.unity
```

**2. Tambahkan ke Build Settings:**
```
File → Build Settings → Add Open Scenes
```
Pastikan urutannya: MainMenu=0, Level1=1, Level2=2, Level3=3, Level4=4

**3. Tambahkan Canvas UI ke Level4:**
Bisa duplicate Hierarchy dari Level1 (salin semua UI canvas + GameUIManager).

**4. Tambahkan tombol di Menu:**
Buka `MenuManager.cs`, tambahkan:
```csharp
public void LoadLevel4() => SceneManager.LoadScene(4);
```

Lalu buka Scene MainMenu, tambahkan tombol baru di `PanelLevelSelect` dan hubungkan ke `MenuManager.LoadLevel4()`.

---

## Sistem Input

### Alur Input Gyro (portrait)
```
HP dimiringkan
    ↓
Input.acceleration (Android)
    ↓
PlayerMovement.GetInput() → Vector3 arah gerak
    ↓
transform.Translate()
```

Lompat dengan ketuk layar sekali → `MenuManager`/`GameUIManager` mendeteksi tap pendek → `GameSettings.JumpPressed = true` → `PlayerMovement` baca dan execute jump.

### Alur Input Joystick (landscape)
```
Sentuh layar kiri
    ↓
GameUIManager.HandleTouchDual()
    ↓
GameSettings.JoystickInput = Vector2 arah
    ↓
PlayerMovement.GetInput() baca JoystickInput

Sentuh layar kanan
    ↓
GameSettings.CameraInput = Vector2 arah
    ↓
CameraFollow.LateUpdate() baca CameraInput → putar kamera
```

### Di Editor/PC
```
WASD / Arrow Keys → PlayerMovement (via Input.GetAxis)
Mouse drag kiri   → Simulasi joystick kiri
Mouse drag kanan  → Simulasi joystick kanan
```

---

## Alur Data Antar Script

```
┌─────────────────────────────────────────────────────┐
│                   SCENE 0 (MainMenu)                │
│                                                     │
│  MenuManager ──────────────────────────────────┐   │
│    │ ShowMainMenu / ShowLevelSelect             │   │
│    │ LoadLevel1() → SceneManager.LoadScene(1)  │   │
│    └── GameSettings (Mode, Save, Load)         │   │
└─────────────────────────────────────────────────────┘
                          ↓ LoadScene(1)
┌─────────────────────────────────────────────────────┐
│                  SCENE 1 (Level1)                   │
│                                                     │
│  GameUIManager.Instance                             │
│    ├── UpdateCounter() ←── LevelManager.OnCollect() │
│    ├── ShowWin()       ←── LevelManager (saat menang)│
│    └── Joystick input ──→ GameSettings.JoystickInput │
│                                    ↓               │
│  PlayerMovement ←── GameSettings.JoystickInput      │
│                 ←── Input.acceleration (Gyro)       │
│                                                     │
│  CameraFollow ←── GameSettings.CameraInput          │
│               ←── player.transform.position         │
│                                                     │
│  LevelManager                                       │
│    ├── Spawn collectibles di atas Terrain           │
│    └── OnCollect() → GameUIManager.UpdateCounter()  │
│                    → GameUIManager.ShowWin()        │
│                                                     │
│  CollectiblePoint                                   │
│    └── OnTriggerEnter → LevelManager.OnCollect()   │
└─────────────────────────────────────────────────────┘
```

---

## Troubleshooting

### Kursor hilang saat Play Mode di Editor
Sudah diperbaiki. `ThirdPersonCam.cs` sebelumnya mengunci kursor tanpa kondisi. Sekarang cursor hanya dikunci di build Android, tidak di editor.

### Error "GameUIManager.Instance is null"
`LevelManager` memanggil `GameUIManager.Instance` tetapi script belum ada di scene. Pastikan ada GameObject dengan script `GameUIManager` di Level scene.

### Collectible tidak muncul
- Pastikan ada **Terrain** aktif di scene, atau fallback -100 hingga +100 dipakai
- Cek `Total Spawn` di `LevelManager` > 0
- Pastikan terrain punya Terrain Collider

### Tombol tidak berfungsi di scene yang dibuat manual
Pastikan ada **EventSystem** di Hierarchy. Script `GameSceneSetup` membuatnya otomatis. Jika buat scene manual: klik kanan Hierarchy → UI → Event System.

### Build Settings tidak urut
```
File → Build Settings
```
Urutan yang benar: MainMenu (0), Level1 (1), Level2 (2), Level3 (3).

### Joystick tidak muncul di Play Mode
Joystick hanya aktif di mode Joystick. Cek di Settings (mode kontrol). Di editor, joystick simulasi menggunakan klik mouse kiri.

### Game langsung Game Over saat mulai
Cek nilai `Fall Threshold` di `PlayerMovement`. Default -5. Jika terrain punya posisi Y negatif, naikkan nilai ini (misal: -20).

---

*Dokumentasi ini dibuat otomatis. Terakhir diperbarui: Mei 2026.*
