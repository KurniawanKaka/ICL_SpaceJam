// GhostPlayback.cs
using UnityEngine;
using System.Collections.Generic;

public class GhostPlayback : MonoBehaviour
{
    private List<GhostFrame> _frames;
    private float _startTime;
    private int _frameIndex;
    private bool _isPlaying;

    private GhostPool _pool; // referensi ke pool yang meminjamkan ghost ini

    // Sekarang menerima referensi pool
    public void Initialize(List<GhostFrame> frames, GhostPool pool)
    {
        _frames     = frames;
        _pool       = pool;
        _frameIndex = 0;
        _startTime  = Time.time;
        _isPlaying  = true;
    }

    public void StopPlayback()
    {
        _isPlaying = false;
        _pool.ReturnToPool(this); // kembalikan ke pool, bukan Destroy
    }

    private void Update()
    {
        if (!_isPlaying || _frames == null || _frames.Count < 2) return;

        float elapsed = Time.time - _startTime;

        while (_frameIndex < _frames.Count - 2 &&
               _frames[_frameIndex + 1].timestamp <= elapsed)
        {
            _frameIndex++;
        }

        // Rekaman habis → kembalikan ke pool
        if (_frameIndex >= _frames.Count - 1)
        {
            _isPlaying = false;
            _pool.ReturnToPool(this); // ← bukan Destroy lagi
            return;
        }

        GhostFrame frameA = _frames[_frameIndex];
        GhostFrame frameB = _frames[_frameIndex + 1];

        float t = (elapsed - frameA.timestamp) /
                  (frameB.timestamp - frameA.timestamp);
        t = Mathf.Clamp01(t);

        transform.position = Vector3.Lerp(frameA.position, frameB.position, t);
        transform.rotation = Quaternion.Slerp(frameA.rotation, frameB.rotation, t);
    }
}