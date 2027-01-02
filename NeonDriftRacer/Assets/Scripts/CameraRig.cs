using UnityEngine;

/// <summary>
/// Multi-mode Cinematic Motorsport Camera:
/// - Ready / Won: smooth orbiting showcase around the car & cheering stadium
/// - Racing: dynamic low chase angle, fishtail drift swing, speed FOV punch & micro-shake
/// </summary>
public class CameraRig : MonoBehaviour
{
    public Transform target;
    public bool orbitShowcase = false;

    [Header("Follow Settings")]
    public float distance = 6.6f;
    public float height = 2.55f;
    public float positionDamping = 9f;
    public float rotationDamping = 11f;
    public float driftSwingOffset = 1.65f;

    [Header("Dynamic FOV")]
    public float baseFOV = 64f;
    public float maxFOV = 82f;

    Camera cam;
    float currentFOV;
    float shakeTimer;
    float shakePower;
    float orbitAngle = 145f;

    void Start()
    {
        cam = GetComponent<Camera>();
        if (cam == null) cam = Camera.main;
        if (cam != null)
        {
            cam.fieldOfView = baseFOV;
            currentFOV = baseFOV;
        }
    }

    void OnEnable()
    {
        RaceEvents.OnWallImpact += TriggerShake;
        RaceEvents.OnBoostTriggered += OnBoost;
        RaceEvents.OnRaceStateChanged += OnState;
    }

    void OnDisable()
    {
        RaceEvents.OnWallImpact -= TriggerShake;
        RaceEvents.OnBoostTriggered -= OnBoost;
        RaceEvents.OnRaceStateChanged -= OnState;
    }

    void OnBoost() => TriggerShake(0.28f);

    void OnState(GameLoop.RunState s)
    {
        orbitShowcase = (s == GameLoop.RunState.Ready || s == GameLoop.RunState.Won);
    }

    public void TriggerShake(float intensity)
    {
        shakePower = Mathf.Max(shakePower, intensity * 0.35f);
        shakeTimer = 0.25f;
    }

    void LateUpdate()
    {
        if (target == null) return;

        if (orbitShowcase)
        {
            orbitAngle += Time.deltaTime * 16f;
            float rad = orbitAngle * Mathf.Deg2Rad;
            Vector3 orbitPos = target.position + new Vector3(Mathf.Sin(rad) * 7.8f, 2.9f, Mathf.Cos(rad) * 7.8f);
            transform.position = Vector3.Lerp(transform.position, orbitPos, 4f * Time.deltaTime);
            Vector3 look = target.position + Vector3.up * 1.1f;
            Vector3 d = look - transform.position;
            if (d.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(d, Vector3.up), 5f * Time.deltaTime);
            if (cam != null) cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, 56f, 4f * Time.deltaTime);
            return;
        }

        var car = target.GetComponent<DriftCarController>();
        float driftSwing = 0f;
        if (car != null && car.IsDrifting)
            driftSwing = Mathf.Clamp(car.DriftAngle / 30f, -1f, 1f) * driftSwingOffset;

        Vector3 desiredPos = target.position
            - target.forward * distance
            + target.right * driftSwing
            + Vector3.up * height;

        if (shakeTimer > 0f)
        {
            shakeTimer -= Time.deltaTime;
            desiredPos += Random.insideUnitSphere * shakePower;
            shakePower = Mathf.Lerp(shakePower, 0f, 8f * Time.deltaTime);
        }

        transform.position = Vector3.Lerp(transform.position, desiredPos, positionDamping * Time.deltaTime);

        Vector3 aimPoint = target.position + target.forward * 3.0f + Vector3.up * 1.1f;
        Vector3 dirToAim = aimPoint - transform.position;
        if (dirToAim.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dirToAim, Vector3.up), rotationDamping * Time.deltaTime);

        if (cam != null && car != null)
        {
            float speedRatio = Mathf.Clamp01(Mathf.Abs(car.Speed) / 58f);
            float targetFOV = Mathf.Lerp(baseFOV, maxFOV, speedRatio) + (car.IsBoosting ? 5f : 0f);
            currentFOV = Mathf.Lerp(currentFOV, targetFOV, 5f * Time.deltaTime);
            cam.fieldOfView = currentFOV;
        }
    }

    public void SetTarget(Transform t)
    {
        target = t;
        if (t != null)
        {
            transform.position = t.position - t.forward * distance + Vector3.up * height;
            transform.LookAt(t.position + Vector3.up * 1.1f);
        }
    }
}
