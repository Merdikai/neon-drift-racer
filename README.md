<div align="center">

# 🏁 APEX DRIFT GP — Sunset Motorsport Stadium

**A vibrant, App Store-style arcade drift racing game built with Unity 6 (URP) and Blender 5.3.**

![Unity 6](https://img.shields.io/badge/Unity-6000.6.11f1-000000?style=for-the-badge&logo=unity&logoColor=FFD54F)
![URP](https://img.shields.io/badge/Render_Pipeline-URP_3D-E62E2D?style=for-the-badge&logoColor=white)
![Blender](https://img.shields.io/badge/Blender-5.3.0-F5792A?style=for-the-badge&logo=blender&logoColor=white)
![C#](https://img.shields.io/badge/C%23-Gameplay_%26_Audio-1E88E5?style=for-the-badge&logo=csharp&logoColor=white)
![Python](https://img.shields.io/badge/Python-Asset_Pipeline-FFE14D?style=for-the-badge&logo=python&logoColor=black)

<br/>

![Apex Drift GP Sunset Motorsport Stadium](docs/images/stadium_hero.jpg)

</div>

---

## 🎮 Overview

**APEX DRIFT GP** (formerly *Neon Drift Racer*) is a colorful, golden-hour arcade motorsport festival racer set inside a packed stadium circuit. Race against **3 competitive AI rivals** around a 684-meter tarmac track lined with red-and-white FIA curbs, gravel runoff traps, tire barriers, sponsor boards, towering floodlights, animated LED jumbotrons, palm trees, floating hot-air balloons, and **hundreds of cheering spectators**!

---

## ✨ Key Features

- **Packed Sunset Motorsport Stadium & Cheering Crowd** (`StadiumBuilder.cs`, `CheeringCrowd.cs`, `StadiumFloodlights.cs`, `JumbotronScreen.cs`) — 10 multi-tier covered grandstands with VIP skyboxes, colorful bucket seats, animated cheering fans who jump & roar louder on drifts/checkpoints/laps, animated LED jumbotrons, fluttering festival flags, palm trees, hot-air balloons, and confetti cannons (`CelebrationVFX.cs`).
- **Realistic Racing Track & Golden-Hour Atmosphere** (`AtmosphereController.cs`, `ProceduralTextures.cs`, `TrackMeshGenerator.cs`, `TrackSurfaceDetails.cs`) — Weathered racing tarmac with rubber lane wear, FIA red-and-white rumble curbs, warm sand gravel runoff aprons, striped concrete safety walls, red-and-white corner tire stacks, checkered start/finish line, 4-car starting grid, starting lights gantry, sunset skybox, and ACES post-processing.
- **4 Selectable Car Liveries & 3 Tuning Presets** (`GarageState.cs`, `VehicleData.cs`, `CarVisualRig.cs`) — Glossy **Sunset Red**, **Cobalt Pro**, **Solar Gold**, and **Emerald GT** dual-stripe liveries paired with **Street Drift**, **Pro GT**, and **Nitro Beast** handling setups. Working red brake lights, spinning/counter-steering wheels, and dual nitro exhaust flames!
- **Real Fishtailing Drift Physics & Nitro System** (`DriftCarController.cs`, `NitroSystem.cs`, `DriftVFX.cs`) — Angular yaw inertia lets the rear end whip smoothly into corners. Drifting fills your **Nitro Tank**; hold **`Shift`** to blast flames ahead! Rubber tire skidmarks, sunlit smoke plumes, and **`R`** quick track respawn included.
- **Competitive AI Rivals & Live Ranking** (`AIDriverController.cs`, `AIRacerSpawner.cs`, `RacePositionTracker.cs`) — Battle **3 colorful AI cars** on the circuit with corner braking, racing lane variation, and continuous **`1ST / 4`** position tracking.
- **Multi-Layer Procedural Festival Audio** (`EngineAudio.cs`, `TireAndImpactAudio.cs`, `CrowdAudio.cs`, `FestivalMusic.cs`, `CountdownAudio.cs`) — Virtual 5-speed RPM engine, slip-scaled tire screech, wall thuds, **stadium crowd roar swells**, 3-2-1-GO tones, victory fanfare, and upbeat festival music (**`M`** to mute).
- **App Store-Grade Menus, HUD & Live Minimap** (`StartMenuUI.cs`, `PauseMenuUI.cs`, `FinishPodiumUI.cs`, `HUDController.cs`, `MinimapPro.cs`, `DriftScoreManager.cs`) — Live orbiting garage camera, livery/setup picker, Trophy Medal podium screen, live drift combo multiplier (`x1.0–5.0`), Nitro & Speed bars, toast banners, and colored minimap showing all 4 racers.

---

## 🛠️ 3D Asset Previews (Blender 5.3 Pipeline)

Core 3D vehicle & track spline geometry are generated and exported via [`blender/build_assets.py`](blender/build_assets.py):

| Sports Drift Coupe (`NeonDriftCar.fbx`) | 684m Closed Circuit (`NeonTrack.fbx`) |
| :---: | :---: |
| ![Drift Car 3D Render](docs/images/preview_car.png) | ![Track 3D Render](docs/images/preview_track.png) |

---

## 📚 Engineering & Design Docs

- [Art Direction — Sunset Motorsport Stadium](docs/ART_DIRECTION.md)
- [Game Architecture — Decoupled Systems & Folders](docs/GAME_ARCHITECTURE.md)
- [Arcade Drift & Fishtail Physics Specification](docs/PHYSICS_TUNING.md)
- [URP Stadium & Crowd Optimization Guide](docs/STADIUM_OPTIMIZATION.md)
- [Procedural Audio Design](docs/AUDIO_DESIGN.md)
- [UI & UX Flow Guide](docs/UI_AND_UX_GUIDE.md)

---

## 🧰 Tools & Technologies

| Tool / Technology | Version / Package | Role |
| :--- | :--- | :--- |
| **Unity Engine** | `6000.6.11f1` | Core 3D game engine, physics, lighting, and builds |
| **Universal Render Pipeline (URP)** | `17.2.6` | PBR Lit/Unlit shaders, ACES Tonemapping, Bloom, SMAA |
| **Blender** | `5.3.0` | 3D vehicle & track modeling and FBX export |
| **Python (`bpy`, `bmesh`, `mathutils`)** | Embedded in Blender | Automated procedural asset pipeline & waypoint JSON |
| **C# (.NET / Unity)** | `Assembly-CSharp` | Modular gameplay, AI, stadium builder, crowd, VFX, audio & UI |
| **Input System & TextMeshPro** | `com.unity.inputsystem`, `com.unity.ugui` | Responsive dual-mode controls & crisp UI |

---

## 🕹️ Controls

| Key | Action |
| :--- | :--- |
| **`W`** / **`↑`** | Accelerate |
| **`S`** / **`↓`** | Brake / Reverse (lights up brake bar) |
| **`A`** / **`D`** or **`←`** / **`→`** | Steer & Counter-Steer |
| **`Space`** | Handbrake Drift (Fishtail!) |
| **`Shift`** | Fire Nitro Boost |
| **`R`** | Respawn on Track |
| **`M`** | Toggle Audio Mute |
| **`Enter`** | Start Race / Restart |
| **`Esc`** | Pause / Resume |

---

## 🚀 Getting Started

1. Clone the repository:
   ```bash
   git clone https://github.com/Merdikai/neon-drift-racer.git
   ```
2. Open **Unity Hub** (`6000.6.11f1` or newer), click **Add → Add project from disk**, and select `NeonDriftRacer/`.
3. Open `Assets/Scenes/SampleScene.unity` and press **Play (▶️)** — `StadiumGameBootstrap` automatically builds the entire sunlit stadium, cheering fans, AI rivals, audio, and UI!
