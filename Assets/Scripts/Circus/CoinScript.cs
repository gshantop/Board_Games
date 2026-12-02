using UnityEngine;

// A coin that floats above a tile. The player who stops on the tile collects it.
public class CoinScript : MonoBehaviour
{
    // The tile the coin belongs to
    public int tileIndex;
    public float bobHeight = 0.12f;
    public float bobSpeed = 2.5f;
    public float spinSpeed = 3f;

    public bool Collected { get; private set; }

    Vector3 basePosition;
    Vector3 baseScale;
    float collectTimer = -1f;

    void Awake()
    {
        basePosition = transform.position;
        baseScale = transform.localScale;
    }

    void Update()
    {
        Camera cam = Camera.main;
        if (cam != null)
            transform.rotation = cam.transform.rotation;

        if (collectTimer >= 0f)
        {
            // Flies up, gets bigger and disappears
            collectTimer += Time.deltaTime;
            float t = collectTimer / 0.4f;
            transform.position = basePosition + Vector3.up * t;
            transform.localScale = baseScale * (1f + t);

            if (t >= 1f)
                gameObject.SetActive(false);
            return;
        }

        // Floats up and down and turns around (the picture gets narrow and wide again)
        transform.position = basePosition + Vector3.up * Mathf.Sin(Time.time * bobSpeed + tileIndex) * bobHeight;
        Vector3 scale = baseScale;
        scale.x *= Mathf.Abs(Mathf.Cos(Time.time * spinSpeed + tileIndex)) * 0.8f + 0.2f;
        transform.localScale = scale;
    }

    public void Collect()
    {
        if (Collected)
            return;

        Collected = true;
        basePosition = transform.position;
        transform.localScale = baseScale;
        collectTimer = 0f;
    }
}
