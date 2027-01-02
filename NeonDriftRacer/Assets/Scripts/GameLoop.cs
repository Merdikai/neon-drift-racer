using UnityEngine;
using UnityEngine.Events;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Game state machine: Ready -> Countdown -> Running -> Won/Lost/Paused.
/// Coordinates player car lock, AI rival release, and RaceEvents.
/// </summary>
public class GameLoop : MonoBehaviour
{
    public enum RunState { Ready, Countdown, Running, Won, Lost, Paused }

    public float countdownDuration = 3f;
    public float maxRaceTime = 300f;

    [Header("References")]
    public DriftCarController car;
    public LapManager lapManager;

    [Header("Events")]
    public UnityEvent onCountdownStart;
    public UnityEvent<int> onCountdownTick;
    public UnityEvent onRaceStart;
    public UnityEvent onWin;
    public UnityEvent onLose;
    public UnityEvent<RunState> onStateChange;

    public RunState State { get; private set; } = RunState.Ready;
    public float CountdownTimer { get; private set; }

    RunState stateBeforePause;
    int lastTick = -1;

    void Start()
    {
        if (car == null) car = FindAnyObjectByType<DriftCarController>();
        if (lapManager == null) lapManager = FindAnyObjectByType<LapManager>();
        if (lapManager != null) lapManager.onRaceFinish.AddListener(OnRaceFinished);
        SetState(RunState.Ready);
    }

    void Update()
    {
        bool escapePressed = false;
        bool enterPressed = false;

#if ENABLE_INPUT_SYSTEM
        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.escapeKey.wasPressedThisFrame) escapePressed = true;
            if (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame) enterPressed = true;
        }
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        if (!escapePressed && Input.GetKeyDown(KeyCode.Escape)) escapePressed = true;
        if (!enterPressed && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))) enterPressed = true;
#endif

        if (escapePressed)
        {
            if (State == RunState.Paused) Resume();
            else if (State == RunState.Running) Pause();
        }

        if (State == RunState.Ready && enterPressed)
            StartCountdown();

        if (State == RunState.Countdown)
        {
            CountdownTimer -= Time.deltaTime;
            int tick = Mathf.CeilToInt(CountdownTimer);
            if (tick != lastTick)
            {
                lastTick = tick;
                onCountdownTick?.Invoke(tick);
                RaceEvents.RaiseCountdownTick(tick);
            }
            if (CountdownTimer <= 0f)
                BeginRace();
        }

        if (State == RunState.Running && lapManager != null && lapManager.TotalTime > maxRaceTime)
        {
            SetState(RunState.Lost);
            onLose?.Invoke();
            RaceEvents.RaiseRaceFinished(4, lapManager.TotalTime);
        }

        if ((State == RunState.Won || State == RunState.Lost) && enterPressed)
            Restart();
    }

    public void StartCountdown()
    {
        CountdownTimer = countdownDuration;
        lastTick = -1;
        if (car != null) car.controlsEnabled = false;
        SetAIActive(false);
        SetState(RunState.Countdown);
        onCountdownStart?.Invoke();
    }

    void BeginRace()
    {
        if (car != null) car.controlsEnabled = true;
        SetAIActive(true);
        SetState(RunState.Running);
        lapManager?.StartRace();
        onRaceStart?.Invoke();
        RaceEvents.RaiseCountdownTick(0);
        RaceEvents.RaiseToast("GO! GO! GO!", Palette.FestivalLime);
    }

    void OnRaceFinished()
    {
        if (car != null) car.controlsEnabled = false;
        SetAIActive(false);
        SetState(RunState.Won);
        onWin?.Invoke();
        var tracker = FindAnyObjectByType<RacePositionTracker>();
        int rank = tracker != null ? tracker.PlayerRank : 1;
        RaceEvents.RaiseRaceFinished(rank, lapManager != null ? lapManager.TotalTime : 0f);
    }

    void SetAIActive(bool active)
    {
        foreach (var ai in StadiumGameBootstrap.ActiveRivals)
            if (ai != null) ai.raceActive = active;
    }

    public void Pause()
    {
        stateBeforePause = State;
        SetState(RunState.Paused);
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        Time.timeScale = 1f;
        SetState(stateBeforePause);
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }

    void SetState(RunState s)
    {
        State = s;
        onStateChange?.Invoke(s);
        RaceEvents.RaiseRaceStateChanged(s);
    }
}
