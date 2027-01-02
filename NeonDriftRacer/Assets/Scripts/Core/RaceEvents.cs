using System;

/// <summary>
/// Decoupled global event bus for motorsport race communication.
/// Keeps UI, audio, crowd, celebration VFX, and race logic cleanly separated.
/// </summary>
public static class RaceEvents
{
    public static event Action<GameLoop.RunState> OnRaceStateChanged;
    public static event Action<int> OnCountdownTick;
    public static event Action<int> OnCheckpointPassed;
    public static event Action<int, float> OnLapCompleted;
    public static event Action<int, float> OnDriftBanked;
    public static event Action OnBoostTriggered;
    public static event Action<float> OnWallImpact;
    public static event Action<int, float> OnRaceFinished;
    public static event Action<float> OnCrowdCheer;
    public static event Action<string, UnityEngine.Color> OnToastMessage;
    public static event Action<int> OnLiveryChanged;
    public static event Action<int> OnTuningChanged;

    public static void RaiseRaceStateChanged(GameLoop.RunState state) => OnRaceStateChanged?.Invoke(state);
    public static void RaiseCountdownTick(int tick) => OnCountdownTick?.Invoke(tick);
    public static void RaiseCheckpointPassed(int index) => OnCheckpointPassed?.Invoke(index);
    public static void RaiseLapCompleted(int lap, float lapTime) => OnLapCompleted?.Invoke(lap, lapTime);
    public static void RaiseDriftBanked(int points, float mult) => OnDriftBanked?.Invoke(points, mult);
    public static void RaiseBoostTriggered() => OnBoostTriggered?.Invoke();
    public static void RaiseWallImpact(float intensity) => OnWallImpact?.Invoke(intensity);
    public static void RaiseRaceFinished(int rank, float totalTime) => OnRaceFinished?.Invoke(rank, totalTime);
    public static void RaiseCrowdCheer(float intensity) => OnCrowdCheer?.Invoke(intensity);
    public static void RaiseToast(string msg, UnityEngine.Color col) => OnToastMessage?.Invoke(msg, col);
    public static void RaiseLiveryChanged(int index) => OnLiveryChanged?.Invoke(index);
    public static void RaiseTuningChanged(int index) => OnTuningChanged?.Invoke(index);

    public static void ClearAll()
    {
        OnRaceStateChanged = null;
        OnCountdownTick = null;
        OnCheckpointPassed = null;
        OnLapCompleted = null;
        OnDriftBanked = null;
        OnBoostTriggered = null;
        OnWallImpact = null;
        OnRaceFinished = null;
        OnCrowdCheer = null;
        OnToastMessage = null;
        OnLiveryChanged = null;
        OnTuningChanged = null;
    }
}
