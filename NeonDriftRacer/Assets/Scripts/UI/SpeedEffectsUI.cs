using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Subtle screen-edge nitro glow flash when boosting at high speed.
/// </summary>
public class SpeedEffectsUI : MonoBehaviour
{
    public DriftCarController car;
    Image edgeFlash;

    public void Build(Transform canvas, DriftCarController player)
    {
        car = player;
        var go = new GameObject("SpeedFlashOverlay");
        go.transform.SetParent(canvas, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        edgeFlash = go.AddComponent<Image>();
        edgeFlash.raycastTarget = false;
        edgeFlash.color = new Color(1f, 0.7f, 0.2f, 0f);
    }

    void Update()
    {
        if (edgeFlash == null || car == null) return;
        float target = car.IsBoosting ? 0.085f : 0f;
        var c = edgeFlash.color;
        c.a = Mathf.Lerp(c.a, target, 8f * Time.deltaTime);
        edgeFlash.color = c;
    }
}
