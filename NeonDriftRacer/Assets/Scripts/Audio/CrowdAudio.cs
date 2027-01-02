using UnityEngine;

/// <summary>
/// Procedural stadium crowd ambience that swells into a loud cheer & roar
/// whenever the player passes checkpoints, banks drifts, completes laps, or finishes!
/// </summary>
public class CrowdAudio : MonoBehaviour
{
    AudioSource src;
    float cheerBoost;

    void Start()
    {
        src = gameObject.AddComponent<AudioSource>();
        src.clip = CreateCrowdClip(3f);
        src.loop = true;
        src.volume = 0.08f;
        src.Play();
    }

    void OnEnable()
    {
        RaceEvents.OnCheckpointPassed += _ => cheerBoost = Mathf.Max(cheerBoost, 0.25f);
        RaceEvents.OnDriftBanked += (_, __) => cheerBoost = Mathf.Max(cheerBoost, 0.22f);
        RaceEvents.OnLapCompleted += (_, __) => cheerBoost = Mathf.Max(cheerBoost, 0.42f);
        RaceEvents.OnRaceFinished += (_, __) => cheerBoost = Mathf.Max(cheerBoost, 0.55f);
    }

    void OnDisable() { }

    void Update()
    {
        if (src == null) return;
        cheerBoost = Mathf.Lerp(cheerBoost, 0f, Time.deltaTime * 0.65f);
        float targetVol = GarageState.MusicMuted ? 0f : (0.07f + cheerBoost);
        src.volume = Mathf.Lerp(src.volume, targetVol, 5f * Time.deltaTime);
        src.pitch = 0.92f + cheerBoost * 0.25f;
    }

    static AudioClip CreateCrowdClip(float duration, int sr = 44100)
    {
        int len = (int)(duration * sr);
        float[] data = new float[len];
        float lp1 = 0f, lp2 = 0f;
        for (int i = 0; i < len; i++)
        {
            float n = Random.Range(-1f, 1f);
            lp1 = lp1 * 0.88f + n * 0.12f;
            lp2 = lp2 * 0.72f + lp1 * 0.28f;
            float swell = 0.75f + 0.25f * Mathf.Sin(2f * Mathf.PI * 0.65f * i / sr);
            data[i] = lp2 * swell * 1.4f;
        }
        var clip = AudioClip.Create("StadiumCrowd", len, 1, sr, false);
        clip.SetData(data, 0);
        return clip;
    }
}
