using System.Collections.Generic;
using UnityEngine;

// The chess board in the scene: 64 squares (and the magic squares, coins and crystals,
// when they are switched on), highlights of the moves and the conversion between square numbers
// (0 = a1 ... 63 = h8) and positions in the world.
// White starts at the side of the camera, Black at the far side
// (in a game of two players the camera goes around the board to Black on Black's turn).
public class ChessBoardScript : MonoBehaviour
{
    public float squareSize = 1f;

    [Header("Materials of the squares")]
    public Material lightMaterial;
    public Material darkMaterial;
    public Material springMaterial;
    public Material lavaMaterial;
    public Material portalMaterial;
    public Material iceMaterial;

    [Header("Pictures")]
    public Material spriteMaterial;
    public Sprite springIcon;
    public Sprite lavaIcon;
    public Sprite portalIcon;
    public Sprite iceIcon;
    public Sprite coinSprite;
    public Sprite crystalSprite;
    // Markers: a dot for a free square, a ring for a capture, a frame for the selected piece
    public Sprite moveMarker;
    public Sprite captureMarker;
    public Sprite selectMarker;

    [Header("Colors")]
    public Color moveColor = new Color(0.45f, 1f, 0.35f, 0.9f);
    public Color captureColor = new Color(1f, 0.25f, 0.2f, 1f);
    public Color selectColor = new Color(1f, 0.88f, 0.15f, 1f);
    public Color lastMoveColor = new Color(1f, 0.92f, 0.35f);
    public Color checkColor = new Color(1f, 0.15f, 0.1f);

    public float iconSize = 0.75f;
    public float itemSize = 0.42f;
    public float itemHeight = 0.5f;

    [Header("Letters a-h and numbers 1-8 on the frame")]
    // They are written for the white side. When the camera looks from the black side
    // (in a game of two players it goes around the board), they move to the other edges and turn round,
    // so Black can read them too.
    public Transform labels;

    Vector3[] labelPositions;
    Quaternion[] labelRotations;
    bool labelsForBlack;

    ChessSquareScript[] squares = new ChessSquareScript[ChessBoardState.Size];
    ChessItemScript[] items = new ChessItemScript[ChessBoardState.Size];

    int hoverSquare = -1;
    int lastFrom = -1;
    int lastTo = -1;
    int checkSquare = -1;
    readonly List<int> markedSquares = new List<int>();

    void Awake()
    {
        // The squares are children of the board, every square knows its own number
        foreach (ChessSquareScript square in GetComponentsInChildren<ChessSquareScript>())
        {
            if (square.index >= 0 && square.index < squares.Length)
                squares[square.index] = square;
        }

        for (int i = 0; i < squares.Length; i++)
        {
            if (squares[i] == null)
                Debug.LogWarning("Chess board: square " + ChessBoardState.SquareName(i) + " is missing");
            else
                squares[i].marker = CreateFlatSprite("Marker_" + ChessBoardState.SquareName(i), null, i, 0.02f, 1f, false);
        }

        // The places of the labels for the white side
        if (labels != null)
        {
            labelPositions = new Vector3[labels.childCount];
            labelRotations = new Quaternion[labels.childCount];
            for (int i = 0; i < labels.childCount; i++)
            {
                labelPositions[i] = labels.GetChild(i).localPosition;
                labelRotations[i] = labels.GetChild(i).localRotation;
            }
        }
    }

    // ------------------------------------------------------------------ letters and numbers

    void LateUpdate()
    {
        Camera cam = Camera.main;
        if (cam == null || labels == null)
            return;

        // The camera looks from the black side when it looks towards the white side of the board
        bool fromBlack = Vector3.Dot(cam.transform.forward, transform.forward) < 0f;
        if (fromBlack != labelsForBlack)
            TurnLabels(fromBlack);
    }

    // For Black the letters go from the near edge to the far edge, the numbers from the left edge
    // to the right edge, and every label turns round, so it is not upside down
    void TurnLabels(bool forBlack)
    {
        labelsForBlack = forBlack;

        for (int i = 0; i < labels.childCount; i++)
        {
            Vector3 position = labelPositions[i];
            Quaternion rotation = labelRotations[i];

            if (forBlack)
            {
                // A letter lies at the near edge (z is bigger than x), a number at the left edge
                if (Mathf.Abs(position.z) > Mathf.Abs(position.x))
                    position.z = -position.z;
                else
                    position.x = -position.x;

                rotation = Quaternion.Euler(0f, 180f, 0f) * rotation;
            }

            Transform label = labels.GetChild(i);
            label.localPosition = position;
            label.localRotation = rotation;
        }
    }

