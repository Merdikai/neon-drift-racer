using UnityEngine;

/// <summary>
/// Ordered sector checkpoint validator to prevent lap skipping and compute fair lap progress.
/// </summary>
public class LapCheckpointValidator
{
    public int TotalCheckpoints { get; }
    public int CurrentCheckpoint { get; private set; }
    public int CompletedLaps { get; private set; }

    public LapCheckpointValidator(int totalCheckpoints = 6)
    {
        TotalCheckpoints = Mathf.Max(2, totalCheckpoints);
        Reset();
    }

    public void Reset()
    {
        CurrentCheckpoint = 0;
        CompletedLaps = 0;
    }

    public bool TryAdvance(int checkpointIndex, out bool lapCompleted)
    {
        lapCompleted = false;
        if (checkpointIndex != CurrentCheckpoint)
            return false;

        CurrentCheckpoint++;
        if (CurrentCheckpoint >= TotalCheckpoints)
        {
            CurrentCheckpoint = 0;
            CompletedLaps++;
            lapCompleted = true;
        }
        return true;
    }
}
