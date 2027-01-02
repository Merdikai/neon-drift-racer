using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Energetic upbeat arcade festival groove loop (toggle anytime with M).
/// </summary>
public class FestivalMusic : MonoBehaviour
{
    AudioSource src;

    void Start()
    {
        src = gameObject.AddComponent<AudioSource>();
        src.clip = CreateGrooveClip(4f);
        src.loop = true;
        src.volume = 0.14f;
        src.Play();
    }

    void Update()
    {
        bool toggle = false;
#if ENABLE_INPUT_SYSTEM
        var kb = Keyboard.current;
        if (kb != null && kb.mKey.wasPressedThisFrame) toggle = true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        if (!toggle && Input.GetKeyDown(KeyCode.M)) toggle = true;
#endif
        if (toggle)
        {
            GarageState.MusicMuted = !GarageState.MusicMuted;
            RaceEvents.RaiseToast(GarageState.MusicMuted ? "AUDIO MUTED" : "AUDIO ON", Palette.ScoreGold);
        }

        if (src != null)
            src.volume = GarageState.MusicMuted ? 0f : 0.14f;
    }

    static AudioClip CreateGrooveClip(float duration, int sr = 44100)
    {
        int len = (int)(duration * sr);
        float[] data = new float[len];
        float[] bass = { 110f, 146.83f, 164.81f, 130.81f };
        float beatLen = 0.5f;

        for (int i = 0; i < len; i++)
        {
            float t = (float)i / sr;
            int bar = Mathf.Min((int)(t / 1.0f), bass.Length - 1);
            float bt = (t % beatLen) / beatLen;

            // Punchy kick
            float kick = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(140f, 45f, bt) * t) * Mathf.Exp(-bt * 12f) * 0.45f;
            // Upbeat synth bass
            float bf = bass[bar];
            float bassWave = ((t * bf) % 1f < 0.5f ? 0.2f : -0.2f) * (1f - bt * 0.4f);
            // Shimmering major arpeggio chord
            float arpFreq = bf * ((int)(t * 8f) % 3 == 0 ? 2f : ((int)(t * 8f) % 3 == 1 ? 2.5f : 3f));
            float arp = Mathf.Sin(2f * Mathf.PI * arpFreq * t) * 0.08f;

            data[i] = Mathf.Clamp(kick + bassWave + arp, -0.9f, 0.9f) * 0.5f;
        }
        var clip = AudioClip.Create("FestivalGroove", len, 1, sr, false);
        clip.SetData(data, 0);
        return clip;
    }
}
