// TriggerZoneMission.cs
using UnityEngine;
using System;

public class TriggerZoneMission : MonoBehaviour, IMission
{
    [SerializeField] private string missionName = "Pergi ke dapur";

    public string MissionName => missionName;
    public bool IsCompleted { get; private set; }
    public event Action<IMission> OnCompleted;

    private bool _isActive;

    public void Activate()
    {
        IsCompleted = false;
        _isActive = true;
        gameObject.SetActive(true);
    }

    public void Deactivate()
    {
        _isActive = false;
        gameObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!_isActive || IsCompleted) return;
        if (!other.CompareTag("Player")) return;

        IsCompleted = true;
        OnCompleted?.Invoke(this);
    }
}