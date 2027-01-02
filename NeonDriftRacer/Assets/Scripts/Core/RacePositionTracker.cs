using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Tracks live race positions (1st - 4th) across the player and all AI rival cars
/// using continuous spline progress: (CompletedLaps * WaypointCount) + WaypointIndex.
/// </summary>
public class RacePositionTracker : MonoBehaviour
{
    public class Entry
    {
        public string name;
        public Transform transform;
        public bool isPlayer;
        public Color color;
        public int lastWaypoint;
        public int completedLaps;
        public float progressScore;
        public int rank;
    }

    public TrackWaypoints trackWaypoints;
    public List<Entry> entries = new List<Entry>();

    public int PlayerRank { get; private set; } = 1;
    public int TotalRacers => Mathf.Max(1, entries.Count);

    public void RegisterRacer(string racerName, Transform t, bool isPlayer, Color color)
    {
        entries.Add(new Entry
        {
            name = racerName,
            transform = t,
            isPlayer = isPlayer,
            color = color,
            lastWaypoint = 0,
            completedLaps = 0,
            progressScore = 0f,
            rank = entries.Count + 1
        });
    }

    public void ResetProgress()
    {
        foreach (var e in entries)
        {
            e.lastWaypoint = 0;
            e.completedLaps = 0;
            e.progressScore = 0f;
        }
    }

    void Update()
    {
        if (trackWaypoints == null || trackWaypoints.waypoints.Count == 0 || entries.Count == 0)
            return;

        int n = trackWaypoints.waypoints.Count;
        foreach (var e in entries)
        {
            if (e.transform == null) continue;
            int nearest = trackWaypoints.NearestWaypoint(e.transform.position);

            // Detect wrap-around across start/finish line
            if (e.lastWaypoint > n * 0.75f && nearest < n * 0.25f)
                e.completedLaps++;
            else if (e.lastWaypoint < n * 0.25f && nearest > n * 0.75f && e.completedLaps > 0)
                e.completedLaps--;

            e.lastWaypoint = nearest;
            e.progressScore = e.completedLaps * n + nearest;
        }

        // Sort descending by progressScore
        var sorted = new List<Entry>(entries);
        sorted.Sort((a, b) => b.progressScore.CompareTo(a.progressScore));

        for (int i = 0; i < sorted.Count; i++)
        {
            sorted[i].rank = i + 1;
            if (sorted[i].isPlayer)
                PlayerRank = sorted[i].rank;
        }
    }
}
