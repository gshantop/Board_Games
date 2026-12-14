using System.Collections;
using TMPro;
using UnityEngine;

// One chess piece on the board.
// The white king is the character chosen in the main menu: a flat animated picture (2.5D)
// that stands on a round base and has a crown badge above its head.
// In a game of two players the black king is the character of the second player.
// All other pieces are simple 3D chess pieces made of basic shapes (see ChessPieceModels).
// The coroutines move the piece: walk, run, jump, slide back, teleport, attack,
// fly off the board, freeze and turn into a queen.
public class ChessPieceScript : MonoBehaviour
{
    public int id;
    public ChessPieceType type;
    public ChessSide side;
    public int square = -1;
    public bool captured;

    [Header("Character (the white king, and the black king in a game of two players)")]
    // The sprite pivot is in the middle of the picture, the feet are this far below it (in sprite units)
    public float feetOffset = 3f;
    // How high above the feet the badge floats (in sprite units)
    public float badgeOffset = 7.6f;
    public float badgeSize = 0.3f;
    // The pictures are moved this much closer to the camera, so the round base can not hide
    // the feet and the pieces behind the king can not hide the badge
    public float characterPull = 0.35f;
    public float badgePull = 1.5f;
    // The badge is never higher on the screen than this (0.8 = 80% of the screen height from the bottom):
    // above it are the turn banner and the hint. A king at the far side of the board gets the badge on his head.
    public float badgeScreenTop = 0.8f;

    [Header("All pieces")]
    // How big a captured piece is at the side of the board
    public float graveyardScale = 0.6f;
    public Color iceTint = new Color(0.55f, 0.85f, 1f, 1f);
    public Color iceBaseColor = new Color(0.6f, 0.9f, 1f, 1f);
    public Color selectedBaseColor = new Color(1f, 0.85f, 0.15f, 1f);
    public Color hitColor = new Color(1f, 0.25f, 0.2f, 1f);
    public Color capturedColor = new Color(0.55f, 0.55f, 0.55f, 1f);

    // The character (only a king can have one)
    Transform character;
    Animator animator;
    SpriteRenderer body;
    BoxCollider bodyCollider;
    Transform badge;
    SpriteRenderer badgeRenderer;
    Material badgeMaterial;
    Vector3 badgeScale = Vector3.one;
    Vector3 characterScale = Vector3.one;
    Color tint = Color.white;
    bool lookLeft;

    // The simple 3D piece (all other pieces)
    Transform model;
    Collider modelCollider;
    float modelSize = 1f;
    float yaw;          // where the piece looks now (degrees around the vertical axis)
    float targetYaw;    // where it turns to
    float homeYaw;      // where it looks while it stands still
    string animationState = "idle";
    TMP_FontAsset labelFont;
    TMP_Text iceLabel;  // "ICE 2" above a frozen piece

    // The color of the round base (character) or of the whole 3D piece.
    // Every piece has its own copy of the material, so its color can change alone.
    Material colorMaterial;
    Color mainColor = Color.white;
    float flash;        // 1 = red (the piece is hit), 0 = normal color

    // Extra changes that the animations make
    float airHeight;               // the piece is in the air (a character's base stays on the ground)
    Vector3 squash = Vector3.one;  // the piece gets wider / taller for a moment
    float spin;                    // the piece turns around (degrees)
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
        homeYaw = side == ChessSide.White ? 90f : -90f;
        yaw = homeYaw;
        targetYaw = homeYaw;

