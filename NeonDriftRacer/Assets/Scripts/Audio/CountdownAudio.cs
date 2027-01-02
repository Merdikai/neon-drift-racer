using UnityEngine;

/// <summary>
/// Plays crisp 3-2-1-GO countdown beeps, checkpoint chimes, lap fanfare, and victory chords.
/// </summary>
public class CountdownAudio : MonoBehaviour
{
    AudioSource src;
    int lastTick = -1;

    void Start() => src = gameObject.AddComponent<AudioSource>();

    void OnEnable()
    {
        RaceEvents.OnCountdownTick += OnTick;
        RaceEvents.OnCheckpointPassed += _ => PlayTone(784f, 0.09f, 0.35f);
        RaceEvents.OnLapCompleted += (_, __) => PlaySweep(523f, 1046f, 0.28f, 0.45f);
        RaceEvents.OnBoostTriggered += () => PlaySweep(220f, 880f, 0.35f, 0.35f);
        RaceEvents.OnRaceFinished += (_, __) => PlayFanfare();
    }

    void OnTick(int tick)
    {
        if (tick == lastTick) return;
        lastTick = tick;
        if (tick > 0) PlayTone(440f, 0.14f, 0.42f);
        else PlayTone(880f, 0.32f, 0.50f);
    }

    void PlayTone(float freq, float dur, float vol)
    {
        if (src == null || GarageState.MusicMuted) return;
        int sr = 44100; int len = (int)(sr * dur);
        float[] d = new float[len];
        for (int i = 0; i < len; i++)
            d[i] = Mathf.Sin(2f * Mathf.PI * freq * i / sr) * (1f - (float)i / len) * vol;
        var clip = AudioClip.Create("Tone", len, 1, sr, false);
        clip.SetData(d, 0);
        src.PlayOneShot(clip);
    }

    void PlaySweep(float f0, float f1, float dur, float vol)
    {
        if (src == null || GarageState.MusicMuted) return;
        int sr = 44100; int len = (int)(sr * dur);
        float[] d = new float[len];
        for (int i = 0; i < len; i++)
        {
            float n = (float)i / len;
            d[i] = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(f0, f1, n) * i / sr) * (1f - n) * vol;
        }
        var clip = AudioClip.Create("Sweep", len, 1, sr, false);
        clip.SetData(d, 0);
        src.PlayOneShot(clip);
    }

    void PlayFanfare()
    {
        PlaySweep(523.25f, 1046.5f, 0.65f, 0.5f);
    }
}
