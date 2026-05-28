// PhaseUIManager.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using Unity.Cinemachine;
using System;
using System.Collections;

public class PhaseUIManager : MonoBehaviour
{
    public static PhaseUIManager Instance { get; private set; }

    [Header("UI References")]
    [SerializeField] private CanvasGroup fadeOverlay;
    [SerializeField] private TextMeshProUGUI phaseText;
    [SerializeField] private CanvasGroup phaseTextGroup;

    [Header("Kamera")]
    [SerializeField] private CinemachineCamera virtualCamera;

    [Header("Pengaturan Slowmo")]
    [SerializeField] private float slowmoScale    = 0.2f;
    [SerializeField] private float slowmoDuration = 1.2f;

    [Header("Pengaturan Kamera")]
    [SerializeField] private float zoomAmount   = 2f;
    [SerializeField] private float zoomDuration = 1f;

    [Header("Pengaturan UI")]
    [SerializeField] private float fadeMaxAlpha    = 0.75f;
    [SerializeField] private float holdDuration    = 1.5f;
    [SerializeField] private float fadeinDuration  = 0.4f;
    [SerializeField] private float fadeOutDuration = 0.8f;

    public string LastGameOverMessage { get; private set; }

    [Header("Game Over")]
[SerializeField] private TextMeshProUGUI gameOverText;

    private float _originalSize;

    // ----------------------------------------------------------------

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;

        fadeOverlay.alpha              = 0f;
        phaseTextGroup.alpha           = 0f;
        phaseText.transform.localScale = Vector3.zero;

        _originalSize = virtualCamera.Lens.OrthographicSize;
    }

    // ----------------------------------------------------------------
    // PUBLIC API
    // ----------------------------------------------------------------

    public void PlayPhaseTransition(int phaseNumber, Action onReadyToReset, Action onComplete)
    {
        StartCoroutine(PhaseTransitionRoutine(phaseNumber, onReadyToReset, onComplete));
    }

    // ----------------------------------------------------------------

    IEnumerator PhaseTransitionRoutine(int phaseNumber, Action onReadyToReset, Action onComplete)
    {
        phaseText.text = $"Mimpi {phaseNumber}";
AudioManager.Instance.Play(AudioManager.SFXType.PhaseTransition);
        // -- STEP 1: Slowmo + Zoom In --
        Time.timeScale      = slowmoScale;
        Time.fixedDeltaTime = 0.02f * Time.timeScale;
        AudioManager.Instance.SetSlowmo();

        // Zoom in
        DOTween.To(
            () => virtualCamera.Lens.OrthographicSize,
            x  => virtualCamera.Lens.OrthographicSize = x,
            _originalSize - zoomAmount,
            zoomDuration
        ).SetEase(Ease.OutQuad).SetUpdate(true);

        // Fade overlay masuk
        fadeOverlay.DOFade(fadeMaxAlpha, fadeinDuration)
            .SetEase(Ease.OutQuad)
            .SetUpdate(true);

        yield return new WaitForSecondsRealtime(slowmoDuration);

        // -- STEP 2: Teks muncul, slowmo TETAP aktif --
        phaseTextGroup.alpha           = 1f;
        phaseText.transform.localScale = new Vector3(0.3f, 0.3f, 1f);

        phaseText.transform
            .DOScale(Vector3.one, 0.5f)
            .SetEase(Ease.OutBack)
            .SetUpdate(true);

        yield return new WaitForSecondsRealtime(holdDuration);

        // -- STEP 3: Mulai fadeout, dan SAAT BERSAMAAN reset game --
        // Zoom out
        DOTween.To(
            () => virtualCamera.Lens.OrthographicSize,
            x  => virtualCamera.Lens.OrthographicSize = x,
            _originalSize,
            fadeOutDuration
        ).SetEase(Ease.InOutQuad).SetUpdate(true);

        // Fade overlay keluar
        fadeOverlay.DOFade(0f, fadeOutDuration)
            .SetEase(Ease.InQuad)
            .SetUpdate(true);

        // Teks fade keluar lebih cepat
        phaseTextGroup.DOFade(0f, fadeOutDuration * 0.5f)
            .SetUpdate(true);

        // Kembalikan timeScale SEKARANG — fase baru mulai di balik layar
        AudioManager.Instance.SetNormal();
        AudioManager.Instance.Play(AudioManager.SFXType.TimerWarning);
        Time.timeScale      = 1f;
        Time.fixedDeltaTime = 0.02f;

        // Panggil reset game SAAT fadeout mulai (di balik layar)
        onReadyToReset?.Invoke();

        // Tunggu fadeout selesai
        yield return new WaitForSecondsRealtime(fadeOutDuration);

        // -- STEP 4: Reset UI --
        phaseTextGroup.alpha           = 0f;
        phaseText.transform.localScale = Vector3.zero;

        // Panggil complete
        onComplete?.Invoke();
    }

    private string[] _gameOverMessages = new string[]
{
    "Skill Issue :P",
    "Ketahuan deh!",
    "Coba lagi, yuk~",
    "NPC-nya lebih pinter dari kamu",
    "Hampir... tapi tidak",
    "Rumahnya masih berantakan nih",
    "Ghost 1 - 0 Kamu"
};

public void PlayGameOverSequence(Action onComplete)
{
    StartCoroutine(GameOverRoutine(onComplete));
}

IEnumerator GameOverRoutine(Action onComplete)
{
    // -- Slowmo + Zoom In + Fade --
    Time.timeScale      = slowmoScale;
    Time.fixedDeltaTime = 0.02f * Time.timeScale;
    AudioManager.Instance.SetSlowmo();

    DOTween.To(
        () => virtualCamera.Lens.OrthographicSize,
        x  => virtualCamera.Lens.OrthographicSize = x,
        _originalSize - zoomAmount,
        zoomDuration
    ).SetEase(Ease.OutQuad).SetUpdate(true);

    fadeOverlay.DOFade(fadeMaxAlpha, fadeinDuration)
        .SetEase(Ease.OutQuad)
        .SetUpdate(true);

    yield return new WaitForSecondsRealtime(slowmoDuration);

    // -- Kembalikan timeScale --
    Time.timeScale      = 1f;
    Time.fixedDeltaTime = 0.02f;
    AudioManager.Instance.SetNormal();

    // -- Fade full black sebelum ganti scene --
    fadeOverlay.DOFade(1f, 0.4f).SetUpdate(true);
    yield return new WaitForSecondsRealtime(0.4f);

    onComplete?.Invoke();
}

// Dipanggil setelah panel statistik tutup (restart)
public void ResetGameOverOverlay()
{
    fadeOverlay.DOFade(0f, fadeOutDuration).SetUpdate(true);

    DOTween.To(
        () => virtualCamera.Lens.OrthographicSize,
        x  => virtualCamera.Lens.OrthographicSize = x,
        _originalSize,
        fadeOutDuration
    ).SetUpdate(true);
}
}