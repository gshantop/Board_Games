using System.Collections;
using UnityEngine;

// One player on the board: its data, animations and movement from tile to tile
public class PlayerPieceScript : MonoBehaviour
{
    public string playerName;
    public bool isHuman;
    public int characterIndex;
    public int tileIndex;
    public int skipTurns;

    // Numbers for the score
    public int goodTiles;
    public int badTiles;
    public int coins;
    public int rolls;

    // The sprite pivot is in the middle of the picture, the feet are this far below it
    public float feetOffset = 3f;
    public float hopHeight = 0.25f;

    Animator animator;
    SpriteRenderer spriteRenderer;
    Camera cam;
    Vector3 slotOffset;

    void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        cam = Camera.main;
    }

    public void Setup(string newName, bool human, int character, Vector3 slot)
    {
        playerName = newName;
        isHuman = human;
        characterIndex = character;
        slotOffset = slot;
        gameObject.name = (human ? "Player_" : "Bot_") + newName;
    }

    void LateUpdate()
    {
        // 2.5D: the flat character always looks at the camera
        if (cam != null)
            transform.rotation = cam.transform.rotation;
    }

    // Where the character stands on a tile (every player has its own corner)
    public Vector3 StandPosition(TileScript tile)
    {
        Vector3 up = cam != null ? cam.transform.up : Vector3.up;
        return tile.TopCenter + slotOffset + up * feetOffset * transform.localScale.y;
    }

    public void PlaceOn(TileScript tile)
    {
        tileIndex = tile.index;
        transform.position = StandPosition(tile);
    }

    // "idle", "walk", "run", "attack" or "hurt"
    public void SetAnimation(string state)
    {
        if (animator == null)
            return;

        animator.SetBool("walk", state == "walk");
        animator.SetBool("run", state == "run");
        animator.SetBool("attack", state == "attack");
        animator.SetBool("hurt", state == "hurt");
    }

    // The pictures look to the right, so the picture is mirrored when the move goes to the left
    void LookTowards(Vector3 target)
    {
        if (cam == null || spriteRenderer == null)
            return;

        float dx = cam.WorldToScreenPoint(target).x - cam.WorldToScreenPoint(transform.position).x;
        if (Mathf.Abs(dx) > 1f)
            spriteRenderer.flipX = dx < 0f;
    }

    // The character gets small, appears on the other portal and grows back
    public IEnumerator TeleportTo(TileScript tile, float time)
    {
        Vector3 baseScale = transform.localScale;
        // The place is calculated before the character gets small (the feet offset uses the scale)
        Vector3 target = StandPosition(tile);

        for (float t = 0f; t < 1f; t += Time.deltaTime / time)
        {
            transform.localScale = baseScale * (1f - t);
            yield return null;
        }

        transform.position = target;
        tileIndex = tile.index;
        tile.Bounce();

        for (float t = 0f; t < 1f; t += Time.deltaTime / time)
        {
            transform.localScale = baseScale * t;
            yield return null;
        }

        transform.localScale = baseScale;
    }

    // One small hop to the next tile
    public IEnumerator HopTo(TileScript tile, float duration, SoundEffectsScript sounds)
    {
        Vector3 start = transform.position;
        Vector3 end = StandPosition(tile);
        LookTowards(end);

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(0.05f, duration);
            float k = Mathf.Clamp01(t);
            Vector3 position = Vector3.Lerp(start, end, k);
            position.y += Mathf.Sin(k * Mathf.PI) * hopHeight;
            transform.position = position;
            yield return null;
        }

        transform.position = end;
        tileIndex = tile.index;
        tile.Bounce();

        if (sounds != null)
            sounds.Step();
    }
}
