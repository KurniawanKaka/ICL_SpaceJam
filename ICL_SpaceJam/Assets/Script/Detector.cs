// GhostCollisionDetector.cs
using UnityEngine;
using System.Collections;

public class Detector : MonoBehaviour
{
    [SerializeField] private float gracePeriod = 0.15f; // detik sebelum fail
    
    private bool _isTouching;
    private Coroutine _failCoroutine;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Ghost")) return;
        if (GameManager.Instance.CurrentState != GameState.MissionActive) return;

        _isTouching    = true;
        _failCoroutine = StartCoroutine(FailAfterGrace());
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Ghost")) return;

        // Player keluar sebelum grace period habis → batalkan fail
        _isTouching = false;
        if (_failCoroutine != null)
            StopCoroutine(_failCoroutine);
    }

    IEnumerator FailAfterGrace()
    {
        yield return new WaitForSeconds(gracePeriod);

        // Hanya fail kalau masih menyentuh ghost
        if (_isTouching)
            GameManager.Instance.TriggerFail();
    }
}