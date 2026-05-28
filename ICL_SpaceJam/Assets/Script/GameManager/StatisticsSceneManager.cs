// StatisticsSceneManager.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class StatisticsSceneManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI phaseText;
    [SerializeField] private TextMeshProUGUI timeText;
    [SerializeField] private TextMeshProUGUI totalMissionText;
    [SerializeField] private Button          restartButton;
    [SerializeField] private string          gameSceneName = "GameScene";

    void Start()
    {
        FillStatistics();
        restartButton.onClick.AddListener(OnRestartClicked);
    }

    void FillStatistics()
    {
        var stats = GameStatistics.Instance;
        if (stats == null) return;

        phaseText.text        = $"Berakhir di Mimpi ke {stats.CurrentPhase}";
        timeText.text         = $"Waktu Bertahan: {stats.GetFormattedTime()}";
        totalMissionText.text = $"Total Misi Selesai: {stats.TotalMissionsCompleted}";
    }

    void OnRestartClicked()
    {
        GameStatistics.Instance.StartTracking();
        SceneManager.LoadScene(gameSceneName);
    }
}