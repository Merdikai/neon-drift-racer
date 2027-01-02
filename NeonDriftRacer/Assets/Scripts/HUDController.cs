using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// App Store-grade In-Race HUD:
/// Position (1st/4), Lap, Timers, Drift Score, Speedometer, Nitro Bar, Combo Pop & Toasts.
/// </summary>
public class HUDController : MonoBehaviour
{
    [Header("References")]
    public DriftCarController car;
    public LapManager lapManager;
    public GameLoop gameLoop;
    public TrackWaypoints trackWaypoints;
    public DriftScoreManager scoreManager;
    public RacePositionTracker positionTracker;
    public NitroSystem nitroSystem;

    [Header("UI Elements")]
    public GameObject hudGroup;
    public TextMeshProUGUI rankText;
    public TextMeshProUGUI speedText;
    public Image speedBarFill;
    public Image nitroBarFill;
    public TextMeshProUGUI lapText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI bestLapText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI driftText;
    public TextMeshProUGUI countdownText;
    public TextMeshProUGUI toastText;
    public TextMeshProUGUI messageText;

    float toastTimer;

    void Start()
    {
        if (car == null) car = FindAnyObjectByType<DriftCarController>();
        if (lapManager == null) lapManager = FindAnyObjectByType<LapManager>();
        if (gameLoop == null) gameLoop = FindAnyObjectByType<GameLoop>();
        if (scoreManager == null) scoreManager = FindAnyObjectByType<DriftScoreManager>();
        if (positionTracker == null) positionTracker = FindAnyObjectByType<RacePositionTracker>();
        if (nitroSystem == null && car != null) nitroSystem = car.GetComponent<NitroSystem>();
    }

    void OnEnable()
    {
        RaceEvents.OnToastMessage += ShowToast;
        RaceEvents.OnRaceStateChanged += OnState;
    }

    void OnDisable()
    {
        RaceEvents.OnToastMessage -= ShowToast;
        RaceEvents.OnRaceStateChanged -= OnState;
    }

    void OnState(GameLoop.RunState s)
    {
        if (hudGroup != null)
            hudGroup.SetActive(s == GameLoop.RunState.Running || s == GameLoop.RunState.Countdown);
    }

    void ShowToast(string msg, Color col)
    {
        if (toastText == null) return;
        toastText.text = msg;
        toastText.color = col;
        toastText.gameObject.SetActive(true);
        toastTimer = 2.0f;
    }

    void Update()
    {
        if (car == null || lapManager == null || gameLoop == null) return;

        // Rank
        if (rankText && positionTracker != null)
        {
            int r = positionTracker.PlayerRank;
            string sfx = r == 1 ? "ST" : (r == 2 ? "ND" : (r == 3 ? "RD" : "TH"));
            rankText.text = $"{r}<size=55%>{sfx}</size> <size=42%><color=#B6C2D9>/ {positionTracker.TotalRacers}</color></size>";
        }

        // Speed & Bars
        float absSpeed = Mathf.Abs(car.Speed);
        if (speedText) speedText.text = $"{absSpeed * 3.6f:F0}<size=42%> KM/H</size>";

        if (speedBarFill)
        {
            float n = Mathf.Clamp01(absSpeed / (car.maxSpeed * 1.32f));
            speedBarFill.fillAmount = n;
            speedBarFill.color = car.IsBoosting
                ? Palette.ScoreGold
                : Color.Lerp(Palette.NeonCyan, Palette.CurbRed, n);
        }

        if (nitroBarFill && nitroSystem != null)
        {
            nitroBarFill.fillAmount = nitroSystem.Normalized;
            nitroBarFill.color = nitroSystem.IsFiring ? Palette.CurbRed : Palette.ScoreGold;
        }

        // Lap & Timers
        if (lapText) lapText.text = $"LAP {lapManager.CurrentLap}/{lapManager.totalLaps}";
        if (timerText) timerText.text = Fmt(lapManager.LapTime);
        if (bestLapText)
            bestLapText.text = lapManager.BestLapTime < float.MaxValue ? $"BEST {Fmt(lapManager.BestLapTime)}" : "BEST --:--.---";

        if (scoreText && scoreManager != null)
            scoreText.text = $"SCORE {scoreManager.TotalScore:N0}";

        // Live Drift Combo Badge
        if (driftText && scoreManager != null)
        {
            if (scoreManager.CurrentDriftPoints > 25)
            {
                driftText.gameObject.SetActive(true);
                driftText.text = $"DRIFT  x{scoreManager.CurrentMultiplier:F1}\n<size=68%>+{scoreManager.CurrentDriftPoints:N0}</size>";
                driftText.color = Color.Lerp(Palette.NeonCyan, Palette.ScoreGold, (scoreManager.CurrentMultiplier - 1f) / 4f);
                driftText.transform.localScale = Vector3.one * (1f + Mathf.Sin(Time.time * 12f) * 0.045f);
            }
            else
            {
                driftText.gameObject.SetActive(false);
            }
        }

        // Countdown
        if (countdownText)
        {
            if (gameLoop.State == GameLoop.RunState.Countdown)
            {
                countdownText.gameObject.SetActive(true);
                int t = Mathf.CeilToInt(gameLoop.CountdownTimer);
                countdownText.text = t > 0 ? t.ToString() : "GO!";
                countdownText.color = t > 0 ? Palette.ScoreGold : Palette.FestivalLime;
            }
            else
            {
                countdownText.gameObject.SetActive(false);
            }
        }

        // Toast decay
        if (toastText && toastTimer > 0f)
        {
            toastTimer -= Time.deltaTime;
            if (toastTimer <= 0f) toastText.gameObject.SetActive(false);
        }
    }

    string Fmt(float t) => $"{(int)(t / 60f):D2}:{(t % 60f):06.3F}";
}
