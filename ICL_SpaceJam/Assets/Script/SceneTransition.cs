// SceneTransition.cs
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;
using System.Collections;

public class SceneTransition : MonoBehaviour
{
    public static SceneTransition Instance { get; private set; }

    [Header("References")]
    [SerializeField] private RectTransform wipePanel;

    [Header("Settings")]
    [SerializeField] private float wipeDuration = 0.6f;

    // Posisi panel saat menutupi layar (tengah)
    private Vector2 _centerPos = Vector2.zero;

    // Posisi panel saat tersembunyi
    // Kanan atas = layar masuk, Kiri bawah = layar keluar
    private Vector2 _hideTopRight;
    private Vector2 _hideBottomLeft;

    // ----------------------------------------------------------------

    void Awake()
{
    if (Instance != null) { Destroy(gameObject); return; }
    Instance = this;
    DontDestroyOnLoad(gameObject);

    // Hardcode posisi tersembunyi
    _hideTopRight   = new Vector2(2000, 2000);   // jauh di kanan atas
    _hideBottomLeft = new Vector2(-2000, -2000); // jauh di kiri bawah

    wipePanel.anchoredPosition = _hideTopRight;
    Debug.Log($"[Transition] Panel posisi awal: {wipePanel.anchoredPosition}");
}

    void Start()
    {
        // Saat scene pertama load — wipe keluar (panel pergi ke kiri bawah)
        WipeOut();
    }

    // ----------------------------------------------------------------
    // PUBLIC API
    // ----------------------------------------------------------------

    // Pindah ke scene lain dengan wipe
    public void LoadScene(string sceneName)
    {
        StartCoroutine(WipeAndLoad(sceneName));
    }

    // ----------------------------------------------------------------

    IEnumerator WipeAndLoad(string sceneName)
    {
        // -- Wipe masuk: panel datang dari kanan atas ke tengah --
        yield return StartCoroutine(WipeIn());

        // Ganti scene
        SceneManager.LoadScene(sceneName);

        // Tunggu 1 frame agar scene selesai load
        yield return null;
      

        // -- Wipe keluar: panel pergi dari tengah ke kiri bawah --
        WipeOut();
    }

    IEnumerator WipeIn()
    {
        // Panel dari kanan atas ke tengah
        wipePanel.anchoredPosition = _hideTopRight;
      

        var tcs = new System.Threading.Tasks.TaskCompletionSource<bool>();

        wipePanel.DOAnchorPos(_centerPos, wipeDuration)
            .SetEase(Ease.InOutCubic)
            .SetUpdate(true)
            .OnComplete(() => tcs.SetResult(true));

        yield return new WaitUntil(() => tcs.Task.IsCompleted);
    }

    void WipeOut()
    {
        // Panel dari tengah ke kiri bawah
        wipePanel.anchoredPosition = _centerPos;

        wipePanel.DOAnchorPos(_hideBottomLeft, wipeDuration)
            .SetEase(Ease.InOutCubic)
            .SetUpdate(true);
            
    }
}