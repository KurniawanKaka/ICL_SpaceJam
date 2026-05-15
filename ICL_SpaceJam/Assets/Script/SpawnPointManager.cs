// SpawnPointManager.cs
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class SpawnPointManager : MonoBehaviour
{
    public static SpawnPointManager Instance { get; private set; }

    [SerializeField] private List<Transform> spawnPoints;
    [SerializeField] private float minDistanceFromGhost = 3f;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    // Kembalikan spawn point yang aman dari semua ghost aktif
    public Transform GetSafeSpawnPoint(List<Vector3> ghostPositions)
    {
        // Urutkan spawn point dari yang paling jauh dari semua ghost
        var sorted = spawnPoints
            .OrderByDescending(sp => GetMinDistanceToGhosts(sp.position, ghostPositions))
            .ToList();

        // Ambil yang paling aman
        Transform best = sorted.First();

        // Kalau jaraknya masih terlalu dekat, tetap pakai yang terbaik
        // (tidak ada pilihan lain)
        float bestDist = GetMinDistanceToGhosts(best.position, ghostPositions);
        if (bestDist < minDistanceFromGhost)
            Debug.LogWarning("[SpawnPoint] Semua titik dekat dengan ghost, pakai yang terjauh.");

        return best;
    }

    private float GetMinDistanceToGhosts(Vector3 point, List<Vector3> ghostPositions)
    {
        if (ghostPositions == null || ghostPositions.Count == 0)
            return float.MaxValue; // tidak ada ghost = semua titik aman

        return ghostPositions.Min(gp => Vector3.Distance(point, gp));
    }
}