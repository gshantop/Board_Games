using UnityEngine;

// One square of the chess board (a flat cube). It knows its number
// (0 = a1, 1 = b1 ... 7 = h1, 8 = a2 ... 63 = h8), changes its color when it is
// highlighted and shows a small marker where the selected piece can go.
public class ChessSquareScript : MonoBehaviour
{
    public int index;
    public ChessField field = ChessField.Normal;

    // The picture on a magic square (spring, lava, portal or snowflake), ChessBoardScript creates it
    [HideInInspector] public Transform icon;
    // A flat marker (dot, ring or frame), ChessBoardScript creates it
    [HideInInspector] public SpriteRenderer marker;

    Renderer rend;
    Color baseColor = Color.white;
    Color tintColor = Color.white;
    float tintAmount;
    bool pulse;
    bool hover;

    Vector3 basePosition;
    Vector3 iconBaseScale = Vector3.one;
    Vector3 iconBasePosition;
    float bounceTimer = -1f;
    const float BounceTime = 0.25f;

    void Awake()
    {
        rend = GetComponent<Renderer>();
        basePosition = transform.localPosition;

        if (rend != null && rend.sharedMaterial != null)
            baseColor = rend.sharedMaterial.color;
    }

    // The board gives every square the material of its kind (light, dark or magic)
    public void SetMaterial(Material material)
    {
        if (rend == null || material == null)
            return;

        rend.sharedMaterial = material;
        baseColor = material.color;
        UpdateColor();
    }

    public void SetIcon(Transform newIcon)
    {
        icon = newIcon;
        if (icon != null)
        {
            iconBaseScale = icon.localScale;
            iconBasePosition = icon.localPosition;
        }
    }

    // A color mixed over the square: amount 0 = no color, 1 = only this color.
    // A pulsing tint gets stronger and weaker all the time (used for the king in check).
    public void SetTint(Color color, float amount, bool pulsing)
    {
        tintColor = color;
        tintAmount = amount;
        pulse = pulsing;
        UpdateColor();
    }

    public void ClearTint()
    {
        SetTint(Color.white, 0f, false);
    }

    // The square gets lighter while the mouse is over it
    public void SetHover(bool on)
    {
        if (hover == on)
            return;

        hover = on;
        UpdateColor();
    }

    public void ShowMarker(Sprite sprite, Color color, float size)
    {
        if (marker == null)
            return;

        marker.sprite = sprite;
        marker.color = color;
        marker.transform.localScale = Vector3.one * size;
        marker.gameObject.SetActive(sprite != null);
    }

    public void HideMarker()
    {
        if (marker != null)
            marker.gameObject.SetActive(false);
    }

    void UpdateColor()
    {
        if (rend == null)
            return;

        float amount = tintAmount;
        if (pulse)
            amount *= 0.55f + 0.45f * Mathf.Sin(Time.time * 6f);

        Color color = Color.Lerp(baseColor, tintColor, amount);
        // Mixed with white (not multiplied), so that a black square gets lighter too
        if (hover)
            color = Color.Lerp(color, Color.white, 0.25f);

        color.a = 1f;
        // "material" (not "sharedMaterial") makes a copy of the material for this square only,
        // so one square can change its color without changing the others
        rend.material.color = color;
    }

    // The square sinks a little bit when a piece lands on it
    public void Bounce()
    {
        bounceTimer = 0f;
    }

    void Update()
    {
        if (pulse)
            UpdateColor();

        if (bounceTimer >= 0f)
        {
            bounceTimer += Time.deltaTime;
            float t = bounceTimer / BounceTime;

            if (t >= 1f)
            {
                transform.localPosition = basePosition;
                bounceTimer = -1f;
            }
            else
            {
                transform.localPosition = basePosition + Vector3.down * Mathf.Sin(t * Mathf.PI) * 0.06f;
            }
        }

        AnimateIcon();

        // A marker breathes a little, so it is easy to notice
        if (marker != null && marker.gameObject.activeSelf)
        {
            Color c = marker.color;
            c.a = 0.75f + 0.25f * Mathf.Sin(Time.time * 5f + index);
            marker.color = c;
        }
    }

    // Every magic square has its own small animation.
    // The icon lies flat on the square: its x goes along the board to the right, its y goes away from the camera.
    void AnimateIcon()
    {
        if (icon == null)
            return;

        float time = Time.time + index * 0.37f;

        switch (field)
        {
            case ChessField.Spring:
                // The spring jumps up, gets longer in the air and squashes when it lands
                float jump = Mathf.Abs(Mathf.Sin(time * 3f));
                icon.localPosition = iconBasePosition + Vector3.up * jump * 0.15f;
                icon.localScale = new Vector3(iconBaseScale.x * (1.1f - jump * 0.2f), iconBaseScale.y * (0.85f + jump * 0.3f), iconBaseScale.z);
                break;

            case ChessField.Lava:
                // The flames grow and get small again
                float flame = 1f + Mathf.Sin(time * 4f) * 0.12f;
                icon.localScale = iconBaseScale * flame;
                break;

            case ChessField.Portal:
                // The swirl turns around
                icon.localRotation = Quaternion.Euler(90f, time * 90f, 0f);
                break;

            case ChessField.Ice:
                // The snowflake turns slowly and twinkles
                icon.localRotation = Quaternion.Euler(90f, time * 20f, 0f);
                icon.localScale = iconBaseScale * (1f + Mathf.Sin(time * 2.5f) * 0.06f);
                break;
        }
    }
}
