using UnityEngine;

/// <summary>
/// Competitive AI Driver that smoothly follows track waypoints with lateral racing lane offset,
/// corner braking, and gentle rubber-banding so races stay exciting.
/// </summary>
public class AIDriverController : MonoBehaviour
{
    public TrackWaypoints trackWaypoints;
    public float baseSpeed = 40f;
    public float laneOffset = 0f;
    public bool raceActive = false;

    int targetIdx = 4;
    float currentSpeed = 0f;
    Transform wheelFL, wheelFR, wheelRL, wheelRR;
    float wheelSpin;

    void Start()
    {
        wheelFL = transform.Find("Wheel_FL");
        wheelFR = transform.Find("Wheel_FR");
        wheelRL = transform.Find("Wheel_RL");
        wheelRR = transform.Find("Wheel_RR");

        if (trackWaypoints != null && trackWaypoints.waypoints.Count > 0)
            targetIdx = (trackWaypoints.NearestWaypoint(transform.position) + 5) % trackWaypoints.waypoints.Count;
    }

    void Update()
    {
        if (!raceActive || trackWaypoints == null || trackWaypoints.waypoints.Count == 0)
            return;

        var wps = trackWaypoints.waypoints;
        int n = wps.Count;
        var wp = wps[targetIdx];

        Vector3 right = Vector3.Cross(Vector3.up, wp.forward).normalized;
        Vector3 aimPos = wp.pos + right * laneOffset;
        aimPos.y = transform.position.y;

        Vector3 toTarget = aimPos - transform.position;
        if (toTarget.magnitude < 11f)
            targetIdx = (targetIdx + 3) % n;

        if (toTarget.sqrMagnitude > 0.1f)
        {
            Quaternion targetRot = Quaternion.LookRotation(toTarget.normalized, Vector3.up);
            float turnAngle = Quaternion.Angle(transform.rotation, targetRot);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 4.8f);

            // Slow slightly into sharper turns for realistic cornering
            float desiredSpeed = turnAngle > 22f ? baseSpeed * 0.72f : baseSpeed;
            currentSpeed = Mathf.MoveTowards(currentSpeed, desiredSpeed, 22f * Time.deltaTime);
        }

        transform.position += transform.forward * (currentSpeed * Time.deltaTime);

        // Keep grounded gently to waypoint height
        Vector3 p = transform.position;
        p.y = Mathf.Lerp(p.y, wp.pos.y + 0.05f, Time.deltaTime * 10f);
        transform.position = p;

        // Spin wheels
        wheelSpin += (currentSpeed / 0.36f) * Mathf.Rad2Deg * Time.deltaTime;
        if (wheelFL != null) wheelFL.localRotation = Quaternion.Euler(wheelSpin, 0f, 0f);
        if (wheelFR != null) wheelFR.localRotation = Quaternion.Euler(wheelSpin, 0f, 0f);
        if (wheelRL != null) wheelRL.localRotation = Quaternion.Euler(wheelSpin, 0f, 0f);
        if (wheelRR != null) wheelRR.localRotation = Quaternion.Euler(wheelSpin, 0f, 0f);
    }
}
