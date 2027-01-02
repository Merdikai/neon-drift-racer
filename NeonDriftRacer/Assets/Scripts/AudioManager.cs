using UnityEngine;

/// <summary>
/// Central audio coordinator that attaches all procedural motorsport audio layers:
/// EngineAudio, TireAndImpactAudio, CrowdAudio, FestivalMusic, and CountdownAudio.
/// </summary>
public class AudioManager : MonoBehaviour
{
    public DriftCarController car;
    public AudioSource engineSource;
    public AudioSource driftSource;
    public AudioSource boostSource;
    public AudioSource musicSource;

    void Start()
    {
        if (car == null) car = FindAnyObjectByType<DriftCarController>();

        if (GetComponent<EngineAudio>() == null)
            gameObject.AddComponent<EngineAudio>().car = car;
        if (GetComponent<TireAndImpactAudio>() == null)
            gameObject.AddComponent<TireAndImpactAudio>().car = car;
        if (GetComponent<CrowdAudio>() == null)
            gameObject.AddComponent<CrowdAudio>();
        if (GetComponent<FestivalMusic>() == null)
            gameObject.AddComponent<FestivalMusic>();
        if (GetComponent<CountdownAudio>() == null)
            gameObject.AddComponent<CountdownAudio>();
    }

    public void PlayBoostSound() => RaceEvents.RaiseBoostTriggered();
    public void PlayCheckpointBlip() => RaceEvents.RaiseCheckpointPassed(0);
    public void PlayLapSting() => RaceEvents.RaiseLapCompleted(1, 0f);
}
