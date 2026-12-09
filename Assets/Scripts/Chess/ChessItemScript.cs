using UnityEngine;

// A coin or a magic crystal that floats above a square of the chess board.
// The character that finishes its move on the square picks it up.
public class ChessItemScript : MonoBehaviour
{
    public int square;
    public ChessItem kind = ChessItem.Coin;
    public float bobHeight = 0.1f;
    public float bobSpeed = 2.5f;
    public float spinSpeed = 3f;

    public bool Collected { get; private set; }

    SpriteRenderer spriteRenderer;
    Vector3 basePosition;
    Vector3 baseScale;
    float collectTimer = -1f;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        basePosition = transform.position;
        baseScale = transform.localScale;
    }

    // ChessBoardScript calls this after it has put the item above its square
    public void Setup(int newSquare, ChessItem newKind)
    {
        square = newSquare;
        kind = newKind;
        basePosition = transform.position;
        baseScale = transform.localScale;
        gameObject.name = newKind + "_" + ChessBoardState.SquareName(newSquare);
    }

    void Update()
    {
        Camera cam = Camera.main;
        if (cam != null)
            transform.rotation = cam.transform.rotation;

        if (collectTimer >= 0f)
        {
            // Flies up, gets bigger and fades away
            collectTimer += Time.deltaTime;
            float t = collectTimer / 0.5f;
            transform.position = basePosition + Vector3.up * t * 1.2f;
            transform.localScale = baseScale * (1f + t);

            if (spriteRenderer != null)
            {
                Color c = spriteRenderer.color;
                c.a = 1f - t;
                spriteRenderer.color = c;
            }

            if (t >= 1f)
                gameObject.SetActive(false);
            return;
        }

        // Floats up and down
        transform.position = basePosition + Vector3.up * Mathf.Sin(Time.time * bobSpeed + square) * bobHeight;

        Vector3 scale = baseScale;
        if (kind == ChessItem.Coin)
        {
            // The coin turns around (the picture gets narrow and wide again)
            scale.x *= Mathf.Abs(Mathf.Cos(Time.time * spinSpeed + square)) * 0.8f + 0.2f;
        }
        else
        {
            // The crystal sparkles: it grows and gets brighter for a moment
            float sparkle = Mathf.Pow(Mathf.Abs(Mathf.Sin(Time.time * 1.7f + square)), 8f);
            scale *= 1f + sparkle * 0.15f;
            if (spriteRenderer != null)
                spriteRenderer.color = Color.Lerp(Color.white, new Color(1f, 1f, 1f, 0.75f), 1f - sparkle);
        }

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
