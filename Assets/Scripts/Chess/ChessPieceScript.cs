using System.Collections;
using UnityEngine;

// One chess piece: an animated character from the main menu that stands on a round base
// (light for White, dark for Black). A small badge above its head shows which chess piece
// it is. The coroutines move the character: walk, run, jump, slide back, teleport,
// attack, die, freeze and turn into a queen.
public class ChessPieceScript : MonoBehaviour
{
    public int id;
    public ChessPieceType type;
    public ChessSide side;
    public int square = -1;
    public int characterIndex;
    public bool captured;

    // The sprite pivot is in the middle of the picture, the feet are this far below it (in sprite units)
    public float feetOffset = 3f;
    // How high above the feet the badge floats (in sprite units)
    public float badgeOffset = 7.6f;
    public float badgeSize = 0.3f;
    // How big a captured character is at the side of the board
    public float graveyardScale = 0.6f;

    public Color iceTint = new Color(0.55f, 0.85f, 1f, 1f);
    public Color iceBaseColor = new Color(0.6f, 0.9f, 1f, 1f);
    public Color selectedBaseColor = new Color(1f, 0.85f, 0.15f, 1f);

    Transform character;
    Animator animator;
    SpriteRenderer body;
    BoxCollider bodyCollider;
    NameScript label;
    GameObject labelObject;

    Transform badge;
    SpriteRenderer badgeRenderer;
    Material badgeMaterial;
    Renderer baseRenderer;

    Vector3 characterScale = Vector3.one;
    Color tint = Color.white;
    Color baseColor = Color.white;
    bool lookLeft;

    // Extra changes that the animations make
    float airHeight;               // a jumping character is in the air, its base stays on the ground
    Vector3 squash = Vector3.one;  // the character gets wider / taller for a moment
    float spin;                    // the character turns around (degrees)
    bool frozen;
    bool selected;
    bool hovered;
    float selectTime;

    // ------------------------------------------------------------------ creating the piece

    public void Setup(int newId, ChessPieceType newType, ChessSide newSide, int newSquare)
    {
        id = newId;
        type = newType;
        side = newSide;
        square = newSquare;
        // White looks to the right, Black looks to the left (towards each other on the screen)
        lookLeft = side == ChessSide.Black;
        UpdateName();
    }

    void UpdateName()
    {
        gameObject.name = side + "_" + ChessGame.PieceName(type) + "_" + id;
    }

    // Creates the character (also used when a pawn becomes a queen)
    public void SetCharacter(GameObject prefab, int index, float scale, Color newTint)
    {
        if (character != null)
            Destroy(character.gameObject);

        characterIndex = index;
        tint = newTint;

        GameObject go = Instantiate(prefab, transform);
        go.name = "Character";
        character = go.transform;
        character.localPosition = Vector3.zero;
        characterScale = prefab.transform.localScale * scale;
        character.localScale = characterScale;

        // The circus script of the character is not needed on the chess board
        PlayerPieceScript circusScript = go.GetComponent<PlayerPieceScript>();
        if (circusScript != null)
        {
            circusScript.enabled = false;
            Destroy(circusScript);
        }

        animator = go.GetComponent<Animator>();
        body = go.GetComponent<SpriteRenderer>();
        if (body != null)
        {
            body.color = frozen ? iceTint : tint;
            body.flipX = lookLeft;
        }

        // A box around the body, so the mouse can click the character
        bodyCollider = go.AddComponent<BoxCollider>();
        bodyCollider.center = new Vector3(0f, 0.1f, 0f);
        bodyCollider.size = new Vector3(4.2f, 6.2f, 0.5f);
        bodyCollider.enabled = !captured;

        // The name label above the head shows how long the character stays frozen
        label = go.GetComponent<NameScript>();
        Transform nameField = character.Find("NameField");
        labelObject = nameField != null ? nameField.gameObject : null;
        if (labelObject != null)
        {
            // Above the badge
            labelObject.transform.localPosition = new Vector3(0f, badgeOffset - feetOffset + 2.2f, 0f);
            labelObject.SetActive(false);
        }

        if (animator != null)
            animator.speed = frozen ? 0f : 1f;
    }

    // The small round picture above the head (crown for the king, horse for the knight ...)
    public void SetBadge(Sprite sprite, Material material)
    {
        if (badge == null)
        {
            GameObject go = new GameObject("Badge");
            go.transform.SetParent(transform, false);
            badgeRenderer = go.AddComponent<SpriteRenderer>();
            badge = go.transform;
        }

        if (material != null)
            badgeMaterial = material;
        if (badgeMaterial != null)
            badgeRenderer.sharedMaterial = badgeMaterial;

        badgeRenderer.sprite = sprite;
        if (sprite != null)
            badge.localScale = Vector3.one * badgeSize / Mathf.Max(0.01f, sprite.bounds.size.x);
    }

