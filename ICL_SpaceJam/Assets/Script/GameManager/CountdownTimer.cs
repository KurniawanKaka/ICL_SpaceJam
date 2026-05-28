// CountdownTimer.cs
using UnityEngine;
using TMPro;

public class CountdownTimer : MonoBehaviour
{
    public static CountdownTimer Instance { get; private set; }

    [SerializeField] private float baseTimeLimit        = 60f;  // waktu dasar
    [SerializeField] private float bonusTimePerMission  = 15f;  // detik per misi baru
    [SerializeField] private TextMeshProUGUI timerText;

    private float _remaining;
    private bool  _isRunning;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        GameManager.Instance.OnStateChanged += HandleStateChanged;
        timerText.gameObject.SetActive(false);
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnStateChanged -= HandleStateChanged;
    }

    void HandleStateChanged(GameState state)
    {
        if (state == GameState.MissionActive)
        {
            timerText.gameObject.SetActive(true);
            StartTimer();
        }
        else
        {
            StopTimer();
        }
    }

    void StartTimer()
    {
        // Waktu dasar + bonus dari misi yang sudah di-unlock
        float bonus    = MissionManager.Instance.GetBonusTime();
        _remaining     = baseTimeLimit + bonus;
        _isRunning     = true;

        Debug.Log($"[Timer] Waktu: {baseTimeLimit} + {bonus} bonus = {_remaining} detik");
    }

    void StopTimer() => _isRunning = false;

    void Update()
{
    if (!_isRunning) return;

    _remaining -= Time.deltaTime;
    _remaining  = Mathf.Max(_remaining, 0f);

    int minutes = Mathf.FloorToInt(_remaining / 60f);
    int seconds = Mathf.FloorToInt(_remaining % 60f);

    timerText.text  = $"{minutes}:{seconds:00}";
   

    if (_remaining <= 0f)
    {
        StopTimer();
        GameManager.Instance.TriggerFail();
    }
}
}