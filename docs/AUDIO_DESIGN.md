# Audio Design — Motorsport Festival Soundscape

## 1. Procedural Multi-Layer Architecture
All audio is synthesized at runtime with zero missing-asset dependencies:
1. **Engine Layer (`EngineAudio.cs`)**: Sawtooth + sub-harmonic waveform with RPM-linked pitch curve across virtual 5-speed gears and subtle throttle modulation.
2. **Tire Screech (`TireAndImpactAudio.cs`)**: Band-limited filtered noise scaled directly by lateral slip angle and speed, plus soft thud impacts on wall contact.
3. **Stadium Crowd (`CrowdAudio.cs`)**: Warm filtered stadium ambience that swells into a loud **roar & cheer burst** on checkpoints, big drift banks, lap completions, and race finish!
4. **Countdown & Fanfare (`CountdownAudio.cs`)**: Crisp race-start tones (`3-2-1-GO!`) and celebratory victory chord arpeggio.
5. **Festival Music (`FestivalMusic.cs`)**: Upbeat major-key arcade synth groove with bass, chord stabs, and pulse kick (toggle anytime with **`M`**).
