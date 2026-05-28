// GhostRecorder.cs
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GhostRecorder : MonoBehaviour
{
    [SerializeField] private float recordInterval = 0.05f;
    [SerializeField] private PlayerMovement playerMovement; 
    // 0.05 = 20 snapshot per detik, cukup halus untuk interpolasi

    public List<GhostFrame> RecordedFrames { get; private set; } = new();

    private bool _isRecording;
    private float _recordStartTime;
    private Coroutine _recordCoroutine;

    public void StartRecording()
    {
        RecordedFrames.Clear();
        _recordStartTime = Time.time;
        _isRecording = true;
        _recordCoroutine = StartCoroutine(RecordLoop());
    }

    public void StopRecording()
    {
        _isRecording = false;
        if (_recordCoroutine != null)
            StopCoroutine(_recordCoroutine);
    }

   private IEnumerator RecordLoop()
{
    var interval = new WaitForSeconds(recordInterval);

    while (_isRecording)
    {
        RecordedFrames.Add(new GhostFrame
        {
            position    = transform.position,
            rotation    = transform.rotation,
            timestamp   = Time.time - _recordStartTime,
            spriteState = playerMovement.CurrentSpriteState // ← tambah ini
        });

        yield return interval;
    }
}
}