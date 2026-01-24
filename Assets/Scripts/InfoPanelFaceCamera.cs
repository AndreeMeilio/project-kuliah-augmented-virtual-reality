using UnityEngine;

public class FaceCamera : MonoBehaviour
{
    void LateUpdate()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        transform.LookAt(cam.transform);
        transform.Rotate(0, 180, 0);
    }
}
