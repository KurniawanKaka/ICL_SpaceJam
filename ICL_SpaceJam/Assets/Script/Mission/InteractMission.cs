// InteractMission.cs
using UnityEngine;
using System;
using System.Collections;

public class InteractMission : MonoBehaviour, IMission
{
    [SerializeField] private string missionName  = "Ambil sapu";
    [SerializeField] private string interactKey  = "E";
    [SerializeField] private float  interactRange = 2f;
    [SerializeField] private GameObject UI;

    [Header("Pengaturan Jeda")]
    [SerializeField] private float interactDuration = 1f; // Waktu jeda interaksi

    public string MissionName => missionName;
    public bool IsCompleted { get; private set; }
    public event Action<IMission> OnCompleted;
    public static event Action<bool> OnPlayerFreezeStateChanged;

    private bool _isActive;
    private bool _playerNearby;
    private bool _isInteracting;
    private Transform _playerTransform;

    public void Activate()
    {
        IsCompleted = false;
        _isActive = true;
        _isInteracting = false;
        gameObject.SetActive(true);
    }

    public void Deactivate()
    {
        _isActive = false;
        _playerNearby = false;
        _isInteracting = false;
        gameObject.SetActive(false);
    }

    private void Update()
    {
        if (!_isActive || IsCompleted) return;
        if (_playerTransform == null) return;

        // Cek jarak player ke object ini
        float dist = Vector3.Distance(transform.position, _playerTransform.position);
        _playerNearby = dist <= interactRange;

        // Kalau player dekat dan tekan tombol interaksi
        if (_playerNearby && Input.GetKeyDown(KeyCode.E))
        {
            StartCoroutine(ProcessInteraction());
        }
    }

    // Deteksi player masuk/keluar range pakai trigger collider
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            _playerTransform = other.transform;
            UI.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _playerTransform = null;
            _playerNearby = false;
            UI.SetActive(false);
        }
    }

    private IEnumerator ProcessInteraction()
    {
        // 1. Kunci status agar tidak bisa spam tombol E
        _isInteracting = true;

        // 2. Kirim sinyal ke Player untuk BERHENTI (Freeze = true)
        OnPlayerFreezeStateChanged?.Invoke(true);

        // (Opsional) Di sini kamu bisa memicu animasi karakter memungut barang 
        // menggunakan LeanTween atau Animator.

        // 3. Tunggu selama 1 detik (atau sesuai interactDuration)
        yield return new WaitForSeconds(interactDuration);

        // 4. Kirim sinyal ke Player untuk BERGERAK KEMBALI (Freeze = false)
        OnPlayerFreezeStateChanged?.Invoke(false);

        // 5. Selesaikan misi
        IsCompleted = true;
        UI.SetActive(false);
        gameObject.SetActive(false);
        OnCompleted?.Invoke(this);
    }
}