# Stadium & URP Rendering Optimization Guide

## 1. Crowd Rendering Budget
Hundreds of cheering spectators must look lively without tanking frame rate:
- **Zero Per-Spectator Shadows**: Spectators have `shadowCastingMode = Off` and no colliders.
- **Shared Material Palette**: Fans reuse a small pool of 8 vibrant jersey materials (coral, gold, turquoise, crimson, royal blue, lime, white, purple) to maximize GPU batching.
- **Batched Procedural Wave**: A single `CheeringCrowd` manager updates spectator bounce and wave offsets in one loop using pre-cached transforms and phase offsets.

## 2. Lighting & Shadows
- Only the **warm golden directional sun** casts soft shadows.
- Stadium floodlight towers use emissive fixtures paired with subtle high-intensity pools near the main straight.
- A single `ReflectionProbe` captures the colorful sunset sky and stadium so metallic car liveries gleam as you drift past grandstands.

## 3. Post-Processing Discipline
- `UniversalAdditionalCameraData.renderPostProcessing = true` with SMAA High anti-aliasing.
- ACES Tonemapping prevents bright reds/golds from clipping into flat white.
- Moderate Bloom (`threshold 1.05`, `intensity 0.55`) makes brake lights, floodlights, LED jumbotrons, and nitro flames shine without washing out the sunny sky.
