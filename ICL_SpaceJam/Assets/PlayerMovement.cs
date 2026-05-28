// PlayerMovement.cs
using UnityEngine;
using DG.Tweening;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float speed = 5f;

    [Header("Animasi")]
    [SerializeField] private Transform spriteVisual;

    [Header("Sprites")]
[SerializeField] private SpriteRenderer spriteRenderer;
[SerializeField] private Sprite idleSprite;
[SerializeField] private Sprite runningSprite;
[SerializeField] private Sprite actionSprite;

[Header("Movement Settings")]

[SerializeField] private float acceleration = 15f; // Kecepatan mencapai top speed
[SerializeField] private float deceleration = 25f; // Kecepatan saat berhenti


private bool _isDoingAction;
public SpriteState CurrentSpriteState { get; private set; } = SpriteState.Idle;

    private Vector3 _inputKey;
    private bool    _canMove = true;
    private bool    _isMoving;
    private Quaternion _camRotation;

    private Tween _idleTween;
    private Tween _walkTween;
    private Tween _actionTween;

    // ----------------------------------------------------------------

    void OnEnable()
    {
        InteractMission.OnPlayerFreezeStateChanged += HandlePlayerFreeze;
    }

    void OnDisable()
    {
        InteractMission.OnPlayerFreezeStateChanged -= HandlePlayerFreeze;
        KillAllTweens();
    }

    void Start()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();

        rb.interpolation = RigidbodyInterpolation.Interpolate;

        // Simpan rotasi kamera sekali di awal
        _camRotation = Quaternion.Euler(0f, Camera.main.transform.eulerAngles.y, 0f);

        PlayIdleAnimation();
    }

    // ----------------------------------------------------------------

    void Update()
    {
        if (!_canMove)
        {
            _inputKey = Vector3.zero;
            return;
        }

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical   = Input.GetAxisRaw("Vertical");

        Vector3 rawInput = new Vector3(horizontal, 0f, vertical).normalized;
        _inputKey = _camRotation * rawInput;
        if (Mathf.Abs(rawInput.x) > 0.1f)
{
    // Tergantung setup, gunakan flipX atau ubah localScale.x
    spriteRenderer.flipX = rawInput.x < 0; 
}

        if (_inputKey.magnitude >= 0.1f)
        {
            AudioManager.Instance.PlayFootstep();
        }

        bool wasMoving = _isMoving;
        _isMoving      = _inputKey.magnitude >= 0.1f;

        if (_isMoving != wasMoving)
        {
            if (_isMoving)
            {
                PlayWalkAnimation();
                CameraEffects.Instance.SetMoveZoom(true);
                
            } 
                
            else           {
                PlayIdleAnimation();
                CameraEffects.Instance.SetMoveZoom(false);
                }
        }
    }

   void FixedUpdate()
{
    if (rb.isKinematic) return;

    if (!_canMove)
    {
        // Berhenti secara halus, bukan instan
        Vector3 stopVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
        rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, stopVelocity, deceleration * Time.fixedDeltaTime);
        return;
    }

    // Target kecepatan yang ingin dicapai
    Vector3 targetVelocity = new Vector3(
        _inputKey.x * speed,
        rb.linearVelocity.y,
        _inputKey.z * speed
    );

    // Tentukan apakah sedang mulai jalan (akselerasi) atau melepas tombol (deselerasi)
    float accelRate = _inputKey.magnitude > 0.1f ? acceleration : deceleration;

    // Transisi halus ke target kecepatan
    rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, targetVelocity, accelRate * Time.fixedDeltaTime);
}

    // ----------------------------------------------------------------
    // ANIMASI
    // ----------------------------------------------------------------

    void PlayIdleAnimation()
{
    CurrentSpriteState = SpriteState.Idle; 
    KillAllTweens();
    SetSprite(SpriteState.Idle); // ← ganti sprite

    spriteVisual.DOScale(Vector3.one, 0.1f);
    _idleTween = spriteVisual
        .DOLocalRotate(new Vector3(0f, 0f, 5f), 0.6f)
        .SetEase(Ease.InOutSine)
        .SetLoops(-1, LoopType.Yoyo);
}

// Update PlayWalkAnimation
void PlayWalkAnimation()
{
    CurrentSpriteState = SpriteState.Running; 
    KillAllTweens();
    SetSprite(SpriteState.Running); // ← ganti sprite

    spriteVisual.DOLocalRotate(Vector3.zero, 0.05f);
    _walkTween = spriteVisual
        .DOScaleX(1.15f, 0.2f)
        .SetEase(Ease.InOutSine)
        .SetLoops(-1, LoopType.Yoyo);
}

public void PlayActionAnimation()
{
    _isDoingAction     = true;
    CurrentSpriteState = SpriteState.Action;
    CameraEffects.Instance?.ShakeCamera();
    KillAllTweens();
    SetSprite(SpriteState.Action);

    _actionTween = spriteVisual
        .DOScale(new Vector3(1.2f, 0.8f, 1f), 0.1f)
        .SetEase(Ease.OutQuad)
        .OnComplete(() =>
        {
            spriteVisual.DOScale(Vector3.one, 0.15f)
                .SetEase(Ease.OutBack)
                .OnComplete(() =>
                {
                    DOVirtual.DelayedCall(0.3f, () =>
                    {
                        _isDoingAction = false;
                        if (_isMoving) PlayWalkAnimation();
                        else           PlayIdleAnimation();
                    });
                });
        });
}

    void KillAllTweens()
{
    _idleTween?.Kill();
    _walkTween?.Kill();
    _actionTween?.Kill();
    spriteVisual.DOKill();
}

    // ----------------------------------------------------------------

    void HandlePlayerFreeze(bool shouldFreeze)
{
    _canMove = !shouldFreeze;

    if (shouldFreeze)
    {
        _inputKey          = Vector3.zero;
        rb.linearVelocity  = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        // Jangan PlayIdleAnimation kalau sedang action
        if (!_isDoingAction)
            PlayIdleAnimation();
    }
}

    void SetSprite(SpriteState state)
{
    spriteRenderer.sprite = state switch
    {
        SpriteState.Running => runningSprite,
        SpriteState.Action  => actionSprite,
        _                   => idleSprite
    };
}
}