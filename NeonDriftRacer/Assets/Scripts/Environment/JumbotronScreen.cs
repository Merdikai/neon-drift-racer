using UnityEngine;

/// <summary>
/// Builds giant animated LED stadium jumbotron scoreboards overlooking key corners.
/// </summary>
public class JumbotronScreen : MonoBehaviour
{
    public Material screenMat;
    Vector2 offset;

    void Update()
    {
        if (screenMat == null) return;
        offset.x += Time.deltaTime * 0.18f;
        screenMat.mainTextureOffset = offset;
    }

    public static void BuildAll(Transform parent, TrackWaypoints tw)
    {
        if (tw == null || tw.waypoints.Count < 12) return;

        var root = new GameObject("StadiumJumbotrons");
        root.transform.SetParent(parent);

        var steelMat = CyberMaterialFactory.SolidLit("M_JumboFrame", new Color(0.18f, 0.20f, 0.26f), 0.7f, 0.5f);
        var mat = CyberMaterialFactory.JumbotronMat();

        int[] indices = { 18, 72, 128 };
        foreach (int idx in indices)
        {
            var wp = tw.waypoints[idx % tw.waypoints.Count];
            Vector3 right = Vector3.Cross(Vector3.up, wp.forward).normalized;
            Vector3 pos = wp.pos - right * (tw.roadHalfWidth + 14f);
            pos.y = 0f;

            var board = new GameObject($"Jumbotron_{idx}");
            board.transform.SetParent(root.transform);
            board.transform.position = pos;
            board.transform.rotation = Quaternion.LookRotation(right, Vector3.up);

            // Twin legs
            for (int side = -1; side <= 1; side += 2)
            {
                var leg = GameObject.CreatePrimitive(PrimitiveType.Cube);
                leg.transform.SetParent(board.transform, false);
                leg.transform.localPosition = new Vector3(side * 5.2f, 5.5f, 0f);
                leg.transform.localScale = new Vector3(1.1f, 11f, 1.1f);
                Object.Destroy(leg.GetComponent<Collider>());
                leg.GetComponent<Renderer>().sharedMaterial = steelMat;
            }

            // Frame
            var frame = GameObject.CreatePrimitive(PrimitiveType.Cube);
            frame.transform.SetParent(board.transform, false);
            frame.transform.localPosition = new Vector3(0f, 13.5f, 0f);
            frame.transform.localScale = new Vector3(16f, 8.2f, 1.2f);
            Object.Destroy(frame.GetComponent<Collider>());
            frame.GetComponent<Renderer>().sharedMaterial = steelMat;

            // LED Screen
            var screen = GameObject.CreatePrimitive(PrimitiveType.Cube);
            screen.transform.SetParent(board.transform, false);
            screen.transform.localPosition = new Vector3(0f, 13.5f, 0.7f);
            screen.transform.localScale = new Vector3(14.8f, 7.0f, 0.15f);
            Object.Destroy(screen.GetComponent<Collider>());
            screen.GetComponent<Renderer>().sharedMaterial = mat;

            var anim = board.AddComponent<JumbotronScreen>();
            anim.screenMat = mat;
        }
    }
}
