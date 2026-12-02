using UnityEngine;
 
public class CameraManager : MonoBehaviour
{
    [SerializeField] private float targetWorldWidth = 12f; // 16:9 width at ortho 3.375
    [SerializeField] private float minOrthoSize = 3.375f;  // Base 16:9 ortho size

    private Camera cam;
    private int lastWidth;
    private int lastHeight;

    void Awake()
    {
        cam = GetComponent<Camera>();
        UpdateCameraSize();
    }

    void Update()
    { 
        if (Screen.width != lastWidth || Screen.height != lastHeight)
        {
            UpdateCameraSize();
        }
    }

    private void UpdateCameraSize()
    {
        lastWidth = Screen.width;
        lastHeight = Screen.height;

        if (cam.aspect <= 0f) return;
 
        cam.orthographicSize = Mathf.Max(minOrthoSize, targetWorldWidth / (2f * cam.aspect));
    }
}