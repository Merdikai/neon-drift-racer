# UI & UX Design — App Store-Grade Polish

## 1. Screen Flow
1. **Start Garage Overlay (`StartMenuUI.cs`)**:
   - Live orbiting stadium camera showcasing the player's car on the grid with cheering stands behind it.
   - Crisp Title badge (`APEX DRIFT GP`), **Livery Color Selector** (4 glossy paints), **Car Tuning Preset** (Street Drift / Pro GT / Nitro Beast), and a bold **PLAY RACE** CTA button (or press `Enter`).
2. **In-Race HUD (`HUDController.cs` + `MinimapPro.cs`)**:
   - Top-Left: Live Race Position (`1st / 4`) + Lap counter (`LAP 1/3`).
   - Top-Center: Starting lights countdown (`3-2-1-GO!`) + animated toast banners (`GREAT DRIFT!`, `LAP 2`, `FINAL LAP!`).
   - Top-Right: Current Lap Timer, Best Lap, and Total Drift Score.
   - Bottom-Left: Live circuit minimap showing player arrow + all 3 colorful AI rivals.
   - Bottom-Right: Bold digital Speedometer, RPM bar, and **Nitro Charge Bar** (`SHIFT`).
   - Center-Right: Animated `DRIFT x2.5 (+1,450)` combo badge during slides.
3. **Pause Menu (`PauseMenuUI.cs`)**: Resume, Restart Race, Toggle Music (`M`).
4. **Podium Results (`FinishPodiumUI.cs`)**: Trophy Medal (`GOLD / SILVER / BRONZE`), Final Position, Total Time, Best Lap, Drift Score, and instant **RACE AGAIN** button.
