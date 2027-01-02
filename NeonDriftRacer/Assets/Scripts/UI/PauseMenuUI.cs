using UnityEngine;
using TMPro;

/// <summary>
/// Clean Pause Menu Overlay with Resume, Restart, and Audio Toggle buttons.
/// </summary>
public class PauseMenuUI : MonoBehaviour
{
    public GameObject panelRoot;

    public void Build(Transform canvas, GameLoop loop)
    {
        panelRoot = HUDTheme.CreateCard(canvas, "PauseMenu",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(400f, 340f), Palette.ScoreGold);

        HUDTheme.CreateText(panelRoot.transform, "PauseTitle",
            new Vector2(0.5f, 0.82f), new Vector2(0.5f, 0.82f), Vector2.zero, new Vector2(340f, 52f),
            "PAUSED", 42f, Palette.UIText, TextAlignmentOptions.Center);

        HUDTheme.CreateButton(panelRoot.transform, "ResumeBtn", new Vector2(0.5f, 0.58f), Vector2.zero,
            new Vector2(280f, 54f), "RESUME", Palette.FestivalLime, Color.white, () => loop.Resume());

        HUDTheme.CreateButton(panelRoot.transform, "RestartBtn", new Vector2(0.5f, 0.38f), Vector2.zero,
            new Vector2(280f, 54f), "RESTART RACE", Palette.RoyalBlue, Color.white, () => loop.Restart());

        HUDTheme.CreateButton(panelRoot.transform, "MuteBtn", new Vector2(0.5f, 0.18f), Vector2.zero,
            new Vector2(280f, 48f), "TOGGLE AUDIO (M)", Palette.CarAccent, Palette.UIText, () => {
                GarageState.MusicMuted = !GarageState.MusicMuted;
            });

        panelRoot.transform.parent.gameObject.SetActive(false);
    }

    void OnEnable() => RaceEvents.OnRaceStateChanged += OnState;
    void OnDisable() => RaceEvents.OnRaceStateChanged -= OnState;

    void OnState(GameLoop.RunState s)
    {
        if (panelRoot != null && panelRoot.transform.parent != null)
            panelRoot.transform.parent.gameObject.SetActive(s == GameLoop.RunState.Paused);
    }
}
