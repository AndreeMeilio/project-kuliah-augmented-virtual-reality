using UnityEngine;

public class ARViewportController : MonoBehaviour
{
    [Range(0f, 1f)]
    public float cameraHeightRatio = 0.67f;

    private Camera arCamera;

    void Start()
    {
        arCamera = GetComponent<Camera>();
        UpdateCameraViewport();
    }

    void UpdateCameraViewport()
    {
        arCamera.rect = new Rect(
            0f,                     
            1f - cameraHeightRatio, 
            1f,                     
            cameraHeightRatio       
        );
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        if (arCamera == null)
            arCamera = GetComponent<Camera>();

        UpdateCameraViewport();
    }
#endif
}