        UpdateName();
    }

    void UpdateName()
    {
        gameObject.name = side + "_" + ChessGame.PieceName(type) + "_" + id;
    }

    // Creates the character (the white king, and the black king in a game of two players)
    public void SetCharacter(GameObject prefab, float scale, Color newTint)
    {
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

        // The name label of the Circus is not needed either
        Transform nameField = character.Find("NameField");
        if (nameField != null)
            nameField.gameObject.SetActive(false);

        animator = go.GetComponent<Animator>();
        body = go.GetComponent<SpriteRenderer>();
        if (body != null)
        {
            body.color = tint;
            body.flipX = lookLeft;
        }

        // A box around the body, so the mouse can click the character
        bodyCollider = go.AddComponent<BoxCollider>();
        bodyCollider.center = new Vector3(0f, 0.1f, 0f);
        bodyCollider.size = new Vector3(4.2f, 6.2f, 0.5f);
    }

    // The small round picture above the character's head (a crown for the king)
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
            badgeScale = Vector3.one * badgeSize / Mathf.Max(0.01f, sprite.bounds.size.x);
        badge.localScale = badgeScale;
    }

    // A flat disc under the character's feet. It stays on the ground when the character jumps, like a shadow.
    public void CreateBase(Material material, Color color)
    {
        GameObject disc = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        disc.name = "Base";
        Destroy(disc.GetComponent<Collider>());
        disc.transform.SetParent(transform, false);
        // The cylinder is 2 units high, so this disc is 0.04 high and lies on the board
        disc.transform.localPosition = new Vector3(0f, 0.02f, 0f);
        disc.transform.localScale = new Vector3(0.62f, 0.02f, 0.62f);

        Renderer discRenderer = disc.GetComponent<Renderer>();
        if (material != null)
            discRenderer.sharedMaterial = material;
        discRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        colorMaterial = discRenderer.material;
        mainColor = color;
    }

    // Creates the simple 3D piece (again when a pawn becomes a queen)
    public void SetModel(Material material, Color color, float size, TMP_FontAsset font)
    {
        if (model != null)
            Destroy(model.gameObject);

        if (colorMaterial == null)
            colorMaterial = new Material(material);
        mainColor = color;
        modelSize = size;
        labelFont = font;

        model = ChessPieceModels.Build(type, colorMaterial, transform).transform;
        modelCollider = model.GetComponent<Collider>();
        modelCollider.enabled = !captured;
    }

    // ------------------------------------------------------------------ every frame

    void LateUpdate()
    {
        if (colorMaterial != null)
            colorMaterial.color = CurrentColor();

        if (character != null)
            UpdateCharacter();
        if (model != null)
            UpdateModel();
        if (iceLabel != null && iceLabel.gameObject.activeSelf)
            UpdateIceLabel();
    }

    // Normal color, light blue when frozen, yellow when selected, red for a moment when hit
    Color CurrentColor()
    {
        Color color = frozen ? Color.Lerp(mainColor, iceBaseColor, 0.65f) : mainColor;

        if (selected)
            color = Color.Lerp(color, selectedBaseColor, 0.6f);
        else if (hovered)
            color = Color.Lerp(color, selectedBaseColor, 0.3f);

        return Color.Lerp(color, hitColor, flash);
    }

    // The selected piece jumps softly on its place
    float SelectedHop()
    {
        return selected ? Mathf.Abs(Mathf.Sin((Time.time - selectTime) * 6f)) * 0.12f : 0f;
    }

    // 2.5D: the flat character always looks at the camera
    void UpdateCharacter()
    {
        Camera cam = Camera.main;
        if (cam == null)
            return;

        Vector3 up = cam.transform.up;
        Vector3 ground = transform.position + Vector3.up * (airHeight + SelectedHop());

        float hoverScale = hovered && !selected ? 1.08f : 1f;
        Vector3 scale = Vector3.Scale(characterScale, squash) * hoverScale;
        character.rotation = cam.transform.rotation * Quaternion.Euler(0f, 0f, spin);

        // The feet stand on the ground (the sprite pivot is in the middle of the picture).
        // The picture leans back like the camera, so the front half of the round base
        // would hide the feet: the picture is moved a little closer to the camera.
        float height = scale.y * transform.lossyScale.y;
        float keep = PullToCamera(character, ground + up * feetOffset * height, characterPull, cam);
        character.localScale = scale * keep;

        if (badge != null)
        {
            // "Above the head" on the screen is over the next square, where a piece could hide the badge
            badge.rotation = cam.transform.rotation;
            keep = PullToCamera(badge, ground + up * badgeOffset * height, badgePull, cam);
            badge.localScale = badgeScale * keep;
            KeepBelowScreenTop(badge, cam);
        }
    }

    // Moves a picture down (on the screen) if it is higher than badgeScreenTop.
    // It stays at the same distance from the camera, so its size on the screen does not change.
    void KeepBelowScreenTop(Transform picture, Camera cam)
    {
        Vector3 screen = cam.WorldToScreenPoint(picture.position);
        float top = cam.pixelRect.y + cam.pixelHeight * badgeScreenTop;
        if (screen.y > top)
        {
            screen.y = top;
            picture.position = cam.ScreenToWorldPoint(screen);
        }
    }

    // Moves a flat picture closer to the camera along the line of sight. It stays at the same place
    // on the screen and is made smaller by the same amount, so it looks just the same,
    // but now it is in front of the things that could hide it.
    // Returns how much smaller the picture must be (1 = the same size).
    static float PullToCamera(Transform picture, Vector3 place, float pull, Camera cam)
    {
        Vector3 fromCamera = place - cam.transform.position;
        float distance = fromCamera.magnitude;
        float keep = distance > 0.01f ? Mathf.Max(0.5f, (distance - pull) / distance) : 1f;
        picture.position = cam.transform.position + fromCamera * keep;
        return keep;
    }

    // The 3D piece hops a little while it walks, leans forward when it runs or attacks,
    // leans back and shakes when it is hurt, and turns to where it goes
    void UpdateModel()
    {
        float height = airHeight + SelectedHop();
        float lean = 0f;   // degrees: + forward, - back
        float shake = 0f;

        // No small steps while the piece flies in the air
        bool onGround = airHeight <= 0f;

        switch (animationState)
        {
            case "walk":
                if (onGround)
                    height += Mathf.Abs(Mathf.Sin(Time.time * 10f)) * 0.06f;
                break;
            case "run":
                if (onGround)
                    height += Mathf.Abs(Mathf.Sin(Time.time * 16f)) * 0.08f;
                lean = 12f;
                break;
            case "attack":
                lean = 15f + Mathf.Sin(Time.time * 18f) * 15f;
                break;
            case "hurt":
                lean = -15f;
                shake = Mathf.Sin(Time.time * 45f) * 0.03f;
                break;
        }

        yaw = Mathf.MoveTowardsAngle(yaw, targetYaw, 540f * Time.deltaTime);

        float hoverScale = hovered && !selected ? 1.06f : 1f;
        model.localPosition = new Vector3(shake, height, 0f);
        model.localRotation = Quaternion.Euler(0f, yaw + spin, 0f) * Quaternion.Euler(lean, 0f, 0f);
        model.localScale = new Vector3(squash.x, squash.y, squash.x) * modelSize * hoverScale;
    }

    // "ICE 2" floats above the frozen piece and looks at the camera
    void UpdateIceLabel()
    {
        float top = model != null ? ChessPieceModels.Height(type) * modelSize : 1.4f;
        iceLabel.transform.position = transform.position + Vector3.up * (top * transform.localScale.y + 0.3f);

        Camera cam = Camera.main;
        if (cam != null)
            iceLabel.transform.rotation = cam.transform.rotation;
    }

    // ------------------------------------------------------------------ states

    // "idle", "walk", "run", "attack" or "hurt" (the character plays the same animations as in the Circus)
    public void SetAnimation(string state)
    {
        animationState = state;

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
    }

    public void SetHover(bool on)
    {
        hovered = on;
    }

    public bool IsFrozen
    {
        get { return frozen; }
    }

    // A frozen piece is light blue, does not move and shows how many turns it has to wait
    public void SetFrozen(bool on, int turnsLeft)
    {
        frozen = on;

        if (animator != null)
            animator.speed = on ? 0f : 1f;
        if (body != null)
            body.color = on ? iceTint : tint;

        if (on)
            ShowIceLabel(turnsLeft);
        else if (iceLabel != null)
            iceLabel.gameObject.SetActive(false);
    }

    void ShowIceLabel(int turnsLeft)
    {
        if (iceLabel == null)
        {
            GameObject go = new GameObject("IceLabel");
            go.transform.SetParent(transform, false);

            TextMeshPro text = go.AddComponent<TextMeshPro>();
            if (labelFont != null)
                text.font = labelFont;
            text.fontSize = 3.5f;
            text.alignment = TextAlignmentOptions.Center;
            text.color = new Color(0.75f, 0.95f, 1f);
            text.outlineWidth = 0.25f;
            text.outlineColor = new Color32(20, 40, 70, 255);
            text.rectTransform.sizeDelta = new Vector2(3f, 1f);
            iceLabel = text;
        }

        iceLabel.text = "ICE " + turnsLeft;
        iceLabel.gameObject.SetActive(true);
    }

    // The piece turns to where it goes (the character's picture is mirrored when it goes to the left)
    public void Face(Vector3 target)
    {
        Vector3 direction = target - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.0001f)
            targetYaw = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;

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

    // After a move the 3D piece turns back to its usual side
    void LookHome()
    {
        targetYaw = homeYaw;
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
        LookHome();
    }

    // A jump in an arc: the knight jumps over other pieces, a spring throws the piece forward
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
        LookHome();

        // Lands
        yield return Squash(0.15f, 0.3f);
    }

    // Lava pushes the piece back: it slides backwards without turning around and hops twice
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

    // The piece turns around, gets small, appears at the other place and grows back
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
        StartCoroutine(Flash(0.4f));
        yield return new WaitForSeconds(time);
        if (!captured)
            SetAnimation("idle");
    }

    // The piece is red for a moment and gets its color back
    IEnumerator Flash(float time)
    {
        for (float t = 0f; t < 1f; t += Time.deltaTime / time)
        {
            flash = 1f - t;
            yield return null;
        }
        flash = 0f;
    }

    // A short jump on the same place (happy pieces, the start of the game)
    public IEnumerator Hop(float height, float time)
    {
        for (float t = 0f; t < 1f; t += Time.deltaTime / time)
        {
            airHeight = Mathf.Sin(t * Mathf.PI) * height;
            yield return null;
        }
        airHeight = 0f;
    }

    // The captured piece is hit, flies off the board turning around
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
        if (modelCollider != null)
            modelCollider.enabled = false;

        SetAnimation("hurt");

        // Red flash
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.3f)
        {
            flash = 1f - t;
            if (body != null)
                body.color = Color.Lerp(hitColor, tint, t);
            yield return null;
        }
        flash = 0f;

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

        // Grey at the side of the board
        mainColor = Color.Lerp(mainColor, capturedColor, 0.5f);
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

    // A pawn on the last row spins, gets thin and comes back as a queen
    public IEnumerator PromoteTo()
    {
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.25f)
        {
            squash = new Vector3(1f - t, 1f + t * 0.2f, 1f);
            spin = t * 180f;
            yield return null;
        }

        type = ChessPieceType.Queen;
        SetModel(null, mainColor, modelSize, labelFont);
        UpdateName();

        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.25f)
        {
            squash = new Vector3(t, 1.2f - t * 0.2f, 1f);
            spin = 180f + t * 180f;
            yield return null;
        }

        squash = Vector3.one;
        spin = 0f;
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
