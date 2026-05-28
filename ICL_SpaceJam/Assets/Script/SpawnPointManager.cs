// SpawnPointManager.cs
using UnityEngine;
using System.Collections.Generic;

public class SpawnPointManager : MonoBehaviour
{
    public static SpawnPointManager Instance { get; private set; }

    [Header("Area Spawn")]
    [SerializeField] private List<BoxCollider> spawnAreas;        // drag semua area di sini
    [SerializeField] private float minDistanceFromGhost = 3f;
    [SerializeField] private int maxAttempts = 20;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    // ----------------------------------------------------------------
    // PUBLIC API
    // ----------------------------------------------------------------

    public Vector3 GetSafeSpawnPosition(List<Vector3> ghostPositions)
    {
        // Tidak ada ghost — pilih area random, posisi random
        if (ghostPositions == null || ghostPositions.Count == 0)
            return GetRandomPositionInArea(GetRandomArea());

        // Pilih area yang paling jauh dari semua ghost
        BoxCollider bestArea = GetSafestArea(ghostPositions);

        Vector3 bestPosition = GetRandomPositionInArea(bestArea);
        float   bestDistance = GetMinDistanceToGhosts(bestPosition, ghostPositions);

        // Coba beberapa kali di dalam area terpilih
        for (int i = 0; i < maxAttempts; i++)
        {
            Vector3 candidate = GetRandomPositionInArea(bestArea);
            float   distance  = GetMinDistanceToGhosts(candidate, ghostPositions);

            if (distance >= minDistanceFromGhost)
            {
                Debug.Log($"[SpawnPoint] Posisi aman di area '{bestArea.name}', " +
                          $"percobaan ke-{i + 1}");
                return candidate;
            }

            if (distance > bestDistance)
            {
                bestDistance = distance;
                bestPosition = candidate;
            }
        }

        // Semua percobaan gagal — pakai posisi terbaik yang ditemukan
        Debug.LogWarning($"[SpawnPoint] Tidak ada posisi aman, pakai yang terjauh.");
        return bestPosition;
    }

    // ----------------------------------------------------------------
    // PRIVATE
    // ----------------------------------------------------------------

    // Pilih area yang tengahnya paling jauh dari semua ghost
    BoxCollider GetSafestArea(List<Vector3> ghostPositions)
    {
        BoxCollider safest      = spawnAreas[0];
        float       bestDist    = 0f;

        foreach (var area in spawnAreas)
        {
            float dist = GetMinDistanceToGhosts(area.bounds.center, ghostPositions);
            if (dist > bestDist)
            {
                bestDist = dist;
                safest   = area;
            }
        }

        return safest;
    }

    BoxCollider GetRandomArea()
    {
        return spawnAreas[Random.Range(0, spawnAreas.Count)];
    }

    Vector3 GetRandomPositionInArea(BoxCollider area)
    {
        Bounds bounds = area.bounds;

        float x = Random.Range(bounds.min.x, bounds.max.x);
        float z = Random.Range(bounds.min.z, bounds.max.z);
        float y = bounds.min.y;

        return new Vector3(x, y, z);
    }

    float GetMinDistanceToGhosts(Vector3 point, List<Vector3> ghostPositions)
    {
        if (ghostPositions == null || ghostPositions.Count == 0)
            return float.MaxValue;

        float minDist = float.MaxValue;
        foreach (var gp in ghostPositions)
        {
            float dist = Vector3.Distance(point, gp);
            if (dist < minDist) minDist = dist;
        }

        return minDist;
    }

    // Visualisasi semua area di Scene View
    void OnDrawGizmos()
    {
        if (spawnAreas == null) return;

        foreach (var area in spawnAreas)
        {
            if (area == null) continue;
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(area.bounds.center, area.bounds.size);
        }
    }
}