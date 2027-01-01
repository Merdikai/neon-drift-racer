# Arcade Drift & Fishtail Physics Specification

## 1. Philosophy
Arcade racing prioritizes **predictability, joyful momentum, and exaggerated visual feedback** over twitchy tire curves. We decompose horizontal `Rigidbody` velocity into:
- `forwardSpeed = dot(vel, transform.forward)`
- `lateralSpeed = dot(vel, transform.right)`
- `slipAngle = SignedAngle(transform.forward, vel.normalized, Vector3.up)`

## 2. Fishtail Inertia Model
Instead of snapping rotation directly to steering input, we integrate `currentYawRate` toward `targetYawRate` with `yawInertia`:
- Normal grip (`normalLateralGrip ≈ 8.5`) tracks corners cleanly.
- Drift grip (`driftLateralGrip ≈ 1.9`) kicks the tail out smoothly when steering hard at speed.
- Handbrake grip (`handbrakeGrip ≈ 1.15`, `Space` key) initiates dramatic hairpin slides.
- Counter-steer visuals turn the front wheels into the slide (`±32°`) automatically while the rear tires paint skidmarks and emit smoke plumes.

## 3. Nitro Charge Loop
Drifting rewards skillful driving:
- Every second spent drifting above `12°` slip angle fills the **Nitro Tank** (`0 → 100%`).
- Holding **`Left Shift`** burns Nitro for `+35%` top speed, `1.85×` acceleration, exhaust flames, and camera FOV punch.
- Hitting **Boost Pads** gives a free instant Nitro surge.

## 4. Recovery & Guardrails
- Pressing **`R`** smoothly resets the car upright onto the nearest forward track waypoint.
- Outer track corners feature concrete safety walls + red-and-white tire barrier stacks with gentle bounce dampening.
