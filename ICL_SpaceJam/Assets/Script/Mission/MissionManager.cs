// MissionManager.cs
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class MissionManager : MonoBehaviour
{
    public static MissionManager Instance { get; private set; }

    [SerializeField] private List<MonoBehaviour> missionObjects;

    private List<IMission> _allMissions = new();
    private List<IMission> _activeMissions = new();  // misi yang aktif di fase ini
    private int _completedCount;
    private int _currentPhase = 0;  // bertambah setiap kali misi selesai semua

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
    }

    // Dipanggil GameManager saat fase baru dimulai
    public void ActivateMissionsForCurrentPhase()
    {
        _completedCount = 0;
        _activeMissions.Clear();

        // Jumlah misi aktif = fase saat ini + 1
        // Fase 0 → 1 misi, Fase 1 → 2 misi, dst
        int missionCount = Mathf.Min(_currentPhase + 1, _allMissions.Count);

        for (int i = 0; i < missionCount; i++)
        {
            var mission = _allMissions[i];
            _activeMissions.Add(mission);
            mission.Activate();
            mission.OnCompleted += HandleMissionCompleted;
        }

        // Nonaktifkan misi yang belum waktunya muncul
        for (int i = missionCount; i < _allMissions.Count; i++)
            _allMissions[i].Deactivate();

        Debug.Log($"[MissionManager] Fase {_currentPhase + 1}: " +
                  $"{missionCount} misi aktif");
    }

    public void DeactivateAllMissions()
    {
        foreach (var mission in _activeMissions)
        {
            mission.Deactivate();
            mission.OnCompleted -= HandleMissionCompleted;
        }

        _activeMissions.Clear();
    }

    private void HandleMissionCompleted(IMission mission)
    {
        _completedCount++;
        Debug.Log($"[MissionManager] '{mission.MissionName}' selesai " +
                  $"({_completedCount}/{_activeMissions.Count})");

        if (_completedCount >= _activeMissions.Count)
        {
            DeactivateAllMissions();

            // Advance fase sebelum lapor ke GameManager
            // sehingga fase berikutnya sudah benar
            _currentPhase++;

            GameManager.Instance.OnMissionComplete();
        }
    }

    public bool IsAllMissionsUnlocked => _currentPhase >= _allMissions.Count;

    public int CurrentPhase      => _currentPhase;
    public int TotalMissions     => _allMissions.Count;
    public int ActiveMissionCount => _activeMissions.Count;
    public int CompletedCount    => _completedCount;
}