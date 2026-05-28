// GhostPlayback.cs
using UnityEngine;
using System.Collections.Generic;

public class GhostPlayback : MonoBehaviour
{
    private List<GhostFrame> _frames;
    private float _startTime;
    private int   _frameIndex;
    private bool  _isPlaying;
    private bool  _isPaused;   // ← tambah ini

    private GhostPool _pool;

    [Header("Sprites")]
[SerializeField] private SpriteRenderer spriteRenderer;
[SerializeField] private Sprite idleSprite;
[SerializeField] private Sprite runningSprite;
[SerializeField] private Sprite actionSprite;

private SpriteState _lastSpriteState = SpriteState.Idle;

    public void Initialize(List<GhostFrame> frames, GhostPool pool)
    {
        _frames     = frames;
        _pool       = pool;
        _frameIndex = 0;
        _isPlaying  = true;
        _isPaused   = true; // ← mulai dalam keadaan pause

        // Langsung taruh di posisi frame pertama tanpa bergerak
        if (frames != null && frames.Count > 0)
        {
            transform.position = frames[0].position;
            transform.rotation = frames[0].rotation;
        }
    }

    // Dipanggil StartMission saat game benar-benar dimulai
    public void StartPlayback()
    {
        _isPaused  = false;
        _startTime = Time.time; // reset timestamp agar mulai dari awal
        _frameIndex = 0;
    }

    public void StopPlayback()
    {
        _isPlaying = false;
        _pool.ReturnToPool(this);
    }

    private void Update()
{
    if (!_isPlaying || _isPaused || _frames == null || _frames.Count < 2) return;

    float elapsed = Time.time - _startTime;

    while (_frameIndex < _frames.Count - 2 &&
           _frames[_frameIndex + 1].timestamp <= elapsed)
        _frameIndex++;

    if (_frameIndex >= _frames.Count - 1)
    {
        _isPlaying = false;
        _pool.ReturnToPool(this);
        return;
    }

    GhostFrame frameA = _frames[_frameIndex];
    GhostFrame frameB = _frames[_frameIndex + 1];

    float t = (elapsed - frameA.timestamp) /
              (frameB.timestamp - frameA.timestamp);
    t = Mathf.Clamp01(t);

    transform.position = Vector3.Lerp(frameA.position, frameB.position, t);
    transform.rotation = Quaternion.Slerp(frameA.rotation, frameB.rotation, t);

    // Ganti sprite sesuai state di frame saat ini
    SetGhostSprite(frameA.spriteState); // ← tambah ini
}

    void SetGhostSprite(SpriteState state)
{
    if (_lastSpriteState == state) return; // skip kalau sama
    _lastSpriteState = state;

    spriteRenderer.sprite = state switch
    {
        SpriteState.Running => runningSprite,
        SpriteState.Action  => actionSprite,
        _                   => idleSprite
    };
}
}