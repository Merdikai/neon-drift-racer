using UnityEngine;

/// <summary>
/// Manages dynamic car visuals: live livery paint switching from GarageState,
/// working red brake lights when braking, and nitro exhaust flames.
/// </summary>
public class CarVisualRig : MonoBehaviour
{
    public GameObject brakeLightObj;
    public GameObject[] exhaustFlames;
    public DriftCarController car;
    public bool isPlayer = true;

    Material brakeOffMat;
    Material brakeOnMat;
    Renderer brakeRenderer;

    void Start()
    {
        if (car == null) car = GetComponent<DriftCarController>();
        brakeOffMat = CyberMaterialFactory.SolidLit("M_BrakeOff", new Color(0.35f, 0.04f, 0.06f), 0.2f, 0.6f);
        brakeOnMat = CyberMaterialFactory.EmissiveMat("M_BrakeOn", Palette.BrakeGlow, 4.2f);

        BuildLightFixtures();

        if (isPlayer)
        {
            ApplyLivery(GarageState.SelectedLivery);
            RaceEvents.OnLiveryChanged += ApplyLivery;
        }
    }

    void OnDestroy()
    {
        if (isPlayer)
            RaceEvents.OnLiveryChanged -= ApplyLivery;
    }

    void BuildLightFixtures()
    {
        // Rear Brake Light Bar
        brakeLightObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        brakeLightObj.name = "BrakeLightBar";
        brakeLightObj.transform.SetParent(transform, false);
        brakeLightObj.transform.localPosition = new Vector3(0f, 0.72f, -2.14f);
        brakeLightObj.transform.localScale = new Vector3(1.55f, 0.16f, 0.08f);
        Destroy(brakeLightObj.GetComponent<Collider>());
        brakeRenderer = brakeLightObj.GetComponent<Renderer>();
        brakeRenderer.sharedMaterial = brakeOffMat;

        // Dual Nitro Exhaust Flames
        var flameMat = CyberMaterialFactory.EmissiveMat("M_NitroFlame", new Color(1f, 0.55f, 0.08f), 4.5f);
        exhaustFlames = new GameObject[2];
        for (int i = 0; i < 2; i++)
        {
            float sx = (i == 0) ? -0.45f : 0.45f;
            var flame = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            flame.name = $"ExhaustFlame_{i}";
            flame.transform.SetParent(transform, false);
            flame.transform.localPosition = new Vector3(sx, 0.36f, -2.35f);
            flame.transform.localScale = new Vector3(0.24f, 0.22f, 0.95f);
            Destroy(flame.GetComponent<Collider>());
            flame.GetComponent<Renderer>().sharedMaterial = flameMat;
            flame.SetActive(false);
            exhaustFlames[i] = flame;
        }
    }

    public void ApplyLivery(int liveryIndex)
    {
        CyberMaterialFactory.RemapFBXMaterials(gameObject, liveryIndex);
        if (brakeRenderer != null) brakeRenderer.sharedMaterial = brakeOffMat;
    }

    void Update()
    {
        if (car == null) return;

        bool braking = car.ThrottleInput < -0.1f || car.HandbrakeInput;
        if (brakeRenderer != null)
            brakeRenderer.sharedMaterial = braking ? brakeOnMat : brakeOffMat;

        bool boosting = car.IsBoosting;
        if (exhaustFlames != null)
        {
            float flicker = 0.85f + Mathf.Sin(Time.time * 48f) * 0.25f;
            foreach (var f in exhaustFlames)
            {
                if (f == null) continue;
                f.SetActive(boosting);
                if (boosting) f.transform.localScale = new Vector3(0.24f, 0.22f, 1.05f * flicker);
            }
        }
    }
}
