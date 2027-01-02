using UnityEngine;

/// <summary>
/// Slip-angle-scaled tire screech loop and soft wall impact thud effects.
/// </summary>
public class TireAndImpactAudio : MonoBehaviour
{
    public DriftCarController car;
    AudioSource screechSrc;
    AudioSource sfxSrc;
    AudioClip impactClip;

    void Start()
    {
        if (car == null) car = FindAnyObjectByType<DriftCarController>();
        screechSrc = gameObject.AddComponent<AudioSource>();
        screechSrc.clip = CreateScreechClip(1f);
        screechSrc.loop = true;
        screechSrc.volume = 0f;
        screechSrc.Play();

        sfxSrc = gameObject.AddComponent<AudioSource>();
        impactClip = CreateImpactClip(0.18f);
    }

    void OnEnable() => RaceEvents.OnWallImpact += PlayImpact;
    void OnDisable() => RaceEvents.OnWallImpact -= PlayImpact;

    void PlayImpact(float intensity)
    {
        if (sfxSrc != null && impactClip != null && !GarageState.MusicMuted)
            sfxSrc.PlayOneShot(impactClip, Mathf.Clamp(intensity, 0.2f, 0.7f));
    }

    void Update()
    {
        if (screechSrc == null || car == null) return;
        float slip = car.IsDrifting ? Mathf.Clamp01(Mathf.Abs(car.DriftAngle) / 26f + 0.25f) : 0f;
        float targetVol = GarageState.MusicMuted ? 0f : slip * 0.22f;
        screechSrc.volume = Mathf.Lerp(screechSrc.volume, targetVol, 12f * Time.deltaTime);
        screechSrc.pitch = 0.85f + slip * 0.35f;
    }

    static AudioClip CreateScreechClip(float duration, int sr = 44100)
    {
        int len = (int)(duration * sr);
        float[] data = new float[len];
        float prev = 0f;
        for (int i = 0; i < len; i++)
        {
            float raw = Random.Range(-1f, 1f);
            prev = prev * 0.6f + raw * 0.4f;
            float squeal = Mathf.Sin(2f * Mathf.PI * 1450f * i / sr) * 0.25f;
            data[i] = (prev * 0.35f + squeal) * 0.5f;
        }
        var clip = AudioClip.Create("TireScreech", len, 1, sr, false);
        clip.SetData(data, 0);
        return clip;
    }

    static AudioClip CreateImpactClip(float duration, int sr = 44100)
    {
        int len = (int)(duration * sr);
        float[] data = new float[len];
        for (int i = 0; i < len; i++)
        {
            float t = (float)i / len;
            data[i] = (Mathf.Sin(2f * Mathf.PI * 95f * i / sr) + Random.Range(-0.4f, 0.4f)) * (1f - t) * 0.6f;
        }
        var clip = AudioClip.Create("WallBump", len, 1, sr, false);
        clip.SetData(data, 0);
        return clip;
    }
}
