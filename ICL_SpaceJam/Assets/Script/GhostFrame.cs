using UnityEngine;

public struct GhostFrame
{
    public Vector3 position;     // 2D: Vector2 → 3D: Vector3
    public Quaternion rotation;  // 2D: float → 3D: Quaternion
    public float timestamp;
}