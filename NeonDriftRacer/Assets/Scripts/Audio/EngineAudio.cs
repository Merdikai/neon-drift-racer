using UnityEngine;

/// <summary>
/// Multi-harmonic procedural racing engine audio with virtual 5-speed gear pitch scaling.
/// </summary>
public class EngineAudio : MonoBehaviour
{
    public DriftCarController car;
    AudioSource src;

    void Start()
    {
        if (car == null) car = FindAnyObjectByType<DriftCarController>();
        src = gameObject.AddComponent<AudioSource>();
        src.clip = CreateEngineClip(1.5f);
        src.loop = true;
        src.volume = 0.24f;
        src.Play();
    }

    void Update()
    {
        if (src == null || car == null) return;
        float speedNorm = Mathf.Clamp01(Mathf.Abs(car.Speed) / Mathf.Max(1f, car.maxSpeed));
        float gearSaw = (speedNorm * 4.5f) % 1f;
        float pitch = Mathf.Lerp(0.65f, 1.95f, Mathf.Lerp(speedNorm, gearSaw, 0.35f));
        if (car.IsBoosting) pitch += 0.28f;
        src.pitch = Mathf.Lerp(src.pitch, pitch, 9f * Time.deltaTime);
        src.volume = GarageState.MusicMuted ? 0f : Mathf.Lerp(0.10f, 0.28f, speedNorm + 0.1f);
    }

    static AudioClip CreateEngineClip(float duration, int sr = 44100)
    {
        int len = (int)(duration * sr);
        float[] data = new float[len];
        for (int i = 0; i < len; i++)
        {
            float t = (float)i / sr;
            float f = 110f;
            float s1 = 2f * ((t * f) % 1f) - 1f;
            float s2 = Mathf.Sin(2f * Mathf.PI * f * 2f * t);
            float s3 = Mathf.Sin(2f * Mathf.PI * f * 0.5f * t);
            data[i] = (s1 * 0.28f + s2 * 0.18f + s3 * 0.22f) * 0.55f;
        }
        var clip = AudioClip.Create("EngineLoop", len, 1, sr, false);
        clip.SetData(data, 0);
        return clip;
    }
}
