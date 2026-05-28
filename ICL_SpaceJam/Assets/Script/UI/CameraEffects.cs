// CameraEffects.cs
using UnityEngine;
using Unity.Cinemachine;
using DG.Tweening;

public class CameraEffects : MonoBehaviour
{
    public static CameraEffects Instance { get; private set; }

    [Header("References")]
    [SerializeField] private CinemachineImpulseSource impulseSource;
    [SerializeField] private CinemachineCamera        virtualCamera;

    [Header("Shake Settings")]
    [SerializeField] private float shakeStrength  = 0.3f;

    [Header("Zoom Settings")]
    [SerializeField] private float normalSize     = 7f;   // ukuran normal
    [SerializeField] private float moveZoomOut    = 8f;   // ukuran saat bergerak
    [SerializeField] private float zoomDuration   = 0.3f; // durasi transisi zoom

    private bool  _isZoomedOut;
    private Tween _zoomTween;

    // ----------------------------------------------------------------

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    // ----------------------------------------------------------------
    // PUBLIC API
    // ----------------------------------------------------------------

    // Dipanggil PlayerMovement saat tekan E
    public void ShakeCamera()
{
    Debug.Log($"[Camera] ShakeCamera dipanggil, impulseSource null: {impulseSource == null}");
    if (impulseSource == null) return;
    impulseSource.GenerateImpulse(shakeStrength);
}

    // Dipanggil PlayerMovement saat mulai/berhenti bergerak
    public void SetMoveZoom(bool isMoving)
    {
        if (isMoving && !_isZoomedOut)
        {
            _isZoomedOut = true;
            ZoomTo(moveZoomOut);
        }
        else if (!isMoving && _isZoomedOut)
        {
            _isZoomedOut = false;
            ZoomTo(normalSize);
        }
    }

    // ----------------------------------------------------------------

    void ZoomTo(float targetSize)
    {
        _zoomTween?.Kill();
        _zoomTween = DOTween.To(
            () => virtualCamera.Lens.OrthographicSize,
            x  => virtualCamera.Lens.OrthographicSize = x,
            targetSize,
            zoomDuration
        ).SetEase(Ease.InOutSine);
    }
}