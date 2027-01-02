using UnityEngine;

/// <summary>
/// Decorates the stadium infield & horizon with lush palm trees, cypress clusters,
/// colorful fluttering festival flags, and floating hot-air balloons.
/// </summary>
public class FestivalProps : MonoBehaviour
{
    Transform[] balloons;
    float[] balloonBaseY;

    public static void Build(Transform parent, TrackWaypoints tw)
    {
        var root = new GameObject("FestivalProps");
        root.transform.SetParent(parent);

        var trunkMat = CyberMaterialFactory.SolidLit("M_PalmTrunk", new Color(0.45f, 0.32f, 0.20f), 0f, 0.15f);
        var leafMat = CyberMaterialFactory.SolidLit("M_PalmLeaf", new Color(0.22f, 0.62f, 0.25f), 0.02f, 0.28f);
        var poleMat = CyberMaterialFactory.SolidLit("M_FlagPole", new Color(0.75f, 0.78f, 0.82f), 0.6f, 0.5f);

        var rng = new System.Random(101);

        // 1. Infield Palm Trees (safely inside radius 8..56m away from track)
        for (int i = 0; i < 28; i++)
        {
            float angle = (float)i / 28f * Mathf.PI * 2f + (float)rng.NextDouble() * 0.15f;
            float dist = 10f + (float)rng.NextDouble() * 44f;
            Vector3 pos = new Vector3(Mathf.Cos(angle) * dist, 0f, Mathf.Sin(angle) * dist);
            SpawnPalm(root.transform, pos, 6.5f + (float)rng.NextDouble() * 4.5f, trunkMat, leafMat);
        }

        // 2. Colorful Festival Flag Poles along track edges
        Color[] flagCols = { Palette.CurbRed, Palette.RoyalBlue, Palette.ScoreGold, Palette.NeonCyan, Palette.NeonMagenta, Palette.FestivalLime };
        if (tw != null && tw.waypoints.Count >= 12)
        {
            int n = tw.waypoints.Count;
            for (int i = 0; i < n; i += 6)
            {
                var wp = tw.waypoints[i];
                Vector3 right = Vector3.Cross(Vector3.up, wp.forward).normalized;
                Vector3 fPos = wp.pos - right * (tw.roadHalfWidth + 6.8f);
                fPos.y = 0f;

                var pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                pole.transform.SetParent(root.transform);
                pole.transform.position = fPos + Vector3.up * 4.2f;
                pole.transform.localScale = new Vector3(0.16f, 4.2f, 0.16f);
                Object.Destroy(pole.GetComponent<Collider>());
                pole.GetComponent<Renderer>().sharedMaterial = poleMat;

                var flag = GameObject.CreatePrimitive(PrimitiveType.Cube);
                flag.transform.SetParent(root.transform);
                flag.transform.position = fPos + Vector3.up * 7.4f + wp.forward * 1.15f;
                flag.transform.rotation = Quaternion.LookRotation(wp.forward, Vector3.up);
                flag.transform.localScale = new Vector3(0.08f, 1.35f, 2.4f);
                Object.Destroy(flag.GetComponent<Collider>());
                var fMat = CyberMaterialFactory.SolidLit($"M_Flag_{i % flagCols.Length}", flagCols[i % flagCols.Length], 0f, 0.2f);
                flag.GetComponent<Renderer>().sharedMaterial = fMat;
            }
        }

        // 3. Vibrant Floating Hot-Air Balloons high above the stadium
        var fp = root.AddComponent<FestivalProps>();
        int bCount = 6;
        fp.balloons = new Transform[bCount];
        fp.balloonBaseY = new float[bCount];

        for (int b = 0; b < bCount; b++)
        {
            float ang = (float)b / bCount * Mathf.PI * 2f + 0.4f;
            float dist = 165f + (float)rng.NextDouble() * 55f;
            float height = 46f + (float)rng.NextDouble() * 28f;

            var bGO = new GameObject($"FestivalBalloon_{b}");
            bGO.transform.SetParent(root.transform);
            bGO.transform.position = new Vector3(Mathf.Cos(ang) * dist, height, Mathf.Sin(ang) * dist);

            var env = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            env.transform.SetParent(bGO.transform, false);
            env.transform.localScale = new Vector3(14f, 17f, 14f);
            Object.Destroy(env.GetComponent<Collider>());
            env.GetComponent<Renderer>().sharedMaterial =
                CyberMaterialFactory.SolidLit($"M_Balloon_{b}", flagCols[b % flagCols.Length], 0.05f, 0.35f);

            var basket = GameObject.CreatePrimitive(PrimitiveType.Cube);
            basket.transform.SetParent(bGO.transform, false);
            basket.transform.localPosition = new Vector3(0f, -10.5f, 0f);
            basket.transform.localScale = new Vector3(2.8f, 2.4f, 2.8f);
            Object.Destroy(basket.GetComponent<Collider>());
            basket.GetComponent<Renderer>().sharedMaterial = trunkMat;

            fp.balloons[b] = bGO.transform;
            fp.balloonBaseY[b] = height;
        }
    }

    static void SpawnPalm(Transform parent, Vector3 pos, float height, Material trunkMat, Material leafMat)
    {
        var tree = new GameObject("PalmTree");
        tree.transform.SetParent(parent);
        tree.transform.position = pos;

        var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trunk.transform.SetParent(tree.transform, false);
        trunk.transform.localPosition = new Vector3(0f, height * 0.5f, 0f);
        trunk.transform.localScale = new Vector3(0.55f, height * 0.5f, 0.55f);
        Object.Destroy(trunk.GetComponent<Collider>());
        trunk.GetComponent<Renderer>().sharedMaterial = trunkMat;

        for (int f = 0; f < 5; f++)
        {
            var frond = GameObject.CreatePrimitive(PrimitiveType.Cube);
            frond.transform.SetParent(tree.transform, false);
            frond.transform.localPosition = new Vector3(0f, height, 0f);
            frond.transform.localRotation = Quaternion.Euler(26f, f * 72f, 0f);
            frond.transform.localScale = new Vector3(1.1f, 0.18f, 4.6f);
            frond.transform.Translate(0f, 0f, 1.9f, Space.Self);
            Object.Destroy(frond.GetComponent<Collider>());
            frond.GetComponent<Renderer>().sharedMaterial = leafMat;
        }
    }

    void Update()
    {
        if (balloons == null) return;
        float t = Time.time;
        for (int i = 0; i < balloons.Length; i++)
        {
            if (balloons[i] == null) continue;
            var p = balloons[i].position;
            p.y = balloonBaseY[i] + Mathf.Sin(t * 0.55f + i * 1.3f) * 2.5f;
            balloons[i].position = p;
        }
    }
}
