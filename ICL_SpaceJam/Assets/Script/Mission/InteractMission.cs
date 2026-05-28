// InteractMission.cs
using UnityEngine;
using System;
using System.Collections;
using UnityEngine.Experimental.GlobalIllumination;

public class InteractMission : MonoBehaviour, IMission
{
    [SerializeField] private string missionName  = "Ambil sapu";
    [SerializeField] private string interactKey  = "E";
    [SerializeField] private float  interactRange = 2f;
   

    [SerializeField] private GameObject Partikel;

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
            var playerMovement = _playerTransform?.GetComponentInParent<PlayerMovement>();
            Debug.Log($"[Interact] PlayerMovement ditemukan: {playerMovement != null}");
            
            playerMovement?.PlayActionAnimation();
            AudioManager.Instance.Play(AudioManager.SFXType.Interact);
            StartCoroutine(ProcessInteraction());
            if (Partikel != null)
    {
        var particle = Instantiate(
            Partikel,
            transform.position+ Vector3.up * 1f,
            Quaternion.identity
        );
        particle.GetComponent<ParticleSystem>().Play();
    }
        }
    }

    // Deteksi player masuk/keluar range pakai trigger collider
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            _playerTransform = other.transform;
            
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _playerTransform = null;
            _playerNearby = false;
            
        }
    }

   private IEnumerator ProcessInteraction()
{
    _isInteracting = true;

    // Freeze langsung — tapi PlayIdleAnimation tidak dipanggil
    // karena _isDoingAction = true di PlayerMovement
    OnPlayerFreezeStateChanged?.Invoke(true);

    yield return new WaitForSeconds(interactDuration);

    OnPlayerFreezeStateChanged?.Invoke(false);

    IsCompleted = true;
   
    gameObject.SetActive(false);
    OnCompleted?.Invoke(this);
}
}