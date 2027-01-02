using UnityEngine;
using TMPro;

/// <summary>
/// Celebratory Finish Podium screen showing Medal Trophy, Final Position,
/// Total Time, Best Lap, Drift Score, and Race Again CTA.
/// </summary>
public class FinishPodiumUI : MonoBehaviour
{
    public GameObject panelRoot;
    TextMeshProUGUI medalText;
    TextMeshProUGUI statsText;
    LapManager lapManager;
    DriftScoreManager scoreManager;
    RacePositionTracker posTracker;

    public void Build(Transform canvas, GameLoop loop, LapManager lm, DriftScoreManager sm, RacePositionTracker pt)
    {
        lapManager = lm;
        scoreManager = sm;
        posTracker = pt;

        panelRoot = HUDTheme.CreateCard(canvas, "FinishPodium",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(560f, 420f), Palette.ScoreGold);

        HUDTheme.CreateText(panelRoot.transform, "FinishHeader",
            new Vector2(0.5f, 0.86f), new Vector2(0.5f, 0.86f), Vector2.zero, new Vector2(500f, 58f),
            "RACE COMPLETE!", 46f, Palette.ScoreGold, TextAlignmentOptions.Center);

        medalText = HUDTheme.CreateText(panelRoot.transform, "Medal",
            new Vector2(0.5f, 0.69f), new Vector2(0.5f, 0.69f), Vector2.zero, new Vector2(480f, 50f),
            "1ST PLACE — GOLD TROPHY", 30f, Palette.UIText, TextAlignmentOptions.Center);

        statsText = HUDTheme.CreateText(panelRoot.transform, "Stats",
            new Vector2(0.5f, 0.44f), new Vector2(0.5f, 0.44f), Vector2.zero, new Vector2(480f, 140f),
            "", 24f, Palette.UIMuted, TextAlignmentOptions.Center);

        HUDTheme.CreateButton(panelRoot.transform, "RaceAgainBtn", new Vector2(0.5f, 0.16f), Vector2.zero,
            new Vector2(300f, 62f), "RACE AGAIN", Palette.CurbRed, Color.white, () => loop.Restart());

        panelRoot.transform.parent.gameObject.SetActive(false);
    }

    void OnEnable() => RaceEvents.OnRaceStateChanged += OnState;
    void OnDisable() => RaceEvents.OnRaceStateChanged -= OnState;

    void OnState(GameLoop.RunState s)
    {
        bool show = (s == GameLoop.RunState.Won || s == GameLoop.RunState.Lost);
        if (panelRoot != null && panelRoot.transform.parent != null)
            panelRoot.transform.parent.gameObject.SetActive(show);

        if (show)
        {
            int rank = posTracker != null ? posTracker.PlayerRank : 1;
            string medal = rank == 1 ? "GOLD TROPHY" : (rank == 2 ? "SILVER MEDAL" : (rank == 3 ? "BRONZE MEDAL" : "FINISHER"));
            string suffix = rank == 1 ? "ST" : (rank == 2 ? "ND" : (rank == 3 ? "RD" : "TH"));
            if (medalText != null)
            {
                medalText.text = s == GameLoop.RunState.Won ? $"{rank}{suffix} PLACE — {medal}" : "TIME EXPIRED";
                medalText.color = s == GameLoop.RunState.Won ? Palette.ScoreGold : Palette.CurbRed;
            }
            if (statsText != null && lapManager != null)
            {
                string best = lapManager.BestLapTime < float.MaxValue ? Fmt(lapManager.BestLapTime) : "--:--.---";
                int driftPts = scoreManager != null ? scoreManager.TotalScore : 0;
                statsText.text = $"TOTAL TIME:  <color=#F8FAFC>{Fmt(lapManager.TotalTime)}</color>\n" +
                                 $"BEST LAP:  <color=#FFD54F>{best}</color>\n" +
                                 $"DRIFT SCORE:  <color=#00C2B8>{driftPts:N0}</color>";
            }
        }
    }

    string Fmt(float t) => $"{(int)(t / 60f):D2}:{(t % 60f):06.3F}";
}
