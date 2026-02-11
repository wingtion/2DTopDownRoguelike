using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Camera Settings")]
    [Range(5f, 50f)]
    public float cameraSize = 20f; 
    
    private Camera cam;

    void Awake()
    {
        cam = GetComponent<Camera>();
        if (cam != null && cam.orthographic)
        {
            cam.orthographicSize = cameraSize;
        }
    }

    void Update()
    {
        if (cam != null && cam.orthographic)
        {
            cam.orthographicSize = cameraSize;
        }
    }
}
