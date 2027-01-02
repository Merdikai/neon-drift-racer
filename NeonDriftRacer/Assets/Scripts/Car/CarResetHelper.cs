using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Press R to cleanly respawn the car upright onto the nearest forward track waypoint.
/// </summary>
public class CarResetHelper : MonoBehaviour
{
    public DriftCarController car;
    public TrackWaypoints trackWaypoints;

    void Start()
    {
        if (car == null) car = GetComponent<DriftCarController>();
        if (trackWaypoints == null) trackWaypoints = FindAnyObjectByType<TrackWaypoints>();
    }

    void Update()
    {
        bool pressed = false;
#if ENABLE_INPUT_SYSTEM
        var kb = Keyboard.current;
        if (kb != null && kb.rKey.wasPressedThisFrame) pressed = true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        if (!pressed && Input.GetKeyDown(KeyCode.R)) pressed = true;
#endif

        if (pressed && car != null && trackWaypoints != null && trackWaypoints.waypoints.Count > 0)
        {
            int idx = trackWaypoints.NearestWaypoint(transform.position);
            var wp = trackWaypoints.waypoints[idx];
            car.ResetCar(wp.pos + Vector3.up * 0.9f, Quaternion.LookRotation(wp.forward, Vector3.up));
            RaceEvents.RaiseToast("BACK ON TRACK!", Palette.ScoreGold);
        }
    }
}
