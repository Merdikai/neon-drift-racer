using UnityEngine;

/// <summary>
/// Trigger zone that applies an instant speed boost, nitro refill, and crowd cheer.
/// </summary>
[RequireComponent(typeof(BoxCollider))]
public class BoostPad : MonoBehaviour
{
    public float boostDuration = 1.6f;
    public float cooldown = 2f;

    float lastTriggerTime = -100f;

    void Awake()
    {
        var col = GetComponent<BoxCollider>();
        col.isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (Time.time - lastTriggerTime < cooldown) return;
        if (other.attachedRigidbody == null) return;

        var car = other.attachedRigidbody.GetComponent<DriftCarController>();
        if (car != null)
        {
            car.ApplyBoost(boostDuration);
            var nitro = car.GetComponent<NitroSystem>();
            if (nitro != null) nitro.AddBonus(28f);
            RaceEvents.RaiseBoostTriggered();
            RaceEvents.RaiseToast("BOOST!", Palette.NeonCyan);
            lastTriggerTime = Time.time;
        }
    }
}
