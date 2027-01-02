using UnityEngine;

/// <summary>
/// Places alternating red-and-white safety tire barrier stacks along outer corners of the circuit.
/// </summary>
public static class TireBarrierBuilder
{
    public static void Build(Transform parent, TrackWaypoints tw)
    {
        if (tw == null || tw.waypoints.Count < 12) return;

        var root = new GameObject("TireBarriers");
        root.transform.SetParent(parent);

        var redMat = CyberMaterialFactory.SolidLit("M_TireRed", Palette.CurbRed, 0.05f, 0.25f);
        var whiteMat = CyberMaterialFactory.SolidLit("M_TireWhite", Palette.CurbWhite, 0.05f, 0.25f);

        int n = tw.waypoints.Count;
        for (int i = 0; i < n; i += 4)
        {
            var prev = tw.waypoints[(i - 2 + n) % n];
            var cur = tw.waypoints[i];
            var next = tw.waypoints[(i + 2) % n];

            float turnAngle = Vector3.SignedAngle(prev.forward, next.forward, Vector3.up);
            if (Mathf.Abs(turnAngle) < 7f) continue; // Only decorate corners

            Vector3 right = Vector3.Cross(Vector3.up, cur.forward).normalized;
            float outerSide = turnAngle > 0f ? -1f : 1f;
            Vector3 stackPos = cur.pos + right * (outerSide * (tw.roadHalfWidth + 5.1f));

            var mat = ((i / 4) % 2 == 0) ? redMat : whiteMat;
            for (int row = 0; row < 2; row++)
            {
                var tire = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                tire.transform.SetParent(root.transform);
                tire.transform.position = stackPos + Vector3.up * (0.42f + row * 0.65f);
                tire.transform.localScale = new Vector3(1.15f, 0.30f, 1.15f);
                Object.Destroy(tire.GetComponent<Collider>());
                var r = tire.GetComponent<Renderer>();
                r.sharedMaterial = mat;
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
        }
    }
}
