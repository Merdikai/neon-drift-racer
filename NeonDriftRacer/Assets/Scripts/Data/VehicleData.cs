using UnityEngine;

/// <summary>
/// Data-driven vehicle tuning presets selectable from the Start Garage.
/// </summary>
[System.Serializable]
public class VehicleData
{
    public string presetName;
    public string subtitle;
    public float maxSpeed;
    public float acceleration;
    public float brakeForce;
    public float steerSpeed;
    public float driftYawBoost;
    public float driftLateralGrip;
    public float nitroCapacity;
    public float nitroPower;

    public static readonly VehicleData[] Presets = {
        new VehicleData {
            presetName = "STREET DRIFT",
            subtitle = "Smooth & Easy Fishtails",
            maxSpeed = 54f,
            acceleration = 36f,
            brakeForce = 52f,
            steerSpeed = 120f,
            driftYawBoost = 1.42f,
            driftLateralGrip = 1.85f,
            nitroCapacity = 100f,
            nitroPower = 1.32f
        },
        new VehicleData {
            presetName = "PRO GT",
            subtitle = "Balanced Grip & Top Speed",
            maxSpeed = 62f,
            acceleration = 40f,
            brakeForce = 58f,
            steerSpeed = 128f,
            driftYawBoost = 1.32f,
            driftLateralGrip = 2.45f,
            nitroCapacity = 100f,
            nitroPower = 1.35f
        },
        new VehicleData {
            presetName = "NITRO BEAST",
            subtitle = "Wild Slides & Huge Boost",
            maxSpeed = 66f,
            acceleration = 46f,
            brakeForce = 56f,
            steerSpeed = 132f,
            driftYawBoost = 1.50f,
            driftLateralGrip = 1.60f,
            nitroCapacity = 120f,
            nitroPower = 1.44f
        }
    };
}
