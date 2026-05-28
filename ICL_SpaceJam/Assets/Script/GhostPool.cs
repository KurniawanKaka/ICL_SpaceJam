// GhostPool.cs — update AddRecording dan SpawnAllGhosts
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class GhostPool : MonoBehaviour
{
    public static GhostPool Instance { get; private set; }

    [Header("Pool Settings")]
    [SerializeField] private GameObject ghostPrefab;
    [SerializeField] private int poolSize    = 10;
    [SerializeField] private int maxActiveNPC = 5; // maksimal NPC aktif sekaligus

    private List<GhostPlayback> _pool           = new();
    private List<GhostPlayback> _activeGhosts   = new();

    // Queue untuk lacak urutan rekaman (FIFO — terlama di depan)
    private Queue<List<GhostFrame>> _recordingQueue = new();

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        InitializePool();
    }

    // ----------------------------------------------------------------
    // PUBLIC API
    // ----------------------------------------------------------------

    public void AddRecording(List<GhostFrame> frames)
    {
        _recordingQueue.Enqueue(new List<GhostFrame>(frames));

        // Kalau sudah melebihi batas, buang yang terlama (FIFO)
        while (_recordingQueue.Count > maxActiveNPC)
        {
            _recordingQueue.Dequeue();
            Debug.Log("[GhostPool] Rekaman terlama dihapus (NPC cap tercapai)");
        }
    }

    public void SpawnAllGhosts()
    {
        ReturnAllToPool();

        foreach (var recording in _recordingQueue)
        {
            var ghost = GetFromPool();
            ghost.gameObject.SetActive(true);
            ghost.Initialize(recording, this);
            _activeGhosts.Add(ghost);
        }

        Debug.Log($"[GhostPool] {_activeGhosts.Count} ghost aktif " +
                  $"dari {_recordingQueue.Count} rekaman");
    }

    public void StartAllGhosts()
    {
        foreach (var ghost in _activeGhosts)
            ghost.StartPlayback();
    }

    public void ReturnToPool(GhostPlayback ghost)
    {
        ghost.gameObject.SetActive(false);
        _activeGhosts.Remove(ghost);
    }

    public void ReturnAllToPool()
    {
        foreach (var ghost in _activeGhosts.ToList())
            ReturnToPool(ghost);
    }

    public void ClearAllRecordings()
    {
        _recordingQueue.Clear();
        ReturnAllToPool();
    }

    public List<Vector3> GetAllGhostStartPositions()
    {
        return _recordingQueue
            .Where(r => r.Count > 0)
            .Select(r => (Vector3)r[0].position)
            .ToList();
    }

    // ----------------------------------------------------------------
    // PRIVATE
    // ----------------------------------------------------------------

    void InitializePool()
    {
        for (int i = 0; i < poolSize; i++)
        {
            var go = Instantiate(ghostPrefab, transform);
            var pb = go.GetComponent<GhostPlayback>();
            go.SetActive(false);
            _pool.Add(pb);
        }
    }

    GhostPlayback GetFromPool()
    {
        var ghost = _pool.FirstOrDefault(g => !g.gameObject.activeSelf);

        if (ghost == null)
        {
            Debug.LogWarning("[GhostPool] Pool habis, menambah ghost baru");
            var go = Instantiate(ghostPrefab, transform);
            ghost  = go.GetComponent<GhostPlayback>();
            _pool.Add(ghost);
        }

        return ghost;
    }
}