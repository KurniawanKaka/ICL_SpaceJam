// GameStatistics.cs
using UnityEngine;
using System;
using System.Collections.Generic;

public class GameStatistics : MonoBehaviour
{
    public static GameStatistics Instance { get; private set; }

    // Data yang dicatat
    public int CurrentPhase        { get; private set; } = 1;
    public float TotalPlayTime     { get; private set; }
    public int TotalMissionsCompleted { get; private set; }

    // Catat berapa kali tiap misi diselesaikan
    // key = nama misi, value = jumlah selesai
    public Dictionary<string, int> MissionCompletionCount { get; private set; } = new();

    private float _sessionStartTime;
    private bool  _isTracking;

    // ----------------------------------------------------------------

   void Awake()
{
    if (Instance != null) { Destroy(gameObject); return; }
    Instance = this;
    DontDestroyOnLoad(gameObject); // ← tambah ini
}

    // ----------------------------------------------------------------
    // PUBLIC API
    // ----------------------------------------------------------------

    public void StartTracking()
    {
        _sessionStartTime = Time.realtimeSinceStartup;
        _isTracking       = true;
        CurrentPhase      = 1;
        TotalMissionsCompleted = 0;
        MissionCompletionCount.Clear();
    }

    public void StopTracking()
    {
        if (!_isTracking) return;
        TotalPlayTime = Time.realtimeSinceStartup - _sessionStartTime;
        _isTracking   = false;
    }

    // Dipanggil MissionManager setiap kali satu misi selesai
    public void RecordMissionCompleted(string missionName)
    {
        TotalMissionsCompleted++;

        if (MissionCompletionCount.ContainsKey(missionName))
            MissionCompletionCount[missionName]++;
        else
            MissionCompletionCount[missionName] = 1;
    }

    // Dipanggil GameManager saat fase naik
    public void RecordPhaseAdvanced(int phase)
    {
        CurrentPhase = phase;
    }

    // Format waktu jadi "MM:SS"
    public string GetFormattedTime()
    {
        int minutes = Mathf.FloorToInt(TotalPlayTime / 60f);
        int seconds = Mathf.FloorToInt(TotalPlayTime % 60f);
        return $"{minutes:00}:{seconds:00}";
    }
}