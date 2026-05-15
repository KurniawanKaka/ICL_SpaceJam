// MissionObject.cs
using UnityEngine;

public class MissionObject : MonoBehaviour
{
    [SerializeField] private bool _completed;

    private void OnTriggerEnter(Collider other)
    {
        if (_completed) return;
        if (!other.CompareTag("Player")) return;

        _completed = true;
        GameManager.Instance.OnMissionComplete();
    }

    // Dipanggil GameManager saat misi baru dimulai — reset trigger
    public void ResetMission() => _completed = false;
}