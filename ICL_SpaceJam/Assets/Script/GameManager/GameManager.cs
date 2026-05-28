// GameManager.cs
using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("References")]
    [SerializeField] private GhostRecorder ghostRecorder;
    [SerializeField] private MissionManager missionManager;
    [SerializeField] private GhostPool ghostPool;
    [SerializeField] private PhaseUIManager phaseUIManager;
    [SerializeField] private StatisticsPanelUI statisticsPanel;

    [Header("Settings")]
    [SerializeField] private float transitionDuration = 1.5f;
    [SerializeField] private int   maxPhases = 8; // game selesai setelah 5 fase

    public GameState CurrentState { get; private set; } = GameState.Idle;
    public event Action<GameState> OnStateChanged;

    // ----------------------------------------------------------------

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        // Pakai coroutine agar semua script lain selesai Awake/Start dulu
        StartCoroutine(InitGame());
    }

    // ----------------------------------------------------------------
    // PUBLIC API
    // ----------------------------------------------------------------

   public void OnMissionComplete()
{
    if (CurrentState != GameState.MissionActive) return;

    ChangeState(GameState.Transition);
    ghostRecorder.StopRecording();
    ghostPool.AddRecording(ghostRecorder.RecordedFrames);

    // Endless — tidak ada kondisi menang, langsung transition
    StartCoroutine(TransitionRoutine());
}

    public void TriggerFail()
{
    if (CurrentState == GameState.Fail || CurrentState == GameState.Win) return;

    GameStatistics.Instance.StopTracking();
    ghostRecorder.StopRecording();
    ghostPool.ReturnAllToPool();
    AudioManager.Instance.StopTimerWarning();
    AudioManager.Instance.Play(AudioManager.SFXType.GameOver);
    missionManager.DeactivateAllMissions();
    MissionIndicator.Instance.RemoveAllIndicators();
    ChangeState(GameState.Fail);

    phaseUIManager.PlayGameOverSequence(onComplete: () =>
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("LoseScene");
    });
}

    public void TriggerWin()
    {
        ghostRecorder.StopRecording();
        ChangeState(GameState.Win);
    }

    public void StartGame()
{
    StopAllCoroutines();
    ghostPool.ClearAllRecordings();
    ghostPool.ReturnAllToPool();
    missionManager.DeactivateAllMissions();
    ChangeState(GameState.Idle);
    StartCoroutine(InitGame());
}

    // ----------------------------------------------------------------
    // PRIVATE
    // ----------------------------------------------------------------

    // Inisialisasi awal — tunggu 1 frame agar semua script siap
    IEnumerator InitGame()
{
    yield return null;

    GameStatistics.Instance.StartTracking();
    ghostPool.ClearAllRecordings();

    bool introDone = false;
    bool spawnDone = false;

    phaseUIManager.PlayPhaseTransition(
        0,
        onReadyToReset: () =>
        {
            // Spawn ghost + player di balik overlay
            ghostPool.SpawnAllGhosts(); // ← ghost muncul saat masih gelap
            StartCoroutine(ResetAndSpawn(() => spawnDone = true));
        },
        onComplete: () => introDone = true
    );

    yield return new WaitUntil(() => introDone && spawnDone);
    StartMission();
}


   IEnumerator TransitionRoutine()
{
    bool transitionDone = false;
    bool spawnDone      = false;

    GameStatistics.Instance.RecordPhaseAdvanced(missionManager.CurrentPhase);

    phaseUIManager.PlayPhaseTransition(
        missionManager.CurrentPhase,
        onReadyToReset: () =>
        {
            // Spawn ghost + player di balik overlay
            ghostPool.SpawnAllGhosts(); // ← ghost muncul saat masih gelap
            StartCoroutine(ResetAndSpawn(() => spawnDone = true));
        },
        onComplete: () => transitionDone = true
    );

    yield return new WaitUntil(() => transitionDone && spawnDone);
    StartMission();
}

IEnumerator ResetAndSpawn(Action onDone)
{
    yield return StartCoroutine(SpawnPlayerRoutine());
    onDone?.Invoke();
}

    void StartMission()
{
    ghostPool.StartAllGhosts(); // ← ghost mulai bergerak sekarang
    ghostRecorder.StartRecording();
    missionManager.ActivateMissionsForCurrentPhase();
    ChangeState(GameState.MissionActive);
}

    // Pisah spawn ke coroutine agar Rigidbody punya waktu settle
    IEnumerator SpawnPlayerRoutine()
{
    Rigidbody rb = ghostRecorder.GetComponent<Rigidbody>();

    // Reset velocity DULU sebelum kinematic
    rb.linearVelocity  = Vector3.zero;
    rb.angularVelocity = Vector3.zero;

    // Baru set kinematic
    rb.isKinematic = true;

    var ghostPositions = ghostPool.GetAllGhostStartPositions();
    Vector3 safePos    = SpawnPointManager.Instance.GetSafeSpawnPosition(ghostPositions);

    ghostRecorder.transform.position = safePos;

    yield return null;

    rb.isKinematic = false;
}

    void ChangeState(GameState newState)
    {
        CurrentState = newState;
        OnStateChanged?.Invoke(newState);
        Debug.Log($"[GameManager] State: {newState}");
    }
}