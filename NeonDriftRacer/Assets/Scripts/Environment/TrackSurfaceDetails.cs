using UnityEngine;

/// <summary>
/// Places authentic racing surface markings: checkered start/finish line,
/// painted starting grid boxes, and distance marker boards before corners.
/// </summary>
public static class TrackSurfaceDetails
{
    public static void Build(Transform parent, TrackWaypoints tw)
    {
        if (tw == null || tw.waypoints.Count < 10) return;

        var startWP = tw.waypoints[0];
        var root = new GameObject("TrackSurfaceDetails");
        root.transform.SetParent(parent);

        // 1. Checkered Start/Finish Line
        var finish = GameObject.CreatePrimitive(PrimitiveType.Cube);
        finish.name = "StartFinishLine";
        finish.transform.SetParent(root.transform);
        finish.transform.position = startWP.pos + Vector3.up * 0.03f;
        finish.transform.rotation = Quaternion.LookRotation(startWP.forward);
        finish.transform.localScale = new Vector3(tw.roadHalfWidth * 2f - 0.4f, 0.03f, 2.8f);
        Object.Destroy(finish.GetComponent<Collider>());
        finish.GetComponent<Renderer>().sharedMaterial = CyberMaterialFactory.CheckeredFinishMat();

        // 2. 4 Painted Starting Grid Boxes (2x2 staggered)
        var whiteMat = CyberMaterialFactory.SolidLit("M_GridLineWhite", new Color(0.95f, 0.96f, 0.98f), 0f, 0.25f);
        int n = tw.waypoints.Count;
        for (int i = 0; i < 4; i++)
        {
            int idx = (n - 2 - i) % n;
            var wp = tw.waypoints[idx];
            float lateral = (i % 2 == 0) ? -3.2f : 3.2f;
            Vector3 right = Vector3.Cross(Vector3.up, wp.forward).normalized;
            Vector3 boxCenter = wp.pos + right * lateral + Vector3.up * 0.035f;

            var frontBar = GameObject.CreatePrimitive(PrimitiveType.Cube);
            frontBar.transform.SetParent(root.transform);
            frontBar.transform.position = boxCenter + wp.forward * 2.2f;
            frontBar.transform.rotation = Quaternion.LookRotation(wp.forward);
            frontBar.transform.localScale = new Vector3(2.8f, 0.02f, 0.22f);
            Object.Destroy(frontBar.GetComponent<Collider>());
            frontBar.GetComponent<Renderer>().sharedMaterial = whiteMat;
        }

        // 3. Starting Lights Gantry
        var gantry = new GameObject("StartLightsGantry");
        gantry.transform.SetParent(root.transform);
        gantry.transform.position = startWP.pos;
        gantry.transform.rotation = Quaternion.LookRotation(startWP.forward);

        var steelMat = CyberMaterialFactory.SolidLit("M_GantrySteel", new Color(0.20f, 0.23f, 0.28f), 0.7f, 0.55f);
        float halfSpan = tw.roadHalfWidth + 5.2f;

        for (int side = -1; side <= 1; side += 2)
        {
            var pillar = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pillar.transform.SetParent(gantry.transform, false);
            pillar.transform.localPosition = new Vector3(side * halfSpan, 5.2f, 0f);
            pillar.transform.localScale = new Vector3(1.1f, 10.4f, 1.1f);
            pillar.GetComponent<Renderer>().sharedMaterial = steelMat;
        }

        var banner = GameObject.CreatePrimitive(PrimitiveType.Cube);
        banner.transform.SetParent(gantry.transform, false);
        banner.transform.localPosition = new Vector3(0f, 9.6f, 0f);
        banner.transform.localScale = new Vector3(halfSpan * 2f + 1.2f, 2.2f, 1.3f);
        banner.GetComponent<Renderer>().sharedMaterial = CyberMaterialFactory.SponsorBoardMat(0);

        // 5 Starting Light Pods on gantry front
        var redLightMat = CyberMaterialFactory.EmissiveMat("M_StartLightRed", Palette.CurbRed, 2.2f);
        for (int l = -2; l <= 2; l++)
        {
            var pod = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            pod.name = $"StartPod_{l + 2}";
            pod.transform.SetParent(gantry.transform, false);
            pod.transform.localPosition = new Vector3(l * 1.4f, 7.9f, -0.75f);
            pod.transform.localScale = Vector3.one * 0.62f;
            Object.Destroy(pod.GetComponent<Collider>());
            pod.GetComponent<Renderer>().sharedMaterial = redLightMat;
        }
    }
}
