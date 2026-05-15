// CountdownTimer.cs
using UnityEngine;
using TMPro;

public class CountdownTimer : MonoBehaviour
{
    public static CountdownTimer Instance { get; private set; }

    [SerializeField] private float timePerMission = 60f; // durasi per misi (detik)
    [SerializeField] private TextMeshProUGUI timerText;  // drag Text UI di Inspector

    private float _remaining;
    private bool _isRunning;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        GameManager.Instance.OnStateChanged += HandleStateChanged;
    }

    void OnDestroy()
{
    if (GameManager.Instance != null)
        GameManager.Instance.OnStateChanged -= HandleStateChanged;
}

    void HandleStateChanged(GameState state)
    {
         Debug.Log($"[Timer] State berubah ke: {state}");
        if (state == GameState.MissionActive)
            StartTimer();
        else
            StopTimer();
    }

    void StartTimer()
    {
        _remaining = timePerMission;
        _isRunning = true;
         Debug.Log("[Timer] Mulai berjalan");
    }

    void StopTimer()
    {
        _isRunning = false;
    }

    void Update()
    {
        if (!_isRunning)
        {
          Debug.Log("Mati");
          return;  
        } 

        _remaining -= Time.deltaTime;
        _remaining  = Mathf.Max(_remaining, 0f);

        // Update UI — format "0:59" atau "1:00"
        int minutes = Mathf.FloorToInt(_remaining / 60f);
        int seconds = Mathf.FloorToInt(_remaining % 60f);
        timerText.text = $"{minutes}:{seconds:00}";
        
        

        if (_remaining <= 0f)
        {
            StopTimer();
            GameManager.Instance.TriggerFail();
        }
    }
}