using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// App Store-grade Start Garage Overlay:
/// Title badge, live Livery Color selector (4 paints), Tuning Preset selector, and PLAY RACE button.
/// </summary>
public class StartMenuUI : MonoBehaviour
{
    public GameObject panelRoot;
    TextMeshProUGUI liveryLabel;
    TextMeshProUGUI tuningLabel;
    Image liverySwatch;
    GameLoop gameLoop;

    public void Build(Transform canvas, GameLoop loop)
    {
        gameLoop = loop;

        panelRoot = new GameObject("StartMenuOverlay");
        panelRoot.transform.SetParent(canvas, false);
        var rt = panelRoot.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        // Top Title Banner
        var titleCard = HUDTheme.CreateCard(panelRoot.transform, "TitleCard",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -34f), new Vector2(680f, 118f), Palette.ScoreGold);
        HUDTheme.CreateText(titleCard.transform, "Title", new Vector2(0.5f, 0.62f), new Vector2(0.5f, 0.62f),
            Vector2.zero, new Vector2(640f, 64f), TrackTheme.GameTitle, 56f, Palette.UIText, TextAlignmentOptions.Center);
        HUDTheme.CreateText(titleCard.transform, "Subtitle", new Vector2(0.5f, 0.22f), new Vector2(0.5f, 0.22f),
            Vector2.zero, new Vector2(640f, 34f), TrackTheme.TrackName, 22f, Palette.ScoreGold, TextAlignmentOptions.Center);

        // Bottom Garage Controls Bar
        var bar = HUDTheme.CreateCard(panelRoot.transform, "GarageBar",
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
            new Vector2(0f, 34f), new Vector2(960f, 126f), Palette.NeonCyan);

        // Livery Picker
        liverySwatch = new GameObject("LiverySwatch").AddComponent<Image>();
        liverySwatch.transform.SetParent(bar.transform, false);
        var srt = liverySwatch.rectTransform;
        srt.anchorMin = new Vector2(0.11f, 0.52f);
        srt.anchorMax = new Vector2(0.11f, 0.52f);
        srt.sizeDelta = new Vector2(38f, 38f);

        liveryLabel = HUDTheme.CreateText(bar.transform, "LiveryLabel",
            new Vector2(0.24f, 0.52f), new Vector2(0.24f, 0.52f), Vector2.zero, new Vector2(180f, 38f),
            "", 20f, Palette.UIText, TextAlignmentOptions.Left);

        HUDTheme.CreateButton(bar.transform, "NextLivery", new Vector2(0.18f, 0.20f), Vector2.zero,
            new Vector2(180f, 34f), "CHANGE COLOR", Palette.RoyalBlue, Color.white, () => {
                GarageState.NextLivery();
                Refresh();
            });

        // Tuning Picker
        tuningLabel = HUDTheme.CreateText(bar.transform, "TuningLabel",
            new Vector2(0.50f, 0.58f), new Vector2(0.50f, 0.58f), Vector2.zero, new Vector2(260f, 52f),
            "", 20f, Palette.UIText, TextAlignmentOptions.Center);

        HUDTheme.CreateButton(bar.transform, "NextTuning", new Vector2(0.50f, 0.20f), Vector2.zero,
            new Vector2(190f, 34f), "CHANGE SETUP", Palette.FestivalPurple, Color.white, () => {
                GarageState.NextTuning();
                Refresh();
            });

        // Big Play CTA
        HUDTheme.CreateButton(bar.transform, "PlayButton", new Vector2(0.82f, 0.50f), Vector2.zero,
            new Vector2(230f, 76f), "PLAY RACE", Palette.CurbRed, Color.white, () => {
                if (gameLoop != null) gameLoop.StartCountdown();
            });

        Refresh();
    }

    void Refresh()
    {
        int li = GarageState.SelectedLivery;
        if (liverySwatch != null) liverySwatch.color = Palette.LiveryPrimary[li];
        if (liveryLabel != null) liveryLabel.text = Palette.LiveryNames[li];
        if (tuningLabel != null)
        {
            var p = GarageState.CurrentPreset;
            tuningLabel.text = $"{p.presetName}\n<size=72%><color=#B6C2D9>{p.subtitle}</color></size>";
        }
    }

    void OnEnable() => RaceEvents.OnRaceStateChanged += OnState;
    void OnDisable() => RaceEvents.OnRaceStateChanged -= OnState;
    void OnState(GameLoop.RunState s)
    {
        if (panelRoot != null) panelRoot.SetActive(s == GameLoop.RunState.Ready);
    }
}
