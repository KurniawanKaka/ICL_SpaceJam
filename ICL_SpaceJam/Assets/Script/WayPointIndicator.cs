using UnityEngine;
using UnityEngine.UI;

public class WaypointIndicator : MonoBehaviour
{
    [Header("Target Misi")]
    public InteractMission targetMission; // Sekarang targetnya langsung ke script Misi
    public Vector3 offset = new Vector3(0, 2f, 0);

    [Header("Pengaturan UI")]
    public RectTransform indicatorUI;
    public float edgePadding = 50f;

    private Camera _mainCamera;
    private bool _isShowable = true; // Penanda apakah UI boleh tampil

    void Start()
    {
        _mainCamera = Camera.main;
        if (indicatorUI == null) indicatorUI = GetComponent<RectTransform>();

        // Berlangganan event saat misi selesai
        if (targetMission != null)
        {
            targetMission.OnCompleted += HideIndicator;
        }
    }

    void OnDestroy()
    {
        // Jangan lupa dilepas agar tidak memory leak
        if (targetMission != null)
        {
            targetMission.OnCompleted -= HideIndicator;
        }
    }

    // Fungsi ini dipanggil otomatis saat pemain selesai menekan 'E' di misi ini
    private void HideIndicator(IMission mission)
    {
        _isShowable = false;
        indicatorUI.gameObject.SetActive(false); // Matikan UI blip
    }

    void Update()
    {
        // Jika UI sudah tidak boleh tampil (misi selesai) atau target kosong, hentikan kalkulasi
        if (!_isShowable || targetMission == null) return;

        // ... (Masukkan sisa kode kalkulasi WorldToScreenPoint dari jawaban saya sebelumnya di sini) ...
        Vector3 screenPos = _mainCamera.WorldToScreenPoint(targetMission.transform.position + offset);
        
        bool isBehindCamera = screenPos.z < 0;
        if (isBehindCamera)
        {
            screenPos.x = Screen.width - screenPos.x;
            screenPos.y = Screen.height - screenPos.y;
        }

        float minX = edgePadding;
        float maxX = Screen.width - edgePadding;
        float minY = edgePadding;
        float maxY = Screen.height - edgePadding;

        bool isOffScreen = screenPos.x < minX || screenPos.x > maxX || screenPos.y < minY || screenPos.y > maxY || isBehindCamera;

        if (isOffScreen)
        {
            screenPos.x = Mathf.Clamp(screenPos.x, minX, maxX);
            screenPos.y = Mathf.Clamp(screenPos.y, minY, maxY);
        }
        else
        {
            indicatorUI.localEulerAngles = Vector3.zero;
        }

        indicatorUI.position = new Vector3(screenPos.x, screenPos.y, 0f);
    }
}