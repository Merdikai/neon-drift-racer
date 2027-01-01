# Game Architecture — Neon Drift Racer (Motorsport Stadium Edition)

## 1. Layered Folder Architecture
```text
NeonDriftRacer/Assets/Scripts/
├── Core/           # Event bus, garage state, position ranking, lap validation
├── Data/           # Vehicle tuning presets, track theme data, livery definitions
├── Car/            # Visual rig, nitro system, respawn helper
├── AI/             # Competitive spline AI driver & grid spawner
├── Environment/    # Sky, lighting, procedural PBR textures, stadium, crowd, props
├── Audio/          # RPM engine, tire screech, crowd roar, countdown, music
├── UI/             # Start menu, pause, podium finish, drift score, pro HUD, minimap
├── Bootstrap/      # Single entry-point scene assembler
└── Editor/         # Menu tools and build helpers
```

## 2. Decoupled Communication (`RaceEvents.cs`)
Gameplay systems communicate through static C# event channels instead of holding tight cross-references:
- `OnRaceStateChanged(GameLoop.RunState)` — menus, crowd, music, AI
- `OnCheckpointPassed(int index)` — audio blip, crowd cheer, UI split
- `OnLapCompleted(int lap, float time)` — fanfare, confetti burst, toast banner
- `OnDriftBanked(int points, float multiplier)` — score HUD, crowd cheer intensity
- `OnBoostTriggered()` — nitro flame burst, camera FOV punch, audio sweep
- `OnRaceFinished(int rank, float totalTime)` — podium UI, fireworks, crowd roar

## 3. Data-Driven Vehicle Tuning (`VehicleData.cs`)
Three distinct driving presets selectable from the Start Garage:
- **Street Drift**: Balanced grip and easy controllable fishtails.
- **Pro GT**: Higher top speed, tighter apex bite, crisp transitions.
- **Nitro Beast**: Explosive acceleration, longer nitro tank, aggressive slide angle.

## 4. Race Position Ranking Formula
Every racer (Player + 3 AI rivals) computes a continuous progress score:
`ProgressScore = (CompletedLaps * WaypointCount) + NearestForwardWaypointIndex`
This guarantees fair live ranking (`1st / 4` → `4th / 4`) and prevents lap skipping.
