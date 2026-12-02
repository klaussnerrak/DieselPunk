using UnityEngine;
 
public class CameraManager : MonoBehaviour
{
    [SerializeField] private float targetWorldWidth = 12f; // 16:9 width at ortho 3.375
    [SerializeField] private float minOrthoSize = 3.375f;  // Base 16:9 ortho size
    [SerializeField] private float fullHdAspect = 16f / 9f;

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

        if (Screen.height <= 0) return;

        float windowAspect = (float)Screen.width / Screen.height;
        const float minSupportedAspect = 1.6f - 0.01f;          // 16:10
        const float maxSupportedAspect = (16f / 9f) + 0.01f;    // 16:9 & 1366x768

        if (windowAspect >= minSupportedAspect && windowAspect <= maxSupportedAspect)
        {
            cam.rect = new Rect(0f, 0f, 1f, 1f);
            cam.orthographicSize = Mathf.Max(minOrthoSize, targetWorldWidth / (2f * windowAspect));
        }
        else
        {
            float scaleHeight = windowAspect / fullHdAspect;

            if (scaleHeight < 1f)
            {
                // Narrower/taller than 16:9: letterbox (top/bottom bars)
                cam.rect = new Rect(0f, (1f - scaleHeight) * 0.5f, 1f, scaleHeight);
            }
            else
            {
                // Wider than 16:9: pillarbox (left/right bars)
                float scaleWidth = 1f / scaleHeight;
                cam.rect = new Rect((1f - scaleWidth) * 0.5f, 0f, scaleWidth, 1f);
            }

            cam.orthographicSize = minOrthoSize;
        }
    }
}