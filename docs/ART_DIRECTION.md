# Art Direction — Sunset Motorsport Stadium

## 1. Style Statement
**Vibrant golden-hour arcade motorsport festival**: glossy metallic sports coupes battling on rain-kissed charcoal tarmac inside a packed, sun-drenched stadium surrounded by colorful cheering fans, fluttering festival banners, red-and-white FIA curbs, LED jumbotrons, and swaying palm trees under a warm apricot-to-twilight-blue sunset sky.

## 2. Core Color Palette (`Palette.cs`)
| Role | Name | Hex | Notes |
| :--- | :--- | :--- | :--- |
| Road Surface | Racing Tarmac | `#2B2E36` | Realistic weathered asphalt with rubber lane wear |
| Curbs (A/B) | FIA Red / Crisp White | `#E62E2D` / `#F5F6F8` | Alternating apex rumble strips |
| Stadium Turf | Festival Emerald | `#2E7D32` | Lush sunlit infield grass |
| Runoff Gravel | Warm Sand | `#C8B28A` | Corner escape traps outside curbs |
| Barriers | Clean Concrete / Guardrail | `#D8DCE2` | Crisp sunlit safety walls with sponsor wraps |
| Sky Zenith | Twilight Azure | `#1A3C7A` | Deep sunset upper sky |
| Sky Horizon | Golden Apricot | `#FF9A44` | Warm glowing horizon band |
| Sun Accent | Festival Gold | `#FFD54F` | Floodlights, trophies, start/finish highlights |
| Banner Accent | Electric Teal | `#00C2B8` | Secondary sponsor & HUD accent |
| Banner Pop | Coral Flame | `#FF5722` | Festival energy, boost pads & brake accents |

## 3. Vehicle Liveries
1. **Sunset Pearl Red** (`#E53935` + `#FFFFFF` racing stripe + gold alloys)
2. **Electric Cobalt** (`#1E88E5` + `#FFD54F` racing stripe + silver alloys)
3. **Solar Gold** (`#FFB300` + `#212121` carbon stripe + bronze alloys)
4. **Emerald Viper** (`#00A86B` + `#FFFFFF` racing stripe + gunmetal alloys)

## 4. Mood & Lighting Story
- **Key Light**: Warm golden sun (`#FFD7A8`, intensity `1.35`, elevation `24°`) casting long dramatic shadows across grandstands and track curbs.
- **Ambient Fill**: Trilight gradient (sky cool blue `#5B88C4`, equator warm peach `#D9936C`, ground deep turf `#2A3B28`) so shadow sides stay vibrant and alive.
- **Post-Processing**: ACES Tonemapping, restrained HDR Bloom (`threshold 1.05`, `intensity 0.55`), crisp Color Adjustments (`contrast +12`, `saturation +14`), subtle Vignette (`0.18`).