    // A flat disc under the feet. It stays on the ground when the character jumps, like a shadow.
    public void CreateBase(Material material, Color color)
    {
        GameObject disc = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        disc.name = "Base";
        Destroy(disc.GetComponent<Collider>());
        disc.transform.SetParent(transform, false);
        // The cylinder is 2 units high, so this disc is 0.04 high and lies on the board
        disc.transform.localPosition = new Vector3(0f, 0.02f, 0f);
        disc.transform.localScale = new Vector3(0.62f, 0.02f, 0.62f);

        baseRenderer = disc.GetComponent<Renderer>();
        if (material != null)
            baseRenderer.sharedMaterial = material;
        baseRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        baseColor = color;
        UpdateBaseColor();
    }

    void UpdateBaseColor()
    {
        if (baseRenderer == null)
            return;

        Color color = baseColor;
        if (frozen)
            color = iceBaseColor;
        if (selected)
            color = Color.Lerp(color, selectedBaseColor, 0.7f);
        else if (hovered)
            color = Color.Lerp(color, selectedBaseColor, 0.35f);

        baseRenderer.material.color = color;
    }

    // ------------------------------------------------------------------ every frame

    void LateUpdate()
    {
        Camera cam = Camera.main;
        if (cam == null || character == null)
            return;

        // 2.5D: the flat character always looks at the camera
        Vector3 up = cam.transform.up;
        Vector3 ground = transform.position + Vector3.up * airHeight;

        // The selected character jumps softly on its place
        if (selected)
            ground += Vector3.up * Mathf.Abs(Mathf.Sin((Time.time - selectTime) * 6f)) * 0.12f;

        float hoverScale = hovered && !selected ? 1.08f : 1f;
        character.localScale = Vector3.Scale(characterScale, squash) * hoverScale;
        character.rotation = cam.transform.rotation * Quaternion.Euler(0f, 0f, spin);

        // The feet stand on the ground (the sprite pivot is in the middle of the picture)
        float height = character.lossyScale.y;
        character.position = ground + up * feetOffset * height;

        if (badge != null)
        {
            badge.rotation = cam.transform.rotation;
            badge.position = ground + up * badgeOffset * height;
        }
    }

    // ------------------------------------------------------------------ states

    // "idle", "walk", "run", "attack" or "hurt" (the same animations as in the Circus)
    public void SetAnimation(string state)
    {
        if (animator == null)
            return;

        animator.SetBool("walk", state == "walk");
        animator.SetBool("run", state == "run");
        animator.SetBool("attack", state == "attack");
        animator.SetBool("hurt", state == "hurt");
    }

    public void SetSelected(bool on)
    {
        if (on && !selected)
            selectTime = Time.time;

        selected = on;
        UpdateBaseColor();
    }

    public void SetHover(bool on)
    {
        if (hovered == on)
            return;

        hovered = on;
        UpdateBaseColor();
    }

    public bool IsFrozen
    {
        get { return frozen; }
    }

    // A frozen character is light blue, does not move and shows how many turns it has to wait
    public void SetFrozen(bool on, int turnsLeft)
    {
        frozen = on;

        if (animator != null)
            animator.speed = on ? 0f : 1f;
        if (body != null)
            body.color = on ? iceTint : tint;

        if (labelObject != null)
        {
            labelObject.SetActive(on);
            if (on && label != null)
                label.SetPlayerName("ICE " + turnsLeft, new Color(0.75f, 0.95f, 1f));
        }

        UpdateBaseColor();
    }

    // The pictures look to the right, so the picture is mirrored when the move goes to the left
    public void Face(Vector3 target)
    {
        Camera cam = Camera.main;
        if (cam == null || body == null)
            return;

        float dx = cam.WorldToScreenPoint(target).x - cam.WorldToScreenPoint(transform.position).x;
        if (Mathf.Abs(dx) > 2f)
        {
            lookLeft = dx < 0f;
            body.flipX = lookLeft;
        }
    }

    // ------------------------------------------------------------------ animations (coroutines)

    // Walks (or runs) to a point on the board
    public IEnumerator WalkTo(Vector3 target, float duration, bool run)
    {
        Face(target);
        SetAnimation(run ? "run" : "walk");

        Vector3 start = transform.position;
        for (float t = 0f; t < 1f; t += Time.deltaTime / Mathf.Max(0.05f, duration))
        {
            transform.position = Vector3.Lerp(start, target, t);
            yield return null;
        }

        transform.position = target;
        SetAnimation("idle");
    }

    // A jump in an arc: the knight jumps over other pieces, a spring throws the character forward
    public IEnumerator JumpTo(Vector3 target, float duration, float height)
    {
        Face(target);

        // Gets ready to jump
        yield return Squash(0.12f, 0.25f);
        SetAnimation("run");

        Vector3 start = transform.position;
        for (float t = 0f; t < 1f; t += Time.deltaTime / Mathf.Max(0.05f, duration))
        {
            float arc = Mathf.Sin(t * Mathf.PI);
            transform.position = Vector3.Lerp(start, target, t);
            airHeight = arc * height;
            // Longer and thinner in the air
            squash = new Vector3(1f - 0.12f * arc, 1f + 0.18f * arc, 1f);
            yield return null;
        }

        transform.position = target;
        airHeight = 0f;
        squash = Vector3.one;
        SetAnimation("idle");

        // Lands
        yield return Squash(0.15f, 0.3f);
    }

