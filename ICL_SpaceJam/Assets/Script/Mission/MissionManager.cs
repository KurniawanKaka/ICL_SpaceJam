// MissionManager.cs
using UnityEngine;
using System.Collections.Generic;
using System.Linq;


public class MissionManager : MonoBehaviour
{
    public static MissionManager Instance { get; private set; }

    [SerializeField] private List<MonoBehaviour> missionObjects;
   

    [Header("Settings")]
    [SerializeField] private int  baseMissionsPerPhase  = 3;
    [SerializeField] private int  missionsAddedInterval = 2;
    [SerializeField] private int  phaseIntervalToAdd    = 3;
    [SerializeField] private int  maxMissions           = 15;
    [SerializeField] private float bonusTimePerMission = 15f;

    private List<IMission> _allMissions    = new();
    private List<IMission> _activeMissions = new();
    private List<IMission> _unlockedPool   = new();
    private int _completedCount;
    private int _currentPhase;

    // Lacak ID indicator per misi
  

    // ----------------------------------------------------------------

    void Awake()
{
    if (Instance != null) { Destroy(gameObject); return; }
    Instance = this;

    foreach (var obj in missionObjects)
    {
        if (obj is IMission mission)
            _allMissions.Add(mission);
        else
            Debug.LogWarning($"{obj.name} tidak implement IMission!");
    }

    foreach (var mission in _allMissions)
        mission.Deactivate();

    // Unlock semua misi dari awal
    foreach (var mission in _allMissions)
        _unlockedPool.Add(mission);
}

    // ----------------------------------------------------------------
    // PUBLIC API
    // ----------------------------------------------------------------

    public void ActivateMissionsForCurrentPhase()
{
    _completedCount = 0;
    _activeMissions.Clear();

    // Hitung berapa misi yang aktif di phase ini
    // Phase 0-2 → baseMissionsPerPhase (3)
    // Phase 3-5 → baseMissionsPerPhase + missionsAddedInterval (5)
    // Phase 6-8 → baseMissionsPerPhase + missionsAddedInterval*2 (7)
    // dst maksimal maxMissions
    int timesAdded   = _currentPhase / phaseIntervalToAdd;
    int missionCount = Mathf.Min(
        baseMissionsPerPhase + (timesAdded * missionsAddedInterval),
        maxMissions
    );

    // Acak semua misi lalu ambil sejumlah missionCount
    List<IMission> candidates = new List<IMission>(_unlockedPool);
    Shuffle(candidates);

    int count = Mathf.Min(missionCount, candidates.Count);
    for (int i = 0; i < count; i++)
    {
        _activeMissions.Add(candidates[i]);
        candidates[i].Activate();
        candidates[i].OnCompleted += HandleMissionCompleted;
        RegisterIndicator(candidates[i]);
    }

    foreach (var mission in _allMissions)
        if (!_activeMissions.Contains(mission))
            mission.Deactivate();

    Debug.Log($"[MissionManager] Phase {_currentPhase + 1}: " +
              $"{_activeMissions.Count} misi aktif (timesAdded: {timesAdded})");
}

    public void DeactivateAllMissions()
    {
        // Hapus semua indicator
        foreach (var mission in _activeMissions)
        {
            mission.Deactivate();
            mission.OnCompleted -= HandleMissionCompleted;
            RemoveIndicator(mission);
        }

        _activeMissions.Clear();
    }

    public void AdvancePhase() => _currentPhase++;

   public float GetBonusTime()
{
    // Sama dengan logika misi — setiap N phase tambah waktu
    int timesAdded = _currentPhase / phaseIntervalToAdd;
    return timesAdded * missionsAddedInterval * bonusTimePerMission;
}
    

    public int CurrentPhase         => _currentPhase;
    public int ActiveMissionCount   => _activeMissions.Count;
    public int CompletedCount       => _completedCount;
    public int UnlockedMissionCount => _unlockedPool.Count;

    // ----------------------------------------------------------------
    // PRIVATE
    // ----------------------------------------------------------------

    void RegisterIndicator(IMission mission)
{
    Debug.Log($"[MissionManager] RegisterIndicator dipanggil: {mission.MissionName}");
    Debug.Log($"[MissionManager] MissionIndicator.Instance null: {MissionIndicator.Instance == null}");

    var mono = mission as MonoBehaviour;
    if (mono == null)
    {
        Debug.LogError("[MissionManager] mono null!");
        return;
    }

    MissionIndicator.Instance?.AddIndicator(mono.transform);
}

    void RemoveIndicator(IMission mission)
{
    var mono = mission as MonoBehaviour;
    if (mono == null) return;

    MissionIndicator.Instance.RemoveIndicator(mono.transform);
}

    void HandleMissionCompleted(IMission mission)
    {
        AudioManager.Instance.Play(AudioManager.SFXType.MissionComplete);
        _completedCount++;
        GameStatistics.Instance.RecordMissionCompleted(mission.MissionName);

        // Hapus indicator misi yang selesai
        RemoveIndicator(mission);

        Debug.Log($"[MissionManager] '{mission.MissionName}' selesai " +
                  $"({_completedCount}/{_activeMissions.Count})");

        if (_completedCount >= _activeMissions.Count)
        {
            DeactivateAllMissions();
            AdvancePhase();
            GameManager.Instance.OnMissionComplete();
        }
    }

    void UnlockMissions(int count)
    {
        List<IMission> locked = _allMissions
            .Where(m => !_unlockedPool.Contains(m))
            .ToList();

        if (locked.Count == 0)
        {
            Debug.Log("[MissionManager] Semua misi sudah di-unlock");
            return;
        }

        Shuffle(locked);

        int toUnlock = Mathf.Min(count, locked.Count,
                                 maxMissions - _unlockedPool.Count);

        for (int i = 0; i < toUnlock; i++)
        {
            _unlockedPool.Add(locked[i]);
            Debug.Log($"[MissionManager] Misi baru di-unlock: {locked[i].MissionName}");
        }
    }

    void Shuffle(List<IMission> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j   = Random.Range(0, i + 1);
            var tmp = list[i];
            list[i] = list[j];
            list[j] = tmp;
        }
    }
}