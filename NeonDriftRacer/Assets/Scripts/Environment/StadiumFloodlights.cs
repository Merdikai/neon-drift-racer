using UnityEngine;

/// <summary>
/// Builds towering stadium floodlight masts around the circuit for authentic arena silhouettes.
/// </summary>
public static class StadiumFloodlights
{
    public static void Build(Transform parent, TrackWaypoints tw)
    {
        if (tw == null || tw.waypoints.Count < 8) return;

        var root = new GameObject("StadiumFloodlights");
        root.transform.SetParent(parent);

        var steelMat = CyberMaterialFactory.SolidLit("M_MastSteel", new Color(0.28f, 0.32f, 0.38f), 0.7f, 0.55f);
        var bulbMat = CyberMaterialFactory.EmissiveMat("M_FloodBulb", new Color(1f, 0.96f, 0.85f), 2.8f);

        int count = 8;
        int n = tw.waypoints.Count;
        for (int i = 0; i < count; i++)
        {
            var wp = tw.waypoints[(i * (n / count)) % n];
            Vector3 right = Vector3.Cross(Vector3.up, wp.forward).normalized;
            Vector3 pos = wp.pos + right * (tw.roadHalfWidth + 28f);
            pos.y = 0f;

            var mast = new GameObject($"FloodlightMast_{i}");
            mast.transform.SetParent(root.transform);
            mast.transform.position = pos;
            mast.transform.rotation = Quaternion.LookRotation(-right, Vector3.up);

            var pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pole.transform.SetParent(mast.transform, false);
            pole.transform.localPosition = new Vector3(0f, 16f, 0f);
            pole.transform.localScale = new Vector3(0.95f, 16f, 0.95f);
            Object.Destroy(pole.GetComponent<Collider>());
            pole.GetComponent<Renderer>().sharedMaterial = steelMat;

            var head = GameObject.CreatePrimitive(PrimitiveType.Cube);
            head.transform.SetParent(mast.transform, false);
            head.transform.localPosition = new Vector3(0f, 32f, 1.2f);
            head.transform.localRotation = Quaternion.Euler(28f, 0f, 0f);
            head.transform.localScale = new Vector3(8.5f, 3.6f, 0.9f);
            Object.Destroy(head.GetComponent<Collider>());
            head.GetComponent<Renderer>().sharedMaterial = steelMat;

            var panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
            panel.transform.SetParent(head.transform, false);
            panel.transform.localPosition = new Vector3(0f, 0f, 0.55f);
            panel.transform.localScale = new Vector3(0.9f, 0.82f, 0.2f);
            Object.Destroy(panel.GetComponent<Collider>());
            panel.GetComponent<Renderer>().sharedMaterial = bulbMat;
        }
    }
}
