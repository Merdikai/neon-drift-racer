using UnityEngine;

/// <summary>
/// Lines the circuit perimeter with vibrant rotating motorsport sponsor billboards.
/// </summary>
public static class SponsorBoardRing
{
    public static void Build(Transform parent, TrackWaypoints tw)
    {
        if (tw == null || tw.waypoints.Count < 10) return;

        var root = new GameObject("SponsorBoards");
        root.transform.SetParent(parent);

        int n = tw.waypoints.Count;
        int step = 5;
        for (int i = 0; i < n; i += step)
        {
            var wp = tw.waypoints[i];
            Vector3 right = Vector3.Cross(Vector3.up, wp.forward).normalized;
            float side = ((i / step) % 2 == 0) ? 1f : -1f;
            Vector3 pos = wp.pos + right * (side * (tw.roadHalfWidth + 6.4f));
            pos.y += 1.4f;

            var board = GameObject.CreatePrimitive(PrimitiveType.Cube);
            board.name = $"SponsorBoard_{i}";
            board.transform.SetParent(root.transform);
            board.transform.position = pos;
            board.transform.rotation = Quaternion.LookRotation(wp.forward, Vector3.up);
            board.transform.localScale = new Vector3(0.35f, 1.9f, 7.6f);
            Object.Destroy(board.GetComponent<Collider>());
            board.GetComponent<Renderer>().sharedMaterial = CyberMaterialFactory.SponsorBoardMat(i / step);
        }
    }
}
