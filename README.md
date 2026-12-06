# TapRush Arena — Live Display Touch Arcade Prototype

Prototipe mini-game refleks berbasis **Unity** dan **C#** yang dirancang untuk layar sentuh (*touchscreen*) dan tampilan besar (*live display*) pada acara interaktif, dilengkapi *Object Pooling* untuk performa stabil 60 FPS serta integrasi *real-time leaderboard* via REST API.

## Key Features
- **Object Pooling (`UnityEngine.Pool`):** Mengelola siklus hidup objek target (`TargetOrb` & `TargetSpawner`) tanpa `Instantiate`/`Destroy` berulang untuk mencegah *Garbage Collection (GC) spike* pada sesi panjang.
- **UI Toolkit HUD & Game Over (`ArcadeScreen.uxml` & `ArcadeStyle.uss`):** Antarmuka layar sentuh responsif (`1920x1080`) dengan `picking-mode="Ignore"` agar input sentuh tembus ke objek gameplay di belakang HUD.
- **ScriptableObject Configuration (`GameConfigSO`):** Mengatur durasi ronde, interval *spawn*, poin per sentuhan, kapasitas *pool*, serta *endpoint* API secara terpusat.
- **REST API Leaderboard + Offline Cache (`LeaderboardService`):** Mengirim skor (`POST`) melalui `UnityWebRequest` dan menyimpannya ke *local cache* (`PlayerPrefs`) sebagai *fallback* otomatis saat jaringan terputus.

## Project Structure
    Assets/
    ├── Data/
    │   └── GameConfig.asset
    ├── Prefabs/
    │   └── TargetOrb.prefab
    ├── Scenes/
    │   └── SampleScene.unity
    ├── Scripts/
    │   ├── Core/
    │   │   ├── GameConfigSO.cs
    │   │   └── GameManager.cs
    │   ├── Gameplay/
    │   │   ├── TargetOrb.cs
    │   │   └── TargetSpawner.cs
    │   └── Network/
    │       ├── LeaderboardModels.cs
    │       └── LeaderboardService.cs
    └── UI/
        ├── ArcadePanelSettings.asset
        ├── ArcadeScreen.uxml
        └── ArcadeStyle.uss

## How to Run & Test
1. Buka `Assets/Scenes/SampleScene.unity` di **Unity Editor** (pastikan `Main Camera` memiliki `Physics 2D Raycaster`, ada `EventSystem` di *scene*, serta `ArcadeSystem` memiliki `ArcadePanelSettings`, `ArcadeScreen.uxml`, `GameConfig`, dan `TargetOrb` prefab terpasang).
2. Tekan **Play** untuk memverifikasi:
   - **Gameplay & Object Pooling:** Klik **Mulai Main**, tap target lingkaran yang muncul selama 20 detik, dan pastikan skor bertambah tanpa *frame drop*.
   - **API Sync & Offline Cache:** Pada layar akhir ronde, masukkan nama lalu klik **Kirim ke Leaderboard** dan pastikan status menampilkan **API SYNCED** (saat online) atau **OFFLINE CACHED** (saat offline) dengan Top 5 peringkat terbarui.
