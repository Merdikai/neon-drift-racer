using UnityEngine;

/// <summary>
/// Tracks live drift score, combo multiplier, best drift, and banks points cleanly
/// when the player straightens out after a slide.
/// </summary>
public class DriftScoreManager : MonoBehaviour
{
    public DriftCarController car;
    public int TotalScore { get; private set; }
    public int CurrentDriftPoints { get; private set; }
    public float CurrentMultiplier { get; private set; } = 1f;
    public int BestDrift { get; private set; }

    float decayTimer;

    void Start()
    {
        if (car == null) car = FindAnyObjectByType<DriftCarController>();
    }

    public void ResetScores()
    {
        TotalScore = 0;
        CurrentDriftPoints = 0;
        CurrentMultiplier = 1f;
        BestDrift = 0;
    }

    void Update()
    {
        if (car == null) return;

        if (car.IsDrifting && Mathf.Abs(car.Speed) > 8f)
        {
            float pts = (Mathf.Abs(car.DriftAngle) * 14f + Mathf.Abs(car.Speed) * 5f) * Time.deltaTime;
            CurrentDriftPoints += Mathf.RoundToInt(pts);
            CurrentMultiplier = Mathf.Min(5f, CurrentMultiplier + 0.55f * Time.deltaTime);
            decayTimer = 0.85f;
        }
        else if (CurrentDriftPoints > 0)
        {
            decayTimer -= Time.deltaTime;
            if (decayTimer <= 0f)
            {
                int banked = Mathf.RoundToInt(CurrentDriftPoints * CurrentMultiplier);
                TotalScore += banked;
                if (banked > BestDrift) BestDrift = banked;
                if (banked >= 200)
                {
                    RaceEvents.RaiseDriftBanked(banked, CurrentMultiplier);
                    if (banked >= 1500)
                        RaceEvents.RaiseToast($"INSANE DRIFT +{banked:N0}!", Palette.ScoreGold);
                    else if (banked >= 600)
                        RaceEvents.RaiseToast($"GREAT DRIFT +{banked:N0}", Palette.NeonCyan);
                }
                CurrentDriftPoints = 0;
                CurrentMultiplier = 1f;
            }
        }
    }
}
