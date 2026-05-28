// BillboardSprite.cs
using UnityEngine;

public class BillboardSprite : MonoBehaviour
{
    private Camera _cam;

    void Awake()
    {
        _cam = Camera.main;
    }

    void LateUpdate()
    {
        // LateUpdate agar rotasi diupdate SETELAH semua movement selesai
        // Putar sprite agar selalu menghadap kamera
        transform.rotation = _cam.transform.rotation;
    }
}