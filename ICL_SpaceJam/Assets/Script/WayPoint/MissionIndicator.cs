// MissionIndicator.cs
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class MissionIndicator : MonoBehaviour
{
    public static MissionIndicator Instance { get; private set; }

    [Header("Prefab")]
    [SerializeField] private RectTransform indicatorPrefab;

    [Header("References")]
    [SerializeField] private RectTransform container;
    [SerializeField] private Camera        gameCamera;

    [Header("Settings")]
    [SerializeField] private float   edgePadding  = 60f;
    [SerializeField] private Vector3 worldOffset  = new Vector3(0f, 2f, 0f);
    [SerializeField] private int     initialPoolSize = 6; // pre-spawn sejumlah ini

    private class IndicatorEntry
    {
        public RectTransform rect;
        public Image         icon;
        public Image         arrowImage;
        public Transform     target;
    }

    private List<IndicatorEntry>  _entries       = new();
    private List<RectTransform>  _indicatorPool = new();

    // Cache per frame
    private float   _screenW;
    private float   _screenH;
    private Vector3 _screenCenter;

    // ----------------------------------------------------------------

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;

        if (gameCamera == null)
            gameCamera = Camera.main;

        // Pre-spawn pool di awal
        for (int i = 0; i < initialPoolSize; i++)
    {
        var rect = Instantiate(indicatorPrefab, container);
        rect.gameObject.SetActive(false);
        _indicatorPool.Add(rect); // ← dari Enqueue ke Add
    }
    }

    // ----------------------------------------------------------------
    // PUBLIC API
    // ----------------------------------------------------------------



    public void AddIndicator(Transform target, Sprite icon = null)
    {
        Debug.Log($"[Indicator] AddIndicator dipanggil untuk: {target.name}");
    Debug.Log($"[Indicator] Pool size: {_indicatorPool.Count}");
    
    var rect = GetFromPool();
    Debug.Log($"[Indicator] Rect dari pool: {rect != null}");
        var images = rect.GetComponentsInChildren<Image>(true); // true = include inactive

        Image iconImage  = images.Length > 0 ? images[0] : null;
        Image arrowImage = images.Length > 1 ? images[1] : null;

        if (iconImage  != null && icon != null) iconImage.sprite = icon;
        if (arrowImage != null) arrowImage.gameObject.SetActive(false);
        if (iconImage  != null) iconImage.gameObject.SetActive(true);

        _entries.Add(new IndicatorEntry
        {
            rect       = rect,
            icon       = iconImage,
            arrowImage = arrowImage,
            target     = target
        });
    }

    public void RemoveIndicator(Transform target)
    {
        var entry = _entries.Find(e => e.target == target);
        if (entry == null) return;

        ReturnToPool(entry.rect);
        _entries.Remove(entry);
    }

    public void RemoveAllIndicators()
    {
        foreach (var entry in _entries)
            if (entry.rect != null)
                ReturnToPool(entry.rect);

        _entries.Clear();
    }

    // ----------------------------------------------------------------

    void LateUpdate()
    {
        if (_entries.Count == 0) return;

        // Cache sekali per frame
        _screenW      = Screen.width;
        _screenH      = Screen.height;
        _screenCenter = new Vector3(_screenW / 2f, _screenH / 2f, 0f);

        foreach (var entry in _entries)
        {
            if (entry.target == null || entry.rect == null) continue;
            UpdateIndicatorPosition(entry);
        }
    }

    void UpdateIndicatorPosition(IndicatorEntry entry)
    {
        Vector3 screenPos = gameCamera.WorldToScreenPoint(
            entry.target.position + worldOffset
        );

        bool isOnScreen = screenPos.x > edgePadding
            && screenPos.x < _screenW - edgePadding
            && screenPos.y > edgePadding
            && screenPos.y < _screenH - edgePadding;

        if (isOnScreen)
        {
            entry.rect.position = screenPos;

            if (entry.arrowImage != null) entry.arrowImage.gameObject.SetActive(false);
            if (entry.icon       != null) entry.icon.gameObject.SetActive(true);
        }
        else
        {
            entry.rect.position = ClampToEdge(screenPos);

            if (entry.arrowImage != null)
            {
                entry.arrowImage.gameObject.SetActive(true);
                RotateArrow(entry.arrowImage.rectTransform, screenPos);
            }

            if (entry.icon != null) entry.icon.gameObject.SetActive(false);
        }
    }

    // ----------------------------------------------------------------
    // POOL
    // ----------------------------------------------------------------

    RectTransform GetFromPool()
{
    Debug.Log($"[Indicator] GetFromPool dipanggil, pool count: {_indicatorPool.Count}");
    
    for (int i = 0; i < _indicatorPool.Count; i++)
    {
        Debug.Log($"[Indicator] Pool[{i}] active: {_indicatorPool[i].gameObject.activeSelf}");
        if (!_indicatorPool[i].gameObject.activeSelf)
        {
            _indicatorPool[i].gameObject.SetActive(true);
            return _indicatorPool[i];
        }
    }

    // Pool habis — expand
    Debug.Log("[Indicator] Pool habis, expand");
    var newRect = Instantiate(indicatorPrefab, container);
    _indicatorPool.Add(newRect);
    return newRect;
}

    void ReturnToPool(RectTransform rect)
{
    rect.gameObject.SetActive(false);
    _indicatorPool.Add(rect); // ← dari Enqueue ke Add
}

    // ----------------------------------------------------------------
    // HELPER
    // ----------------------------------------------------------------

    Vector3 ClampToEdge(Vector3 screenPos)
    {
        float minX = edgePadding, maxX = _screenW - edgePadding;
        float minY = edgePadding, maxY = _screenH - edgePadding;

        Vector3 dir    = screenPos - _screenCenter;
        float   halfW  = (maxX - minX) / 2f;
        float   halfH  = (maxY - minY) / 2f;

        float scaleX = (dir.x == 0f) ? float.MaxValue : halfW / Mathf.Abs(dir.x);
        float scaleY = (dir.y == 0f) ? float.MaxValue : halfH / Mathf.Abs(dir.y);
        float scale  = Mathf.Min(scaleX, scaleY);

        Vector3 result = _screenCenter + dir * scale;
        result.x = Mathf.Clamp(result.x, minX, maxX);
        result.y = Mathf.Clamp(result.y, minY, maxY);
        result.z = 0f;

        return result;
    }

    void RotateArrow(RectTransform arrow, Vector3 screenPos)
{
    Vector3 dir   = (screenPos - _screenCenter).normalized;
    float   angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
    arrow.rotation = Quaternion.Euler(0f, 0f, angle + 180f); // ← tambah 180
}
}