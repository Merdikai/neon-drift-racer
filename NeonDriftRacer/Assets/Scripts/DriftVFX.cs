using UnityEngine;

/// <summary>
/// Realistic Motorsport Drift VFX: rubber tire skidmarks on asphalt,
/// warm sunlit white-gray tire smoke plumes, and glowing boost speed trails.
/// </summary>
public class DriftVFX : MonoBehaviour
{
    public DriftCarController car;
    public TrailRenderer[] skidTrails;
    public TrailRenderer[] boostTrails;
    public ParticleSystem[] tireSmoke;

    void Start()
    {
        if (car == null) car = GetComponent<DriftCarController>();
        if (skidTrails == null || skidTrails.Length == 0)
            BuildDefaultVFX();
    }

    public void BuildDefaultVFX()
    {
        var unlitShader = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Sprites/Default");

        // 1. Dark rubber tire skidmarks on tarmac
        var skidMat = new Material(unlitShader);
        skidMat.SetColor("_BaseColor", new Color(0.06f, 0.06f, 0.08f, 0.72f));
        skidMat.color = new Color(0.06f, 0.06f, 0.08f, 0.72f);

        // 2. Soft sunlit tire smoke
        var smokeMat = new Material(unlitShader);
        smokeMat.SetColor("_BaseColor", new Color(0.95f, 0.93f, 0.88f, 0.42f));
        smokeMat.color = new Color(0.95f, 0.93f, 0.88f, 0.42f);

        // 3. Hot amber-gold nitro trails
        var nitroMat = new Material(unlitShader);
        nitroMat.SetColor("_BaseColor", new Color(1f, 0.6f, 0.12f, 0.85f) * 2.2f);
        nitroMat.color = new Color(1f, 0.6f, 0.12f, 0.85f);

        skidTrails = new TrailRenderer[2];
        tireSmoke = new ParticleSystem[2];
        Vector3[] rearOffsets = { new Vector3(-0.98f, 0.06f, -1.38f), new Vector3(0.98f, 0.06f, -1.38f) };

        for (int i = 0; i < 2; i++)
        {
            var tGO = new GameObject($"SkidTrail_{i}");
            tGO.transform.SetParent(transform, false);
            tGO.transform.localPosition = rearOffsets[i];
            var tr = tGO.AddComponent<TrailRenderer>();
            tr.time = 3.2f;
            tr.startWidth = 0.28f;
            tr.endWidth = 0.20f;
            tr.minVertexDistance = 0.22f;
            tr.material = skidMat;
            tr.emitting = false;
            skidTrails[i] = tr;

            var pGO = new GameObject($"TireSmoke_{i}");
            pGO.transform.SetParent(transform, false);
            pGO.transform.localPosition = rearOffsets[i];
            var ps = pGO.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startLifetime = 0.85f;
            main.startSpeed = 2.8f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.55f, 1.35f);
            main.startColor = new Color(0.94f, 0.92f, 0.88f, 0.35f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.playOnAwake = true;
            var em = ps.emission;
            em.rateOverTime = 42f;
            em.enabled = false;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 26f;
            shape.radius = 0.22f;
            var pRend = pGO.GetComponent<ParticleSystemRenderer>();
            if (pRend != null) pRend.material = smokeMat;
            tireSmoke[i] = ps;
        }

        boostTrails = new TrailRenderer[2];
        Vector3[] tailOffsets = { new Vector3(-0.72f, 0.64f, -2.18f), new Vector3(0.72f, 0.64f, -2.18f) };
        for (int i = 0; i < 2; i++)
        {
            var bGO = new GameObject($"NitroRibbon_{i}");
            bGO.transform.SetParent(transform, false);
            bGO.transform.localPosition = tailOffsets[i];
            var tr = bGO.AddComponent<TrailRenderer>();
            tr.time = 0.45f;
            tr.startWidth = 0.18f;
            tr.endWidth = 0.0f;
            tr.minVertexDistance = 0.18f;
            tr.material = nitroMat;
            tr.emitting = false;
            boostTrails[i] = tr;
        }
    }

    void Update()
    {
        if (car == null) return;
        bool drifting = car.IsDrifting;
        bool boosting = car.IsBoosting;

        if (skidTrails != null)
            foreach (var tr in skidTrails) if (tr != null) tr.emitting = drifting;

        if (tireSmoke != null)
            foreach (var ps in tireSmoke)
            {
                if (ps == null) continue;
                var em = ps.emission;
                em.enabled = drifting;
            }

        if (boostTrails != null)
            foreach (var tr in boostTrails) if (tr != null) tr.emitting = boosting;
    }
}
