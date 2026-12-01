using UnityEngine;

// A star that floats above the player whose turn it is
public class TurnMarkerScript : MonoBehaviour
{
    public Transform target;
    public float height = 1.45f;
    public float bobHeight = 0.12f;
    public float bobSpeed = 4f;
    public float pulseSpeed = 3f;

    Vector3 baseScale;

    void Awake()
    {
        baseScale = transform.localScale;
    }

    void LateUpdate()
    {
        Camera cam = Camera.main;
        if (target == null || cam == null)
            return;

        float bob = Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = target.position + cam.transform.up * (height + bob);
        transform.rotation = cam.transform.rotation;
        transform.localScale = baseScale * (1f + Mathf.Sin(Time.time * pulseSpeed) * 0.08f);
    }
}
