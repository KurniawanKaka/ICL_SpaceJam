// GhostFrame.cs
using UnityEngine;

public enum SpriteState
{
    Idle,
    Running,
    Action
}

public struct GhostFrame
{
    public Vector3     position;
    public Quaternion  rotation;
    public float       timestamp;
    public SpriteState spriteState; // ← tambah ini
}