    // ------------------------------------------------------------------ positions

    // The middle of the top side of a square in the world
    public Vector3 SquareTop(int square)
    {
        float x = (ChessBoardState.FileOf(square) - 3.5f) * squareSize;
        float z = (ChessBoardState.RankOf(square) - 3.5f) * squareSize;
        return transform.TransformPoint(new Vector3(x, 0f, z));
    }

    // The square under a point in the world (-1 if the point is outside the board)
    public int SquareAt(Vector3 worldPoint)
    {
        Vector3 local = transform.InverseTransformPoint(worldPoint);
        int file = Mathf.FloorToInt(local.x / squareSize + 4f);
        int rank = Mathf.FloorToInt(local.z / squareSize + 4f);

        if (!ChessBoardState.InBoard(file, rank))
            return -1;

        return ChessBoardState.Square(file, rank);
    }

    // The square that a ray from the camera hits on the surface of the board
    public int SquareUnderRay(Ray ray)
    {
        Plane plane = new Plane(transform.up, transform.position);
        float distance;
        if (!plane.Raycast(ray, out distance))
            return -1;

        return SquareAt(ray.GetPoint(distance));
    }

    public ChessSquareScript GetSquare(int square)
    {
        if (square < 0 || square >= squares.Length)
            return null;
        return squares[square];
    }

    public void Bounce(int square)
    {
        ChessSquareScript s = GetSquare(square);
        if (s != null)
            s.Bounce();
    }

    // ------------------------------------------------------------------ magic squares and items

    // The rules decide where the magic squares and items are, the board only shows them
    public void Setup(ChessBoardState state)
    {
        for (int i = 0; i < squares.Length; i++)
        {
            ChessSquareScript square = squares[i];
            if (square == null)
                continue;

            ChessField field = state.fields[i];
            square.field = field;
            square.SetMaterial(MaterialFor(i, field));

            Sprite icon = IconFor(field);
            if (icon != null)
                square.SetIcon(CreateFlatSprite(field + "Icon_" + ChessBoardState.SquareName(i), icon, i, 0.012f, iconSize, true).transform);

            if (state.items[i] != ChessItem.None)
                items[i] = CreateItem(i, state.items[i]);
        }
    }

    Material MaterialFor(int square, ChessField field)
    {
        switch (field)
        {
            case ChessField.Spring: return springMaterial;
            case ChessField.Lava: return lavaMaterial;
            case ChessField.Portal: return portalMaterial;
            case ChessField.Ice: return iceMaterial;
        }

        // a1 is a dark square, the colors change from square to square
        bool light = (ChessBoardState.FileOf(square) + ChessBoardState.RankOf(square)) % 2 == 1;
        return light ? lightMaterial : darkMaterial;
    }

    Sprite IconFor(ChessField field)
    {
        switch (field)
        {
            case ChessField.Spring: return springIcon;
            case ChessField.Lava: return lavaIcon;
            case ChessField.Portal: return portalIcon;
            case ChessField.Ice: return iceIcon;
        }
        return null;
    }

    // A picture that lies flat on a square (an icon of a magic square or a marker)
    SpriteRenderer CreateFlatSprite(string objectName, Sprite sprite, int square, float height, float size, bool active)
    {
        GameObject go = new GameObject(objectName);
        go.transform.SetParent(transform, false);
        go.transform.position = SquareTop(square) + transform.up * height;
        go.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        if (spriteMaterial != null)
            sr.sharedMaterial = spriteMaterial;
        sr.sprite = sprite;

        // The picture is made as big as "size" squares, whatever the size of the image is
        if (sprite != null)
            go.transform.localScale = Vector3.one * size * squareSize / Mathf.Max(0.01f, sprite.bounds.size.x);

        go.SetActive(active);
        return sr;
    }

    ChessItemScript CreateItem(int square, ChessItem kind)
    {
        Sprite sprite = kind == ChessItem.Crystal ? crystalSprite : coinSprite;
        if (sprite == null)
            return null;

        GameObject go = new GameObject("Item");
        go.transform.SetParent(transform, false);
        go.transform.position = SquareTop(square) + Vector3.up * itemHeight;
        go.transform.localScale = Vector3.one * itemSize * squareSize / Mathf.Max(0.01f, sprite.bounds.size.x);

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        if (spriteMaterial != null)
            sr.sharedMaterial = spriteMaterial;
        sr.sprite = sprite;

        ChessItemScript item = go.AddComponent<ChessItemScript>();
        item.Setup(square, kind);
        return item;
    }

