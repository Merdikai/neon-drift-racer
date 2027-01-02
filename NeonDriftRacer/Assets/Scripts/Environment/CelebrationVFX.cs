using UnityEngine;

/// <summary>
/// Launches vibrant stadium confetti bursts & celebratory flares on lap completion and race victory.
/// </summary>
public class CelebrationVFX : MonoBehaviour
{
    ParticleSystem confetti;

    void Start()
    {
        var unlit = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Sprites/Default");
        var mat = new Material(unlit);
        mat.SetColor("_BaseColor", Color.white);

        var go = new GameObject("ConfettiCannon");
        go.transform.SetParent(transform, false);
        confetti = go.AddComponent<ParticleSystem>();

        var main = confetti.main;
        main.playOnAwake = false;
        main.loop = false;
        main.duration = 2.0f;
        main.startLifetime = 2.6f;
        main.startSpeed = new ParticleSystem.MinMaxCurve(10f, 22f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.28f, 0.55f);
        main.gravityModifier = 0.6f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startColor = new ParticleSystem.MinMaxGradient(Palette.ScoreGold, Palette.CurbRed);

        var em = confetti.emission;
        em.rateOverTime = 0f;
        em.SetBursts(new[] { new ParticleSystem.Burst(0f, 80) });

        var shape = confetti.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 38f;
        go.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);

        var rend = go.GetComponent<ParticleSystemRenderer>();
        if (rend != null) rend.material = mat;
    }

    void OnEnable()
    {
        RaceEvents.OnLapCompleted += OnLap;
        RaceEvents.OnRaceFinished += OnFinish;
    }

    void OnDisable()
    {
        RaceEvents.OnLapCompleted -= OnLap;
        RaceEvents.OnRaceFinished -= OnFinish;
    }

    void OnLap(int lap, float time) => BurstAtPlayer();
    void OnFinish(int rank, float time) => BurstAtPlayer();

    void BurstAtPlayer()
    {
        if (confetti == null) return;
        var player = FindAnyObjectByType<DriftCarController>();
        if (player != null)
            confetti.transform.position = player.transform.position + Vector3.up * 2.5f;
        confetti.Play();
    }
}
