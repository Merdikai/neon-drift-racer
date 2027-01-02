using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Spawns 3 colorful AI rival race cars onto the starting grid next to the player.
/// </summary>
public static class AIRacerSpawner
{
    public static List<AIDriverController> SpawnRivals(TrackWaypoints tw, RacePositionTracker tracker)
    {
        var list = new List<AIDriverController>();
        if (tw == null || tw.waypoints.Count < 8) return list;

        var prefab = Resources.Load<GameObject>("Models/NeonDriftCar");
        int n = tw.waypoints.Count;

        // 3 rival specs: distinct liveries, starting grid slots & speeds
        int[] liveries = { 1, 2, 3 };
        float[] lanes = { 3.4f, -3.4f, 3.4f };
        float[] speeds = { 41f, 38f, 35.5f };
        string[] names = { "COBALT", "SOLAR", "EMERALD" };

        for (int i = 0; i < 3; i++)
        {
            int wpIdx = (n - 3 - i) % n;
            var wp = tw.waypoints[wpIdx];
            Vector3 right = Vector3.Cross(Vector3.up, wp.forward).normalized;
            Vector3 pos = wp.pos + right * lanes[i] + Vector3.up * 0.1f;

            GameObject go;
            if (prefab != null)
            {
                go = Object.Instantiate(prefab);
                CyberMaterialFactory.RemapFBXMaterials(go, liveries[i]);
            }
            else
            {
                go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                go.transform.localScale = new Vector3(2.0f, 0.9f, 4.3f);
                go.GetComponent<Renderer>().sharedMaterial = CyberMaterialFactory.CarBodyMat(liveries[i]);
            }

            go.name = $"AIRival_{names[i]}";
            go.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(wp.forward, Vector3.up));

            var ai = go.AddComponent<AIDriverController>();
            ai.trackWaypoints = tw;
            ai.baseSpeed = speeds[i];
            ai.laneOffset = lanes[i];
            ai.raceActive = false;

            if (tracker != null)
                tracker.RegisterRacer(names[i], go.transform, false, Palette.LiveryPrimary[liveries[i]]);

            list.Add(ai);
        }

        return list;
    }
}
