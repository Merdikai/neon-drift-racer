using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Populates the stadium grandstands with hundreds of colorful animated spectators
/// who bounce, wave, and jump higher whenever the crowd cheers (checkpoints, big drifts, laps, finish).
/// Uses shared materials and disables shadow casting for high FPS.
/// </summary>
public class CheeringCrowd : MonoBehaviour
{
    struct Fan
    {
        public Transform body;
        public Transform armL;
        public Transform armR;
        public Vector3 basePos;
        public float phase;
        public float speed;
    }

    List<Fan> fans = new List<Fan>();
    float excitement = 0.25f;

    void OnEnable()
    {
        RaceEvents.OnCrowdCheer += BoostExcitement;
        RaceEvents.OnCheckpointPassed += _ => BoostExcitement(0.85f);
        RaceEvents.OnLapCompleted += (_, __) => BoostExcitement(1.25f);
        RaceEvents.OnDriftBanked += (_, __) => BoostExcitement(0.75f);
        RaceEvents.OnRaceFinished += (_, __) => BoostExcitement(1.6f);
    }

    void OnDisable()
    {
        RaceEvents.OnCrowdCheer -= BoostExcitement;
    }

    void BoostExcitement(float level)
    {
        excitement = Mathf.Max(excitement, level);
    }

    public void Populate(List<StadiumBuilder.SeatSpot> spots)
    {
        if (spots == null || spots.Count == 0) return;

        var rng = new System.Random(2027);
        var skinMat = CyberMaterialFactory.SolidLit("M_FanSkin", new Color(0.82f, 0.62f, 0.48f), 0f, 0.2f);
        var shirtMats = new Material[Palette.CrowdShirts.Length];
        for (int i = 0; i < shirtMats.Length; i++)
            shirtMats[i] = CyberMaterialFactory.SolidLit($"M_FanShirt_{i}", Palette.CrowdShirts[i], 0.05f, 0.28f);

        for (int i = 0; i < spots.Count; i++)
        {
            // Keep ~88% density so it feels packed yet varied
            if (rng.NextDouble() > 0.88) continue;

            var s = spots[i];
            var fanGO = new GameObject("Fan");
            fanGO.transform.SetParent(transform, false);
            fanGO.transform.position = s.position + Vector3.up * 0.65f;
            fanGO.transform.rotation = Quaternion.LookRotation(s.lookDir, Vector3.up);

            var sm = shirtMats[rng.Next(shirtMats.Length)];

            // Torso
            var torso = GameObject.CreatePrimitive(PrimitiveType.Cube);
            torso.transform.SetParent(fanGO.transform, false);
            torso.transform.localScale = new Vector3(0.46f, 0.66f, 0.30f);
            Object.Destroy(torso.GetComponent<Collider>());
            var tR = torso.GetComponent<Renderer>();
            tR.sharedMaterial = sm;
            tR.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            // Head
            var head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.transform.SetParent(fanGO.transform, false);
            head.transform.localPosition = new Vector3(0f, 0.52f, 0f);
            head.transform.localScale = Vector3.one * 0.34f;
            Object.Destroy(head.GetComponent<Collider>());
            var hR = head.GetComponent<Renderer>();
            hR.sharedMaterial = skinMat;
            hR.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            // Waving Arms
            var aL = GameObject.CreatePrimitive(PrimitiveType.Cube);
            aL.transform.SetParent(fanGO.transform, false);
            aL.transform.localPosition = new Vector3(-0.32f, 0.28f, 0f);
            aL.transform.localScale = new Vector3(0.14f, 0.46f, 0.14f);
            Object.Destroy(aL.GetComponent<Collider>());
            var alR = aL.GetComponent<Renderer>();
            alR.sharedMaterial = sm;
            alR.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            var aR = GameObject.CreatePrimitive(PrimitiveType.Cube);
            aR.transform.SetParent(fanGO.transform, false);
            aR.transform.localPosition = new Vector3(0.32f, 0.28f, 0f);
            aR.transform.localScale = new Vector3(0.14f, 0.46f, 0.14f);
            Object.Destroy(aR.GetComponent<Collider>());
            var arR = aR.GetComponent<Renderer>();
            arR.sharedMaterial = sm;
            arR.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            fans.Add(new Fan
            {
                body = fanGO.transform,
                armL = aL.transform,
                armR = aR.transform,
                basePos = fanGO.transform.position,
                phase = (float)rng.NextDouble() * Mathf.PI * 2f,
                speed = 3.6f + (float)rng.NextDouble() * 3.0f
            });
        }
    }

    void Update()
    {
        float t = Time.time;
        excitement = Mathf.Lerp(excitement, 0.28f, Time.deltaTime * 0.65f);
        float jumpAmp = 0.08f + excitement * 0.34f;
        float speedMul = 1f + excitement * 1.1f;

        for (int i = 0; i < fans.Count; i++)
        {
            var f = fans[i];
            float wave = Mathf.Abs(Mathf.Sin(t * f.speed * speedMul + f.phase));
            f.body.position = f.basePos + Vector3.up * (wave * jumpAmp);

            float armAng = 25f + Mathf.Sin(t * f.speed * 1.5f + f.phase) * (25f + excitement * 35f);
            f.armL.localRotation = Quaternion.Euler(0f, 0f, armAng);
            f.armR.localRotation = Quaternion.Euler(0f, 0f, -armAng);
        }
    }
}