    public Vector3 ItemPosition(int square)
    {
        ChessItemScript item = items[square];
        return item != null ? item.transform.position : SquareTop(square) + Vector3.up * itemHeight;
    }

    // The item flies away when a piece picks it up
    public void CollectItem(int square)
    {
        if (square < 0 || square >= items.Length || items[square] == null)
            return;

        items[square].Collect();
        items[square] = null;
    }

    // ------------------------------------------------------------------ highlights

    // The square of the selected piece gets a frame, the squares where it can go get a dot,
    // and the enemies that it can capture get a red ring
    public void ShowMoves(int from, List<ChessMove> moves, ChessBoardState state)
    {
        ClearMoves();
        Mark(from, selectMarker, selectColor, 0.98f);

        foreach (ChessMove move in moves)
        {
            bool capture = move.isEnPassant || !state.IsEmpty(move.to);
            if (capture)
                Mark(move.to, captureMarker, captureColor, 0.95f);
            else
                Mark(move.to, moveMarker, moveColor, 0.38f);
        }
    }

    // Only a frame around one square (the computer shows which piece it is going to move)
    public void ShowSelected(int square)
    {
        ClearMoves();
        Mark(square, selectMarker, selectColor, 0.98f);
    }

    void Mark(int square, Sprite sprite, Color color, float size)
    {
        ChessSquareScript s = GetSquare(square);
        if (s == null || sprite == null)
            return;

        s.ShowMarker(sprite, color, size * squareSize / Mathf.Max(0.01f, sprite.bounds.size.x));
        markedSquares.Add(square);
    }

    public void ClearMoves()
    {
        foreach (int square in markedSquares)
        {
            ChessSquareScript s = GetSquare(square);
            if (s != null)
                s.HideMarker();
        }
        markedSquares.Clear();
    }

    // The two squares of the last move stay a bit yellow, so everybody can see what happened
    public void ShowLastMove(int from, int to)
    {
        lastFrom = from;
        lastTo = to;
        RefreshTints();
    }

    // The square of a king in check blinks red (-1 = no check)
    public void ShowCheck(int kingSquare)
    {
        checkSquare = kingSquare;
        RefreshTints();
    }

    void RefreshTints()
    {
        for (int i = 0; i < squares.Length; i++)
        {
            if (squares[i] == null)
                continue;

            if (i == checkSquare)
                squares[i].SetTint(checkColor, 0.75f, true);
            else if (i == lastFrom || i == lastTo)
                squares[i].SetTint(lastMoveColor, 0.45f, false);
            else
                squares[i].ClearTint();
        }
    }

    public void SetHover(int square)
    {
        if (square == hoverSquare)
            return;

        ChessSquareScript old = GetSquare(hoverSquare);
        if (old != null)
            old.SetHover(false);

        hoverSquare = square;

        ChessSquareScript current = GetSquare(hoverSquare);
        if (current != null)
            current.SetHover(true);
    }

    // ------------------------------------------------------------------ texts for the player

    public static string FieldName(ChessField field)
    {
        switch (field)
        {
            case ChessField.Spring: return "Spring";
            case ChessField.Lava: return "Hot lava";
            case ChessField.Portal: return "Portal";
            case ChessField.Ice: return "Ice";
            default: return "";
        }
    }

    // Shown at the top of the screen while the mouse is over a magic square
    public static string FieldDescription(ChessField field)
    {
        switch (field)
        {
            case ChessField.Spring: return "Spring: the piece jumps 2 squares forward";
            case ChessField.Lava: return "Hot lava: the piece is pushed 2 squares back";
            case ChessField.Portal: return "Portal: the piece goes to the other portal";
            case ChessField.Ice: return "Ice: the piece freezes for 2 turns (kings do not freeze)";
            default: return "";
        }
    }

    public static string ItemDescription(ChessItem item)
    {
        switch (item)
        {
            case ChessItem.Crystal: return "Magic crystal: one more move at once";
            case ChessItem.Coin: return "Coin: +" + ChessScoreScript.CoinPoints + " points";
            default: return "";
        }
    }
}
