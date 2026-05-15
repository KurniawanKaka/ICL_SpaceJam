// GhostPool.cs
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class GhostPool : MonoBehaviour
{
    public static GhostPool Instance { get; private set; }

    [Header("Pool Settings")]
    [SerializeField] private GameObject ghostPrefab;
    [SerializeField] private int poolSize = 10; // siapkan 10 ghost di awal

    // Pool — semua ghost yang sudah disiapkan
    private List<GhostPlayback> _pool = new();

    // Ghost yang sedang aktif dipakai
    private List<GhostPlayback> _activeGhosts = new();

    // Semua rekaman dari misi-misi sebelumnya
    private List<List<GhostFrame>> _allRecordings = new();

    // ----------------------------------------------------------------

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;

        InitializePool();
    }

    // ----------------------------------------------------------------
    // POOL MANAGEMENT
    // ----------------------------------------------------------------

    // Dipanggil sekali saat game mulai — buat semua ghost sekaligus
    private void InitializePool()
    {
        for (int i = 0; i < poolSize; i++)
        {
            var go = Instantiate(ghostPrefab, transform); // taruh sebagai child
            var pb = go.GetComponent<GhostPlayback>();
            go.SetActive(false); // sembunyikan dulu
            _pool.Add(pb);
        }

        Debug.Log($"[GhostPool] Pool siap: {poolSize} ghost");
    }

    // Ambil satu ghost dari pool
    // Kalau pool habis, buat ghost baru (expand otomatis)
    private GhostPlayback GetFromPool()
    {
        // Cari ghost yang sedang tidak dipakai
        var ghost = _pool.FirstOrDefault(g => !g.gameObject.activeSelf);

        if (ghost == null)
        {
            // Pool habis — expand
            Debug.LogWarning("[GhostPool] Pool habis, menambah ghost baru");
            var go = Instantiate(ghostPrefab, transform);
            ghost  = go.GetComponent<GhostPlayback>();
            _pool.Add(ghost);
        }

        return ghost;
    }

    // Kembalikan ghost ke pool (bukan destroy, hanya sembunyikan)
    public void ReturnToPool(GhostPlayback ghost)
    {
        ghost.gameObject.SetActive(false);
        _activeGhosts.Remove(ghost);
    }

    // ----------------------------------------------------------------
    // PUBLIC API — dipanggil GameManager
    // ----------------------------------------------------------------

    public void AddRecording(List<GhostFrame> frames)
    {
        _allRecordings.Add(new List<GhostFrame>(frames));
    }

    public void SpawnAllGhosts()
    {
        ReturnAllToPool(); // kembalikan dulu yang aktif

        foreach (var recording in _allRecordings)
        {
            var ghost = GetFromPool();
            ghost.gameObject.SetActive(true);
            ghost.Initialize(recording, this); // passing reference pool
            _activeGhosts.Add(ghost);
        }

        Debug.Log($"[GhostPool] {_activeGhosts.Count} ghost aktif");
    }

    public void ReturnAllToPool()
    {
        // Pakai salinan list karena ReturnToPool memodifikasi _activeGhosts
        foreach (var ghost in _activeGhosts.ToList())
            ReturnToPool(ghost);
    }

    public void ClearAllRecordings()
    {
        _allRecordings.Clear();
        ReturnAllToPool();
    }

    // Ambil posisi awal semua rekaman (untuk SpawnPointManager)
    public List<Vector3> GetAllGhostStartPositions()
    {
        return _allRecordings
            .Where(r => r.Count > 0)
            .Select(r => (Vector3)r[0].position)
            .ToList();
    }
}