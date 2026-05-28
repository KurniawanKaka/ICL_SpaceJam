// StatisticsPanelUI.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;

public class StatisticsPanelUI : MonoBehaviour
{
    public static StatisticsPanelUI Instance { get; private set; }

    [Header("Panel")]
    [SerializeField] private RectTransform panel;
    [SerializeField] private CanvasGroup   panelGroup;

    [Header("Teks Statistik")]
    [SerializeField] private TextMeshProUGUI phaseText;
    [SerializeField] private TextMeshProUGUI timeText;
    [SerializeField] private TextMeshProUGUI totalMissionText;

    [Header("Mission List")]
    [SerializeField] private RectTransform   missionContainer; // parent list misi
    [SerializeField] private TextMeshProUGUI missionEntryPrefab; // prefab satu baris misi

    [Header("Tombol")]
    [SerializeField] private Button restartButton;

    [Header("Referensi")]
    [SerializeField] private PhaseUIManager phaseUIManager;

    [Header("Animasi")]
    [SerializeField] private float slideDuration = 0.6f;

    [Header("Game Over Message")]
[SerializeField] private TextMeshProUGUI gameOverMessageText;

    private float _panelHiddenY;
    private List<TextMeshProUGUI> _missionEntryPool = new();

    // ----------------------------------------------------------------

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;

        _panelHiddenY          = -Screen.height;
        panel.anchoredPosition = new Vector2(0f, _panelHiddenY);
        panelGroup.alpha       = 0f;
        gameObject.SetActive(false);

        restartButton.onClick.AddListener(OnRestartClicked);
    }

    // ----------------------------------------------------------------
    // PUBLIC API
    // ----------------------------------------------------------------

    public void Show()
    {
        gameObject.SetActive(true);
        StartCoroutine(ShowRoutine());
    }

    // ----------------------------------------------------------------

    IEnumerator ShowRoutine()
    {
        // Isi data dulu sebelum animasi
        // agar Content Size Fitter sudah hitung tinggi yang benar
        FillStatistics();

        // Tunggu 1 frame agar layout rebuild selesai
        yield return null;
        LayoutRebuilder.ForceRebuildLayoutImmediate(panel);

        // Reset posisi
        panel.anchoredPosition = new Vector2(0f, _panelHiddenY);
        panelGroup.alpha       = 0f;

        yield return new WaitForSecondsRealtime(0.2f);

        // Slide dari bawah
        panel.DOAnchorPosY(0f, slideDuration)
            .SetEase(Ease.OutCubic)
            .SetUpdate(true);

        panelGroup.DOFade(1f, slideDuration * 0.8f)
            .SetUpdate(true);

        // Animasi teks satu per satu
        yield return new WaitForSecondsRealtime(slideDuration + 0.1f);
        StartCoroutine(AnimateTexts());
    }

    IEnumerator AnimateTexts()
    {
        var texts = new List<TextMeshProUGUI> { phaseText, timeText, totalMissionText };

        // Tambah semua entry misi ke list animasi
        foreach (var entry in _missionEntryPool)
            if (entry.gameObject.activeSelf)
                texts.Add(entry);

        // Sembunyikan semua dulu
        foreach (var t in texts) t.alpha = 0f;

        // Muncul satu per satu
        foreach (var t in texts)
        {
            t.DOFade(1f, 0.25f).SetUpdate(true);
            yield return new WaitForSecondsRealtime(0.12f);
        }
    }

    void FillStatistics()
    {
        var stats = GameStatistics.Instance;
gameOverMessageText.text = PhaseUIManager.Instance.LastGameOverMessage;
        phaseText.text        = $"Berakhir di Phase {stats.CurrentPhase}";
        timeText.text         = $"Waktu Bertahan: {stats.GetFormattedTime()}";
        totalMissionText.text = $"Total Misi Selesai: {stats.TotalMissionsCompleted}";

        // Bersihkan entry lama
        ClearMissionEntries();

        // Urutkan dari yang paling sering
        var sorted = new List<System.Collections.Generic.KeyValuePair<string, int>>(
            stats.MissionCompletionCount
        );
        sorted.Sort((a, b) => b.Value.CompareTo(a.Value));

        // Buat entry per misi — pakai pool
        foreach (var entry in sorted)
        {
            var text = GetMissionEntry();
            text.text  = $"• {entry.Key}  ×{entry.Value}";
            text.alpha = 1f;
            text.gameObject.SetActive(true);
        }
    }

    // ----------------------------------------------------------------
    // POOL MISI ENTRY
    // ----------------------------------------------------------------

    TextMeshProUGUI GetMissionEntry()
    {
        // Cari yang tidak aktif di pool
        foreach (var entry in _missionEntryPool)
        {
            if (!entry.gameObject.activeSelf)
                return entry;
        }

        // Pool habis — buat baru
        var newEntry = Instantiate(missionEntryPrefab, missionContainer);
        _missionEntryPool.Add(newEntry);
        return newEntry;
    }

    void ClearMissionEntries()
    {
        foreach (var entry in _missionEntryPool)
            entry.gameObject.SetActive(false);
    }

    // ----------------------------------------------------------------

    void OnRestartClicked()
{
    panel.DOAnchorPosY(_panelHiddenY, slideDuration * 0.7f)
        .SetEase(Ease.InCubic)
        .SetUpdate(true)
        .OnComplete(() =>
        {
            gameObject.SetActive(false);

            // Baru reset overlay + zoom + audio saat restart
            phaseUIManager.ResetGameOverOverlay();
            AudioManager.Instance.SetNormal();

            GameStatistics.Instance.StartTracking();
            GameManager.Instance.StartGame();
        });
}
}