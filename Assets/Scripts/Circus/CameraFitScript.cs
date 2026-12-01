using UnityEngine;

// The board is made for a 16:9 screen. On narrower screens (4:3, 16:10, a small window)
// the camera sees more, so the board is never cut off at the sides.
[RequireComponent(typeof(Camera))]
public class CameraFitScript : MonoBehaviour
{
    public float designAspect = 16f / 9f;
    public float designFieldOfView = 60f;

    Camera cam;
    float lastAspect;

    void Awake()
    {
        cam = GetComponent<Camera>();
    }

    void Update()
    {
        if (Mathf.Approximately(cam.aspect, lastAspect))
            return;

        lastAspect = cam.aspect;

        if (cam.aspect >= designAspect)
        {
            cam.fieldOfView = designFieldOfView;
            return;
        }

        // Keep the width that the camera sees on a 16:9 screen
        float halfWidth = Mathf.Tan(designFieldOfView * 0.5f * Mathf.Deg2Rad) * designAspect;
        cam.fieldOfView = 2f * Mathf.Atan(halfWidth / cam.aspect) * Mathf.Rad2Deg;
    }
}