    // Lava pushes the character back: it slides backwards without turning around and hops twice
    public IEnumerator PushedBackTo(Vector3 target, float duration)
    {
        SetAnimation("hurt");

        Vector3 start = transform.position;
        for (float t = 0f; t < 1f; t += Time.deltaTime / Mathf.Max(0.05f, duration))
        {
            // Fast at the start, slow at the end, like after a push
            float k = 1f - (1f - t) * (1f - t);
            transform.position = Vector3.Lerp(start, target, k);
            airHeight = Mathf.Abs(Mathf.Sin(t * Mathf.PI * 2f)) * 0.15f;
            yield return null;
        }

        transform.position = target;
        airHeight = 0f;
        SetAnimation("idle");
    }

    // The character turns around, gets small, appears at the other place and grows back
    public IEnumerator TeleportTo(Vector3 target, float time)
    {
        Vector3 baseScale = transform.localScale;

        for (float t = 0f; t < 1f; t += Time.deltaTime / time)
        {
            transform.localScale = baseScale * (1f - t);
            spin = t * 360f;
            yield return null;
        }

        transform.position = target;

        for (float t = 0f; t < 1f; t += Time.deltaTime / time)
        {
            transform.localScale = baseScale * t;
            spin = 360f + t * 360f;
            yield return null;
        }

        transform.localScale = baseScale;
        spin = 0f;
    }

    public IEnumerator Attack(Vector3 target, float time)
    {
        Face(target);
        SetAnimation("attack");
        yield return new WaitForSeconds(time);
        SetAnimation("idle");
    }

    public IEnumerator Hurt(float time)
    {
        SetAnimation("hurt");
        yield return new WaitForSeconds(time);
        if (!captured)
            SetAnimation("idle");
    }

    // A short jump on the same place (happy characters at the end of the game)
    public IEnumerator Hop(float height, float time)
    {
        for (float t = 0f; t < 1f; t += Time.deltaTime / time)
        {
            airHeight = Mathf.Sin(t * Mathf.PI) * height;
            yield return null;
        }
        airHeight = 0f;
    }

    // The captured character is hit, flies off the board turning around
    // and lands small and grey at the side of the board
    public IEnumerator Die(Vector3 graveyard, float time)
    {
        captured = true;
        square = -1;
        SetSelected(false);
        SetHover(false);
        SetFrozen(false, 0);

        if (bodyCollider != null)
            bodyCollider.enabled = false;

        SetAnimation("hurt");

        // Red flash
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.3f)
        {
            if (body != null)
                body.color = Color.Lerp(new Color(1f, 0.25f, 0.2f), tint, t);
            yield return null;
        }

        Vector3 start = transform.position;
        Vector3 startScale = transform.localScale;
        float direction = graveyard.x < start.x ? 1f : -1f;

        for (float t = 0f; t < 1f; t += Time.deltaTime / time)
        {
            transform.position = Vector3.Lerp(start, graveyard, t);
            airHeight = Mathf.Sin(t * Mathf.PI) * 1.8f;
            spin = t * 720f * direction;
            transform.localScale = Vector3.Lerp(startScale, startScale * graveyardScale, t);
            yield return null;
        }

        transform.position = graveyard;
        transform.localScale = startScale * graveyardScale;
        airHeight = 0f;
        spin = 0f;

        // Grey and sleepy at the side of the board
        tint = new Color(0.6f, 0.6f, 0.6f, 1f);
        if (body != null)
            body.color = tint;
        if (badgeRenderer != null)
            badgeRenderer.color = new Color(1f, 1f, 1f, 0.6f);

        yield return Squash(0.15f, 0.3f);
        SetAnimation("idle");
        if (animator != null)
            animator.speed = 0.4f;
    }

    // A pawn on the last row turns around and becomes a queen
    public IEnumerator PromoteTo(GameObject prefab, int index, float scale, Sprite newBadge)
    {
        // Gets thin (like turning around) ...
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.25f)
        {
            squash = new Vector3(1f - t, 1f + t * 0.2f, 1f);
            yield return null;
        }

        type = ChessPieceType.Queen;
        SetCharacter(prefab, index, scale, tint);
        SetBadge(newBadge, null);
        UpdateName();

        // ... and comes back as the new character
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.25f)
        {
            squash = new Vector3(t, 1.2f - t * 0.2f, 1f);
            yield return null;
        }

        squash = Vector3.one;
        yield return Hop(0.5f, 0.35f);
    }

    // Gets wider and lower for a moment (before and after a jump)
    IEnumerator Squash(float time, float amount)
    {
        for (float t = 0f; t < 1f; t += Time.deltaTime / time)
        {
            float s = Mathf.Sin(t * Mathf.PI) * amount;
            squash = new Vector3(1f + s * 0.6f, 1f - s, 1f);
            yield return null;
        }

        squash = Vector3.one;
    }
}
