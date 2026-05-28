// AudioManager.cs
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    public enum SFXType
    {
        Footstep,
        Interact,
        MissionComplete,
        PhaseTransition,
        TimerWarning,
        GameOver,
        OnSwipe,
        OnClick
    }

    [System.Serializable]
    public class SFXEntry
    {
        public SFXType     type;
        public AudioClip[] clips;
        [Range(0f, 1f)]    public float volume         = 1f;
        [Range(0f, 0.3f)]  public float pitchVariation = 0f;
    }

    // ----------------------------------------------------------------
    // BGM
    // ----------------------------------------------------------------

    [Header("BGM")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioClip   bgmClip;
    [SerializeField] private float normalPitch       = 1f;
    [SerializeField] private float normalVolume      = 1f;
    [SerializeField] private float slowmoPitch       = 0.7f;
    [SerializeField] private float tensePitch        = 1.2f;
    [SerializeField] private float pitchChangeDuration = 0.5f;

    // ----------------------------------------------------------------
    // SFX
    // ----------------------------------------------------------------

    [Header("SFX")]
    [SerializeField] private List<SFXEntry> sfxList;
    [SerializeField] private int            poolSize         = 8;
    [SerializeField] private float          footstepInterval = 0.3f;

    private Dictionary<SFXType, SFXEntry> _sfxDict = new();
    private List<AudioSource>            _pool     = new();
    private float _lastFootstepTime;
    private bool  _timerWarningSounding;
    private bool  _warningPlayed;

    // ----------------------------------------------------------------

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        BuildDictionary();
        BuildPool();
    }

    void Start()
    {
        PlayBGM();
    }

    void Update()
{
    for (int i = 0; i < _pool.Count; i++)
    {
        var s = _pool[i];
        if (s.gameObject.activeSelf && !s.isPlaying)
            s.gameObject.SetActive(false); // kembalikan ke pool
    }
}

    // ----------------------------------------------------------------
    // BGM API
    // ----------------------------------------------------------------

    public void PlayBGM()
    {
        bgmSource.clip   = bgmClip;
        bgmSource.loop   = true;
        bgmSource.pitch  = normalPitch;
        bgmSource.volume = normalVolume;
        bgmSource.Play();
    }

    public void SetPitch(float target, float duration = -1f)
    {
        float dur = duration < 0f ? pitchChangeDuration : duration;
        DOTween.To(
            () => bgmSource.pitch,
            x  => bgmSource.pitch = x,
            target, dur
        ).SetUpdate(true);
    }

    public void SetVolume(float target, float duration = -1f)
    {
        float dur = duration < 0f ? pitchChangeDuration : duration;
        DOTween.To(
            () => bgmSource.volume,
            x  => bgmSource.volume = x,
            target, dur
        ).SetUpdate(true);
    }

    public void SetNormal()  => SetPitch(normalPitch);
    public void SetSlowmo()  => SetPitch(slowmoPitch);
    public void SetTense()   => SetPitch(tensePitch);
    public void PauseBGM()   => bgmSource.Pause();
    public void ResumeBGM()  => bgmSource.UnPause();

    // ----------------------------------------------------------------
    // SFX API
    // ----------------------------------------------------------------

    public void Play(SFXType type)
    {
        if (!_sfxDict.TryGetValue(type, out var entry)) return;
        if (entry.clips == null || entry.clips.Length == 0) return;

        var clip   = entry.clips[Random.Range(0, entry.clips.Length)];
        if (clip == null) return;

        var source = GetFromPool();
        source.clip   = clip;
        source.volume = entry.volume;
        source.pitch  = 1f + Random.Range(-entry.pitchVariation, entry.pitchVariation);
        source.Play();

        StartCoroutine(ReturnToPoolAfter(source, clip.length));
    }

    public void PlayFootstep()
    {
        if (Time.time - _lastFootstepTime < footstepInterval) return;
        _lastFootstepTime = Time.time;
        Play(SFXType.Footstep);
    }

    public void StartTimerWarning()
    {
        if (_timerWarningSounding) return;
        _timerWarningSounding = true;
        StartCoroutine(TimerWarningLoop());
    }

    public void StopTimerWarning()
    {
        _timerWarningSounding = false;
    }

    // ----------------------------------------------------------------
    // PRIVATE
    // ----------------------------------------------------------------

    void BuildDictionary()
    {
        foreach (var entry in sfxList)
            _sfxDict[entry.type] = entry;
    }

    void BuildPool()
{
    for (int i = 0; i < poolSize; i++)
    {
        var source = CreateAudioSource($"SFX_{i}");
        source.gameObject.SetActive(false);
        _pool.Add(source);
    }
}

    AudioSource CreateAudioSource(string goName)
    {
        var go     = new GameObject(goName);
        go.transform.SetParent(transform);
        var source = go.AddComponent<AudioSource>();
        source.playOnAwake  = false;
        source.spatialBlend = 0f;
        return source;
    }

    AudioSource GetFromPool()
{
    // Cari yang idle — O(n) tapi n kecil (8 source)
    for (int i = 0; i < _pool.Count; i++)
    {
        if (!_pool[i].isPlaying)
        {
            _pool[i].gameObject.SetActive(true);
            return _pool[i];
        }
    }

    // Pool habis — expand
    var source = CreateAudioSource($"SFX_Extra_{_pool.Count}");
    _pool.Add(source);
    return source;
}

    IEnumerator ReturnToPoolAfter(AudioSource source, float delay)
    {
        yield return new WaitForSeconds(delay);
        source.Stop();
        source.gameObject.SetActive(false);
    }

    IEnumerator TimerWarningLoop()
    {
        while (_timerWarningSounding)
        {
            Play(SFXType.TimerWarning);

            float dur = _sfxDict.TryGetValue(SFXType.TimerWarning, out var e)
                && e.clips.Length > 0
                ? e.clips[0].length : 1f;

            yield return new WaitForSeconds(dur);
        }
    }
}