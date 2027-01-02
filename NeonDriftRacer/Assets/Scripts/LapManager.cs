using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Manages ordered sector checkpoints, lap counting, lap timing, and RaceEvents broadcasts.
/// </summary>
public class LapManager : MonoBehaviour
{
    public int totalCheckpoints = 6;
    public int totalLaps = 3;
    public float targetLapTime = 45f;

    [Header("Events")]
    public UnityEvent<int> onLapComplete;
    public UnityEvent<int> onCheckpointHit;
    public UnityEvent onRaceFinish;

    public int CurrentLap { get; private set; } = 1;
    public int NextCheckpoint => validator != null ? validator.CurrentCheckpoint : 0;
    public float LapTime { get; private set; }
    public float TotalTime { get; private set; }
    public float BestLapTime { get; private set; } = float.MaxValue;
    public bool RaceFinished { get; private set; }

    bool raceStarted;
    LapCheckpointValidator validator;

    public void StartRace()
    {
        validator = new LapCheckpointValidator(totalCheckpoints);
        CurrentLap = 1;
        LapTime = 0f;
        TotalTime = 0f;
        BestLapTime = float.MaxValue;
        RaceFinished = false;
        raceStarted = true;
    }

    void Update()
    {
        if (!raceStarted || RaceFinished) return;
        float dt = Time.deltaTime;
        LapTime += dt;
        TotalTime += dt;
    }

    public void OnCheckpoint(int index)
    {
        if (!raceStarted || RaceFinished || validator == null) return;
        if (!validator.TryAdvance(index, out bool lapDone)) return;

        onCheckpointHit?.Invoke(index);
        RaceEvents.RaiseCheckpointPassed(index);

        if (lapDone)
        {
            if (LapTime < BestLapTime) BestLapTime = LapTime;
            onLapComplete?.Invoke(CurrentLap);
            RaceEvents.RaiseLapCompleted(CurrentLap, LapTime);

            CurrentLap++;
            LapTime = 0f;

            if (CurrentLap > totalLaps)
            {
                RaceFinished = true;
                onRaceFinish?.Invoke();
            }
            else if (CurrentLap == totalLaps)
            {
                RaceEvents.RaiseToast("FINAL LAP!", Palette.CurbRed);
            }
            else
            {
                RaceEvents.RaiseToast($"LAP {CurrentLap}!", Palette.ScoreGold);
            }
        }
    }
}
