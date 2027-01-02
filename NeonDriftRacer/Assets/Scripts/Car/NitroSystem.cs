using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Drifting charges the Nitro tank (0 -> 100%).
/// Hold Left Shift to fire Nitro boost flames and surge ahead!
/// </summary>
public class NitroSystem : MonoBehaviour
{
    public DriftCarController car;
    public float chargePerDriftSecond = 26f;
    public float drainPerSecond = 38f;

    public float Capacity => GarageState.CurrentPreset.nitroCapacity;
    public float Current { get; private set; } = 60f; // Start with 60% so player can test quickly!
    public float Normalized => Mathf.Clamp01(Current / Mathf.Max(1f, Capacity));
    public bool IsFiring { get; private set; }

    void Start()
    {
        if (car == null) car = GetComponent<DriftCarController>();
    }

    void Update()
    {
        if (car == null) return;

        bool wantNitro = false;
#if ENABLE_INPUT_SYSTEM
        var kb = Keyboard.current;
        if (kb != null && (kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed))
            wantNitro = true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        if (!wantNitro && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)))
            wantNitro = true;
#endif

        if (car.IsDrifting && !wantNitro)
        {
            Current = Mathf.Min(Capacity, Current + chargePerDriftSecond * Time.deltaTime);
        }

        if (wantNitro && Current > 4f && car.ThrottleInput >= 0f)
        {
            if (!IsFiring) RaceEvents.RaiseBoostTriggered();
            IsFiring = true;
            Current = Mathf.Max(0f, Current - drainPerSecond * Time.deltaTime);
            car.ApplyBoost(0.20f);
        }
        else
        {
            IsFiring = false;
        }
    }

    public void AddBonus(float amount)
    {
        Current = Mathf.Min(Capacity, Current + amount);
    }
}
