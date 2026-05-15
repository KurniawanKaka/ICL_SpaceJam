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
    [SerializeField] private GameObject ghostPrefab;
    [SerializeField] private Transform playerSpawnPoint;

    [Header("Settings")]
    [SerializeField] private float transitionDuration = 1.5f;
    [SerializeField] private MissionManager missionManager; 
    [SerializeField] private GhostPool ghostPool;

    // State
    public GameState CurrentState { get; private set; } = GameState.Idle;
    public event Action<GameState> OnStateChanged;

    // Ghost pool — menyimpan semua rekaman dari misi-misi sebelumnya
    private List<List<GhostFrame>> _allRecordings = new();
    private List<GhostPlayback> _activeGhosts = new();

    // ----------------------------------------------------------------

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        StartGame();
    }

    // ----------------------------------------------------------------
    // PUBLIC API — dipanggil dari luar (MissionObject, Timer, dll)
    // ----------------------------------------------------------------

    public void StartGame()
    {
        ghostPool.ClearAllRecordings();
        MovePlayerToSpawn();
        StartMission();
    }

    // Dipanggil MissionObject saat player menyelesaikan misi aktif
    public void OnMissionComplete()
    {
        if (CurrentState != GameState.MissionActive) return;

    ChangeState(GameState.Transition);
    ghostRecorder.StopRecording();

    ghostPool.AddRecording(ghostRecorder.RecordedFrames); // ← simpan ke pool

    if (missionManager.IsAllMissionsUnlocked)
    {
        TriggerWin();
        return;
    }

    StartCoroutine(TransitionRoutine());
    }

    // Dipanggil GhostCollisionDetector atau CountdownTimer
    public void TriggerFail()
    {
        if (CurrentState == GameState.Fail || CurrentState == GameState.Win) return;

    ghostRecorder.StopRecording();
    ghostPool.ReturnAllToPool(); // ← kembalikan semua ghost ke pool
    ChangeState(GameState.Fail);
    }

    public void TriggerWin()
    {
        ghostRecorder.StopRecording();
        ChangeState(GameState.Win);
    }

    // ----------------------------------------------------------------
    // PRIVATE
    // ----------------------------------------------------------------

    void StartMission()
    {
        ghostPool.SpawnAllGhosts();                            // ← dari pool
    ghostRecorder.StartRecording();
    missionManager.ActivateMissionsForCurrentPhase();
    ChangeState(GameState.MissionActive);
    }

    IEnumerator TransitionRoutine()
    {
        // Beri jeda sinematik — bisa kamu isi animasi, fade, dll
        yield return new WaitForSeconds(transitionDuration);

        // Reset posisi player untuk misi berikutnya
        MovePlayerToSpawn();

        // Mulai misi berikutnya
        StartMission();
    }


    void MovePlayerToSpawn()
{
    var ghostPositions = ghostPool.GetAllGhostStartPositions();
    Transform safePoint = SpawnPointManager.Instance.GetSafeSpawnPoint(ghostPositions);
    ghostRecorder.transform.position = safePoint.position;
    ghostRecorder.transform.rotation = safePoint.rotation;
}

    void ChangeState(GameState newState)
    {
        CurrentState = newState;
        OnStateChanged?.Invoke(newState);
        Debug.Log($"[GameManager] State: {newState}");
    }
}