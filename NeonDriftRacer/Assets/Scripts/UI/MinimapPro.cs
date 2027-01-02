using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Live colorful circuit minimap displaying the player plus all 3 AI rival racers.
/// </summary>
public class MinimapPro : MonoBehaviour
{
    public TrackWaypoints trackWaypoints;
    public RacePositionTracker tracker;
    public float mapSize = 158f;

    RectTransform[] dots;
    Vector2 mapMin, mapMax;

    public void Build(Transform parent, TrackWaypoints tw, RacePositionTracker posTracker)
    {
        trackWaypoints = tw;
        tracker = posTracker;
        if (tw == null || tw.waypoints.Count == 0) return;

        float minX = float.MaxValue, maxX = float.MinValue;
        float minZ = float.MaxValue, maxZ = float.MinValue;
        foreach (var wp in tw.waypoints)
        {
            if (wp.pos.x < minX) minX = wp.pos.x;
            if (wp.pos.x > maxX) maxX = wp.pos.x;
            if (wp.pos.z < minZ) minZ = wp.pos.z;
            if (wp.pos.z > maxZ) maxZ = wp.pos.z;
        }
        float pad = 18f;
        mapMin = new Vector2(minX - pad, minZ - pad);
        mapMax = new Vector2(maxX + pad, maxZ + pad);

        int res = 128;
        var tex = new Texture2D(res, res, TextureFormat.RGBA32, false);
        tex.SetPixels(new Color[res * res]);
        foreach (var wp in tw.waypoints)
        {
            int px = Mathf.Clamp((int)(Mathf.InverseLerp(mapMin.x, mapMax.x, wp.pos.x) * (res - 1)), 2, res - 3);
            int py = Mathf.Clamp((int)(Mathf.InverseLerp(mapMin.y, mapMax.y, wp.pos.z) * (res - 1)), 2, res - 3);
            for (int dx = -2; dx <= 2; dx++)
                for (int dy = -2; dy <= 2; dy++)
                    tex.SetPixel(px + dx, py + dy, Color.white);
        }
        tex.Apply();

        var outline = new GameObject("TrackOutline");
        outline.transform.SetParent(parent, false);
        outline.AddComponent<RectTransform>().sizeDelta = new Vector2(mapSize, mapSize);
        outline.AddComponent<RawImage>().texture = tex;

        if (tracker != null && tracker.entries.Count > 0)
        {
            dots = new RectTransform[tracker.entries.Count];
            for (int i = 0; i < tracker.entries.Count; i++)
            {
                var e = tracker.entries[i];
                var d = new GameObject($"Dot_{e.name}");
                d.transform.SetParent(parent, false);
                var drt = d.AddComponent<RectTransform>();
                drt.sizeDelta = e.isPlayer ? new Vector2(14f, 14f) : new Vector2(10f, 10f);
                d.AddComponent<Image>().color = e.isPlayer ? Palette.ScoreGold : e.color;
                dots[i] = drt;
            }
        }
    }

    void Update()
    {
        if (dots == null || tracker == null || mapMax.x <= mapMin.x) return;
        for (int i = 0; i < dots.Length && i < tracker.entries.Count; i++)
        {
            var e = tracker.entries[i];
            if (e.transform == null || dots[i] == null) continue;
            float nx = Mathf.InverseLerp(mapMin.x, mapMax.x, e.transform.position.x);
            float ny = Mathf.InverseLerp(mapMin.y, mapMax.y, e.transform.position.z);
            dots[i].anchoredPosition = new Vector2((nx - 0.5f) * mapSize, (ny - 0.5f) * mapSize);
        }
    }
}
