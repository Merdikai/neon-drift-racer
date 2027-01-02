using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Shared UI styling helpers for crisp, vibrant App Store-grade motorsport menus and HUD cards.
/// </summary>
public static class HUDTheme
{
    public static GameObject CreateCard(Transform parent, string name,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 pos, Vector2 size,
        Color accentColor)
    {
        var frame = new GameObject(name);
        frame.transform.SetParent(parent, false);
        var frt = frame.AddComponent<RectTransform>();
        frt.anchorMin = anchorMin;
        frt.anchorMax = anchorMax;
        frt.pivot = pivot;
        frt.anchoredPosition = pos;
        frt.sizeDelta = size;
        frame.AddComponent<Image>().color = accentColor;

        var inner = new GameObject("Inner");
        inner.transform.SetParent(frame.transform, false);
        var irt = inner.AddComponent<RectTransform>();
        irt.anchorMin = Vector2.zero;
        irt.anchorMax = Vector2.one;
        irt.offsetMin = new Vector2(3f, 3f);
        irt.offsetMax = new Vector2(-3f, -3f);
        inner.AddComponent<Image>().color = Palette.UIPanel;
        return inner;
    }

    public static TextMeshProUGUI CreateText(Transform parent, string name,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size,
        string text, float fontSize, Color color, TextAlignmentOptions align)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.sizeDelta = size;
        rt.anchoredPosition = pos;

        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.color = color;
        tmp.alignment = align;
        tmp.fontStyle = FontStyles.Bold;
        return tmp;
    }

    public static Button CreateButton(Transform parent, string name,
        Vector2 anchor, Vector2 pos, Vector2 size,
        string label, Color bgColor, Color textColor, UnityEngine.Events.UnityAction onClick)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        var img = go.AddComponent<Image>();
        img.color = bgColor;
        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.onClick.AddListener(onClick);

        CreateText(go.transform, "Label", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            Vector2.zero, size, label, 24f, textColor, TextAlignmentOptions.Center);
        return btn;
    }
}
