using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

// Runs the chess game: creates the pieces, takes the clicks of the players,
// lets the computer play, shows every move with animations and ends the game.
// In a game of two players it also turns the board to the player whose turn it is.
// The rules themselves are in ChessGame and ChessBoardState (they do not use Unity),
// this script only shows what the rules decided.
public class ChessGameManagerScript : MonoBehaviour
{
    [Header("Scene objects")]
    public ChessBoardScript board;
    public ChessHudScript hud;
    public GameOverScript gameOver;
    public SoundEffectsScript sounds;
    public CursorScript cursor;
    public TurnMarkerScript turnMarker;
    public ConfettiScript confetti;
    public CameraShakeScript cameraShake;
    // The camera stands on this object in the middle of the board, it can go around the board
    public ChessCameraScript boardCamera;
    // The pieces are created inside this object
    public Transform piecesParent;

    [Header("Pieces")]
    // The same 7 characters as in the main menu:
    // 0 EvilMan, 1 FallenAngel1, 2 FallenAngel2, 3 Golem, 4 Orc, 5 Warrior1, 6 Warrior2
    // The character chosen in the menu is the white king. In a game of two players the black king
    // is the character of the second player. All other pieces are simple 3D pieces.
    public GameObject[] characterPrefabs;
    public float characterScale = 1.6f;
    // The crown above the head of the white king (and of the black king in a game of two players)
    public Sprite kingBadge;
    public Sprite blackKingBadge;
    public Material spriteMaterial;
    // Size of the simple 3D pieces (1 = the sizes in ChessPieceModels)
    public float modelScale = 0.95f;
    // The material of the 3D pieces and of the round base under the king
    public Material pieceBaseMaterial;
    // Light wood, not pure white: the light of the scene is bright and the light squares are white marble,
    // so white (or ivory) pieces would melt into the light squares. This darker color is easy to see
    // on both colors of squares and is still clearly lighter than the black pieces.
    public Color whiteBaseColor = new Color(0.54f, 0.47f, 0.36f);
    public Color blackBaseColor = new Color(0.22f, 0.18f, 0.25f);
    // The colors of the character pictures (white = the picture as it is)
    public Color whiteTint = Color.white;
    public Color blackTint = Color.white;
    // The font of the "ICE 2" label above a frozen piece
    public TMP_FontAsset labelFont;

    [Header("Captured pieces stand at the sides of the board")]
    // Close to the board, so they are not hidden under the panels at the sides of the screen
    public Vector3 whiteGraveyard = new Vector3(-5f, 0f, -3.3f);
    public Vector3 blackGraveyard = new Vector3(5f, 0f, 3.3f);
    // Distance between two pieces in a row and between two rows
    public float graveyardSpacing = 0.9f;
    public float graveyardColumnSpacing = 0.7f;
    public int graveyardRowLength = 8;

    [Header("Game")]
    // Springs, lava, ice, portals, coins and crystals on the board (the squares that speed up or slow down the game).
    // Switched off: plain chess on a black and white board, without any bonuses
    public bool magicSquares = false;
    // Two players on one computer: after every move the board turns to the player whose turn it is
    // (the camera goes around the board), so each player sees the board from their own side
    public bool turnBoardForTwoPlayers = true;
    // How many moves ahead the computer looks (2 = normal, 3 = hard)
    public int botDepth = 2;
    public float botThinkTime = 0.6f;
    // Time to walk over one square at normal speed (Settings > Move speed changes it)
    public float stepDuration = 0.3f;

    public Color normalMessageColor = Color.white;
    public Color goodMessageColor = new Color(0.55f, 1f, 0.35f);
    public Color badMessageColor = new Color(1f, 0.4f, 0.3f);
    public Color iceMessageColor = new Color(0.6f, 0.9f, 1f);

    ChessGame game;
    ChessBot bot;
    // Every piece by its id (the rules give every piece its own id)
    readonly Dictionary<int, ChessPieceScript> pieces = new Dictionary<int, ChessPieceScript>();
    readonly bool[] isHuman = new bool[2];
    readonly string[] playerNames = new string[2];
    // The character pictures of the players in the leaderboard
    readonly int[] playerCharacters = new int[2];
    readonly int[] graveyardCount = new int[2];
    int moveNumber;
    bool lastMoveExtra;
    ChessSide lastMoveSide;

    // The clicks of the player
    bool waitingForHuman;
    bool moveChosen;
    ChessMove chosenMove;
    int selectedSquare = -1;
    List<ChessMove> selectedMoves = new List<ChessMove>();
    int hoverSquare = -1;
    ChessPieceScript hoverPiece;
    string turnHint = "";
    string selectedHint = "";

    public bool IsGameOver { get; private set; }
    public float GameTime { get; private set; }

    // ------------------------------------------------------------------ start

    void Start()
    {
        // After a chess game the leaderboard opens with the chess results
        PlayerPrefs.SetInt(LeaderboardScript.TabKey, (int)LeaderboardScript.Game.Chess);

        // 0 = against the computer, 1 = two players on one computer (main menu)
        bool twoPlayers = PlayerPrefs.GetInt("ChessMode", 0) == 1;
        string humanName = PlayerPrefs.GetString("PlayerName", "Player");

        isHuman[0] = true;
        isHuman[1] = twoPlayers;
        playerNames[0] = humanName;
        playerNames[1] = twoPlayers ? SecondPlayerName(humanName) : RandomBotName(humanName);

        // The character chosen in the main menu is the white king
        playerCharacters[0] = Mathf.Clamp(PlayerPrefs.GetInt("SelectedCharacter", 0), 0, characterPrefabs.Length - 1);
        // The second player chose the character of the black king in the main menu,
        // the computer gets another character for its picture in the leaderboard
        playerCharacters[1] = twoPlayers ? SecondPlayerCharacter() : OtherCharacter(playerCharacters[0]);

        game = ChessGame.CreateStandard(magicSquares);
        bot = new ChessBot(botDepth, Random.Range(0, 100000));

        board.Setup(game.Board);
        SpawnPieces();

        hud.SetPlayers(playerNames[0], playerNames[1], isHuman[0], isHuman[1], magicSquares);
        hud.ShowLegend(LegendText());
        RefreshHud();

        StartCoroutine(GameLoop());
    }

    // The name that the second player wrote in the main menu ("Player 2" if there is none)
    static string SecondPlayerName(string firstName)
    {
        string name = PlayerPrefs.GetString("Player2Name", "").Trim();
        if (name.Length == 0 || string.Equals(name, firstName, System.StringComparison.OrdinalIgnoreCase))
            return "Player 2";
        return name;
    }

    // The character that the second player chose in the main menu (never the same as the first player's)
    int SecondPlayerCharacter()
    {
        int character = PlayerPrefs.GetInt("Player2Character", -1);
        if (character < 0 || character >= characterPrefabs.Length || character == playerCharacters[0])
            return OtherCharacter(playerCharacters[0]);
        return character;
    }

    // The second player (or the computer) gets another character picture in the leaderboard
    int OtherCharacter(int firstCharacter)
    {
        foreach (int character in new int[] { 0, 4, 3 })
            if (character != firstCharacter && character < characterPrefabs.Length)
                return character;
        return (firstCharacter + 1) % characterPrefabs.Length;
    }

    Color SideColor(ChessSide side)
    {
        return side == ChessSide.White ? whiteBaseColor : blackBaseColor;
    }

    // The computer gets a name from the same list as the computer players of the Circus
    static string RandomBotName(string humanName)
    {
        TextAsset textAsset = Resources.Load<TextAsset>("playerNames");
        if (textAsset == null)
            return "Computer";

        List<string> names = new List<string>(textAsset.text.Split(new[] { '\r', '\n' },
            System.StringSplitOptions.RemoveEmptyEntries));
        names.Remove(humanName);

        return names.Count > 0 ? names[Random.Range(0, names.Count)].Trim() : "Computer";
    }

    void SpawnPieces()
    {
        ChessBoardState state = game.Board;
        for (int square = 0; square < ChessBoardState.Size; square++)
        {
            if (!state.IsEmpty(square))
                CreatePiece(state.ids[square], state.pieces[square], state.colors[square], square);
        }
    }

    ChessPieceScript CreatePiece(int id, ChessPieceType type, ChessSide side, int square)
    {
        GameObject go = new GameObject("Piece");
        go.transform.SetParent(piecesParent, false);
        go.transform.position = board.SquareTop(square);

        ChessPieceScript piece = go.AddComponent<ChessPieceScript>();
        piece.Setup(id, type, side, square);

        // The king of a human player is the character that this player chose in the main menu:
        // always the white king, and the black king in a game of two players
        if (type == ChessPieceType.King && isHuman[(int)side])
        {
            bool white = side == ChessSide.White;
            piece.SetCharacter(characterPrefabs[playerCharacters[(int)side]], characterScale, white ? whiteTint : blackTint);
            piece.SetBadge(white ? kingBadge : blackKingBadge, spriteMaterial);
            piece.CreateBase(pieceBaseMaterial, SideColor(side));
        }
        else
        {
            // All other pieces are simple 3D chess pieces
            piece.SetModel(pieceBaseMaterial, SideColor(side), modelScale * board.squareSize, labelFont);
        }

        pieces[id] = piece;
        return piece;
    }

    // ------------------------------------------------------------------ the game

    IEnumerator GameLoop()
    {
        hud.ShowTurn("Get ready!", isHuman[1] ? "Your chosen characters are the kings"
            : "Your chosen character is the white king");
        hud.ShowMessage("Get ready!", normalMessageColor);
        yield return StartWave();

        while (!game.IsOver)
        {
            ChessSide side = game.SideToMove;
            RefreshHud();
            ShowCheck();

            // Two players on one computer: the board turns to the player whose turn it is
            if (TurnsBoard())
                yield return TurnBoardTo(side);

            // The star floats above the king of the player whose turn it is, when this king stands at the near side:
            // the white king (the chosen character) and, when the board is turned to Black, the black king.
            // A king at the far side of the board would have the star under the turn banner.
            ChessPieceScript king = KingOf(side);
            if (turnMarker != null)
            {
                bool showStar = king != null && (side == ChessSide.White || TurnsBoard());
                turnMarker.gameObject.SetActive(showStar);
                if (showStar)
                    turnMarker.target = king.transform;
            }

            if (sounds != null)
                sounds.Turn();

            if (isHuman[(int)side])
                yield return HumanTurn(side);
            else
                yield return BotTurn(side);
        }

        yield return FinishGame();
    }

    // At the start the pieces jump one after another, row after row, like a wave
    IEnumerator StartWave()
    {
        foreach (ChessPieceScript piece in pieces.Values)
        {
            int rank = ChessBoardState.RankOf(piece.square);
            int row = piece.side == ChessSide.White ? rank : 7 - rank;
            float delay = row * 0.15f + ChessBoardState.FileOf(piece.square) * 0.05f;
            StartCoroutine(HopLater(piece, delay));
        }

        yield return new WaitForSeconds(1.3f);
    }

    IEnumerator HopLater(ChessPieceScript piece, float delay)
    {
        yield return new WaitForSeconds(delay);
        yield return piece.Hop(0.35f, 0.3f);
    }

    IEnumerator HumanTurn(ChessSide side)
    {
        string playerName = playerNames[(int)side];
        string turn = isHuman[0] && isHuman[1]
            ? playerName + " (" + SideName(side) + "), your move!"
            : "Your move, " + playerName + "!";

        if (game.Board.InCheck(side))
            turnHint = "Your king is in check! Save him";
        else if (LastMoveWasExtra(side))
            turnHint = "Magic crystal: you move once more!";
        else
            turnHint = "Click one of your pieces, then a square";

        hud.ShowTurn(turn, turnHint);

        moveChosen = false;
        waitingForHuman = true;

        // Update() waits for the clicks
        while (!moveChosen)
            yield return null;

        waitingForHuman = false;
        ClearSelection();
        ClearHover();
        if (cursor != null)
            cursor.DefaultCursor();

        yield return PlayMove(chosenMove);
    }

    // The board turns only in a game of two players (against the computer White always sits at the near side)
    bool TurnsBoard()
    {
        return turnBoardForTwoPlayers && boardCamera != null && isHuman[0] && isHuman[1];
    }

    // The camera goes around the board to the side of the player whose turn it is
    IEnumerator TurnBoardTo(ChessSide side)
    {
        if (boardCamera.Side == side)
            yield break;

        // The star of the last player goes away, the top of the screen already shows the next player
        if (turnMarker != null)
            turnMarker.gameObject.SetActive(false);
        hud.ShowTurn(playerNames[(int)side] + " (" + SideName(side) + ")", "The board turns to your side");

        // A short moment to see the last move, then the camera goes around the board
        yield return new WaitForSeconds(0.35f);
        yield return boardCamera.TurnTo(side, MoveSpeed());
    }

    // A magic crystal gave the same player one more move
    bool LastMoveWasExtra(ChessSide side)
    {
        return lastMoveExtra && lastMoveSide == side;
    }

    IEnumerator BotTurn(ChessSide side)
    {
        string botName = playerNames[(int)side];
        hud.ShowTurn(botName + " is thinking...", LastMoveWasExtra(side)
            ? "The computer found a crystal and moves once more"
            : "The computer plays " + SideName(side).ToLower());

        yield return new WaitForSeconds(botThinkTime);

        ChessMove move = bot.ChooseMove(game.Board);
        ChessMove legal;
        if (!game.TryGetMove(move.from, move.to, out legal))
        {
            // Can not happen: the computer only chooses allowed moves
            Debug.LogWarning("Chess: the computer chose a move that is not allowed");
            legal = game.LegalMoves[0];
        }

        // Shows which piece the computer is going to move
        ChessPieceScript piece = PieceAt(legal.from);
        board.ShowSelected(legal.from);
        if (piece != null)
            piece.SetSelected(true);
        if (sounds != null)
            sounds.Select();

        yield return new WaitForSeconds(0.45f);

        if (piece != null)
            piece.SetSelected(false);
        board.ClearMoves();

        yield return PlayMove(legal);
    }

    IEnumerator PlayMove(ChessMove move)
    {
        ChessMoveResult result = game.Play(move);
        moveNumber++;
        hud.AddMove(moveNumber, result.side, result.notation);

        // The old highlights go away while the pieces move
        board.ShowLastMove(-1, -1);
        board.ShowCheck(-1);

        yield return AnimateMove(result);

        lastMoveExtra = result.extraMove;
        lastMoveSide = result.side;

        board.ShowLastMove(result.from, result.finalSquare);
        UpdateFrozenPieces();
        RefreshHud();
        CheckPieces();
    }

    // ------------------------------------------------------------------ animations of a move

    IEnumerator AnimateMove(ChessMoveResult r)
    {
        ChessPieceScript piece = pieces[r.pieceId];
        Vector3 target = board.SquareTop(r.to);

        if (r.IsCastling)
        {
            // The king walks two squares and the rook jumps over him
            hud.ShowMessage("Castling!", normalMessageColor);
            yield return piece.WalkTo(target, 2f * stepDuration / MoveSpeed(), false);
            board.Bounce(r.to);
            piece.square = r.to;

            ChessPieceScript rook = pieces[r.rookId];
            if (sounds != null)
                sounds.Jump();
            yield return rook.JumpTo(board.SquareTop(r.rookTo), 0.55f / MoveSpeed(), 0.9f);
            board.Bounce(r.rookTo);
            rook.square = r.rookTo;
        }
        else if (r.IsCapture)
        {
            yield return AnimateCapture(r, piece, target);
        }
        else
        {
            yield return MovePiece(piece, r.pieceType, target);
            board.Bounce(r.to);
        }

        piece.square = r.to;

        if (r.field != ChessField.Normal)
            yield return AnimateField(r, piece);

        piece.square = r.finalSquare;

        if (r.promoted)
        {
            hud.ShowMessage("The pawn becomes a queen!", goodMessageColor);
            if (sounds != null)
                sounds.Promote();
            Celebrate(piece, 24);
            yield return piece.PromoteTo();
            yield return new WaitForSeconds(0.4f);
        }

        if (r.item != ChessItem.None)
            yield return AnimateItem(r, piece);

        if (r.givesCheck && r.statusAfter != ChessStatus.Checkmate)
        {
            if (sounds != null)
                sounds.Check();
            hud.ShowMessage("Check!", badMessageColor);

            ChessPieceScript king = KingOf(ChessBoardState.Opponent(r.side));
            if (king != null)
                StartCoroutine(king.Hurt(0.9f));

            yield return new WaitForSeconds(0.7f);
        }
    }

    // A knight jumps over the other pieces, the others walk (or run if the way is long)
    IEnumerator MovePiece(ChessPieceScript piece, ChessPieceType type, Vector3 target)
    {
        float distance = Vector3.Distance(piece.transform.position, target) / board.squareSize;

        if (type == ChessPieceType.Knight)
        {
            if (sounds != null)
                sounds.Jump();
            yield return piece.JumpTo(target, (0.35f + 0.1f * distance) / MoveSpeed(), 1f);
        }
        else
        {
            bool run = distance > 2.5f;
            float duration = distance * stepDuration * (run ? 0.6f : 1f) / MoveSpeed();
            yield return piece.WalkTo(target, duration, run);
        }

        if (sounds != null)
            sounds.Step();
    }

    // The attacker goes to the enemy, hits it, the enemy flies away and the attacker takes its place
    IEnumerator AnimateCapture(ChessMoveResult r, ChessPieceScript piece, Vector3 target)
    {
        ChessPieceScript victim = pieces[r.capturedId];
        Vector3 victimPosition = board.SquareTop(r.capturedSquare);

        // Stops a little before the enemy
        Vector3 direction = victimPosition - piece.transform.position;
        direction.y = 0f;
        Vector3 approach = victimPosition - direction.normalized * 0.55f * board.squareSize;
        yield return MovePiece(piece, r.pieceType, approach);

        StartCoroutine(piece.Attack(victimPosition, 0.6f));
        yield return new WaitForSeconds(0.25f);

        if (sounds != null)
            sounds.Capture();
        Shake(0.2f, 0.08f);
        if (confetti != null)
            confetti.Burst(victimPosition + Vector3.up * 0.4f, 8);

        hud.ShowMessage(playerNames[(int)r.side] + " captures a " + ChessGame.PieceName(r.capturedType).ToLower() + "!",
            isHuman[(int)r.side] && !(isHuman[0] && isHuman[1]) ? goodMessageColor : normalMessageColor);

        StartCoroutine(victim.Die(NextGraveyardSpot(victim.side), 0.8f));
        yield return new WaitForSeconds(0.45f);

        yield return piece.WalkTo(target, 0.3f / MoveSpeed(), false);
        board.Bounce(r.to);
    }

    // What a magic square does with the piece
    IEnumerator AnimateField(ChessMoveResult r, ChessPieceScript piece)
    {
        Vector3 final = board.SquareTop(r.finalSquare);
        int rows = Mathf.Abs(r.ForwardRows(r.to, r.finalSquare));

        switch (r.field)
        {
            case ChessField.Spring:
                if (r.fieldMoved)
                {
                    hud.ShowMessage("Spring! " + rows + (rows == 1 ? " square" : " squares") + " forward", goodMessageColor);
                    PlayGood();
                    if (sounds != null)
                        sounds.Jump();
                    yield return new WaitForSeconds(0.25f);
                    yield return piece.JumpTo(final, 0.6f / MoveSpeed(), 1.7f);
                    board.Bounce(r.finalSquare);
                    Celebrate(piece, 14);
                }
                else
                {
                    hud.ShowMessage("The spring is blocked", normalMessageColor);
                    yield return piece.Hop(0.25f, 0.3f);
                }
                break;

            case ChessField.Lava:
                if (r.fieldMoved)
                {
                    hud.ShowMessage("Hot lava! " + rows + (rows == 1 ? " square" : " squares") + " back", badMessageColor);
                    PlayBad();
                    Shake(0.35f, 0.12f);
                    yield return piece.Hurt(0.35f);
                    yield return piece.PushedBackTo(final, (0.3f + 0.2f * rows) / MoveSpeed());
                    board.Bounce(r.finalSquare);
                }
                else
                {
                    hud.ShowMessage("Hot lava! But the way back is blocked", normalMessageColor);
                    yield return piece.Hurt(0.6f);
                }
                break;

            case ChessField.Portal:
                if (r.fieldMoved)
                {
                    bool forward = r.ForwardRows(r.to, r.finalSquare) > 0;
                    hud.ShowMessage("Portal! " + (forward ? "Forward" : "Back") + " to " +
                        ChessBoardState.SquareName(r.finalSquare), forward ? goodMessageColor : badMessageColor);
                    if (sounds != null)
                        sounds.Teleport();
                    Celebrate(piece, 12);
                    yield return piece.TeleportTo(final, 0.3f / MoveSpeed());
                    board.Bounce(r.finalSquare);
                    Celebrate(piece, 12);
                    if (!forward)
                        Shake(0.3f, 0.08f);
                }
                else
                {
                    hud.ShowMessage("The other portal is taken", normalMessageColor);
                    yield return new WaitForSeconds(0.5f);
                }
                break;

            case ChessField.Ice:
                if (r.frozen)
                {
                    hud.ShowMessage("Ice! Frozen for " + game.Board.FrozenTurnsLeft(r.finalSquare) + " turns", iceMessageColor);
                    if (sounds != null)
                        sounds.Freeze();
                    piece.SetFrozen(true, game.Board.FrozenTurnsLeft(r.finalSquare));
                    Shake(0.2f, 0.05f);
                    yield return new WaitForSeconds(0.6f);
                }
                else if (r.kingResistedIce)
                {
                    hud.ShowMessage("The king is too warm to freeze!", normalMessageColor);
                    yield return piece.Hop(0.3f, 0.35f);
                }
                break;
        }

        yield return new WaitForSeconds(0.2f);
    }

    IEnumerator AnimateItem(ChessMoveResult r, ChessPieceScript piece)
    {
        board.CollectItem(r.finalSquare);

        if (r.item == ChessItem.Coin)
        {
            if (sounds != null)
                sounds.Coin();
            hud.ShowMessage("Coin! +" + ChessScoreScript.CoinPoints + " points", goodMessageColor);
            Celebrate(piece, 10);
        }
        else if (r.extraMove)
        {
            PlayGood();
            hud.ShowMessage("Magic crystal! One more move", goodMessageColor);
            Celebrate(piece, 20);
        }
        else
        {
            PlayGood();
            hud.ShowMessage("Magic crystal! But no extra move after check", normalMessageColor);
            Celebrate(piece, 10);
        }

        yield return piece.Hop(0.3f, 0.3f);
        yield return new WaitForSeconds(0.5f);
    }

    // A frozen piece shows how many turns it still has to wait, the ice breaks after that
    void UpdateFrozenPieces()
    {
        ChessBoardState state = game.Board;
        foreach (ChessPieceScript piece in pieces.Values)
        {
            if (piece.captured || piece.square < 0)
                continue;

            if (state.IsFrozen(piece.square))
            {
                piece.SetFrozen(true, state.FrozenTurnsLeft(piece.square));
            }
            else if (piece.IsFrozen)
            {
                piece.SetFrozen(false, 0);
                StartCoroutine(piece.Hop(0.25f, 0.3f));
                if (confetti != null)
                    confetti.Burst(piece.transform.position + Vector3.up * 0.3f, 8);
            }
        }
    }

    // The pieces must stand where the rules say (only a check for mistakes in the code)
    void CheckPieces()
    {
        foreach (KeyValuePair<int, ChessPieceScript> pair in pieces)
        {
            int square = game.Board.FindPiece(pair.Key);
            ChessPieceScript piece = pair.Value;
            bool ok = square < 0 ? piece.captured : square == piece.square && !piece.captured;
            if (!ok)
                Debug.LogWarning("Chess: " + piece.name + " is on " + piece.square + ", the rules say " + square);
        }
    }

    // ------------------------------------------------------------------ clicks of the player

    void Update()
    {
        // Time.deltaTime is 0 while the game is paused, so pauses are not counted
        if (!IsGameOver)
            GameTime += Time.deltaTime;
        hud.SetTime(GameTime);

        if (!waitingForHuman || PauseScript.IsPaused)
        {
            ClearHover();
            return;
        }

        // Buttons of the screen (pause) are not the board
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            ClearHover();
            return;
        }

        int square = SquareUnderMouse();
        UpdateHover(square);

        if (Input.GetMouseButtonDown(0))
            ClickSquare(square);
        else if (Input.GetMouseButtonDown(1))
            ClearSelection();
    }

    int SquareUnderMouse()
    {
        Camera cam = Camera.main;
        if (cam == null)
            return -1;

        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        int ground = board.SquareUnderRay(ray);

        // The bodies of the pieces can cover the square behind them,
        // so a square where the selected piece can go is chosen first
        if (selectedSquare >= 0 && IsTarget(ground))
            return ground;

        ChessPieceScript piece = PieceUnderRay(ray);
        if (piece != null)
            return piece.square;

        return ground;
    }

    ChessPieceScript PieceUnderRay(Ray ray)
    {
        ChessPieceScript best = null;
        float bestDistance = float.MaxValue;

        foreach (RaycastHit hit in Physics.RaycastAll(ray, 200f))
        {
            ChessPieceScript piece = hit.collider.GetComponentInParent<ChessPieceScript>();
            if (piece != null && !piece.captured && hit.distance < bestDistance)
            {
                best = piece;
                bestDistance = hit.distance;
            }
        }

        return best;
    }

    bool IsTarget(int square)
    {
        if (square < 0)
            return false;

        foreach (ChessMove move in selectedMoves)
            if (move.to == square)
                return true;
        return false;
    }

    void ClickSquare(int square)
    {
        // A square where the selected piece can go: that is the move
        if (selectedSquare >= 0)
        {
            foreach (ChessMove move in selectedMoves)
            {
                if (move.to == square)
                {
                    chosenMove = move;
                    moveChosen = true;
                    if (cursor != null)
                        cursor.ClickedButtonCursor();
                    return;
                }
            }
        }

        ChessBoardState state = game.Board;

        // One of the own pieces: it is selected
        if (square >= 0 && !state.IsEmpty(square) && state.colors[square] == game.SideToMove)
        {
            if (square == selectedSquare)
            {
                ClearSelection();
                return;
            }

            if (state.IsFrozen(square))
            {
                ClearSelection();
                hud.ShowMessage("Frozen! Wait " + state.FrozenTurnsLeft(square) + " more turn(s)", iceMessageColor);
                if (sounds != null)
                    sounds.Error();
                return;
            }

            List<ChessMove> moves = game.LegalMovesFrom(square);
            if (moves.Count == 0)
            {
                ClearSelection();
                hud.ShowMessage(state.InCheck(game.SideToMove) ? "Save your king first!" : "This piece can not move now",
                    badMessageColor);
                if (sounds != null)
                    sounds.Error();
                return;
            }

            Select(square, moves);
            return;
        }

        // Somewhere else: nothing is selected any more
        if (selectedSquare >= 0 && square >= 0 && sounds != null)
            sounds.Error();
        ClearSelection();
    }

    void Select(int square, List<ChessMove> moves)
    {
        ClearSelection();

        selectedSquare = square;
        selectedMoves = moves;
        board.ShowMoves(square, moves, game.Board);

        ChessPieceScript piece = PieceAt(square);
        if (piece != null)
            piece.SetSelected(true);

        if (sounds != null)
            sounds.Select();

        selectedHint = ChessGame.PieceName(game.Board.pieces[square]) + ": click a green dot or a red ring (right click = cancel)";
        hud.ShowHint(selectedHint);
        hoverSquare = -2;
    }

    void ClearSelection()
    {
        ChessPieceScript piece = selectedSquare >= 0 ? PieceAt(selectedSquare) : null;
        if (piece != null)
            piece.SetSelected(false);

        if (selectedSquare >= 0)
            hud.ShowHint(turnHint);

        selectedSquare = -1;
        selectedMoves = new List<ChessMove>();
        board.ClearMoves();
        hoverSquare = -2;
    }

    // Cursor effects and hints while the mouse moves over the board
    void UpdateHover(int square)
    {
        if (square == hoverSquare)
            return;

        hoverSquare = square;
        board.SetHover(square);

        if (hoverPiece != null)
            hoverPiece.SetHover(false);
        hoverPiece = null;

        ChessBoardState state = game.Board;
        bool target = IsTarget(square);
        bool capture = target && IsCaptureTarget(square);
        bool own = square >= 0 && !state.IsEmpty(square) && state.colors[square] == game.SideToMove;

        if (own && square != selectedSquare)
        {
            hoverPiece = PieceAt(square);
            if (hoverPiece != null)
            {
                hoverPiece.SetHover(true);
                if (sounds != null)
                    sounds.Hover();
            }
        }

        if (cursor != null)
        {
            if (capture)
                cursor.AttentionCursor();
            else if (target)
                cursor.OnButtonCursor();
            else if (own && game.HasMovesFrom(square))
                cursor.OnPropCursor();
            else
                cursor.DefaultCursor();
        }

        string info = SquareInfo(square);
        if (info == "")
            info = selectedSquare >= 0 ? selectedHint : turnHint;
        hud.ShowHint(info);
    }

    bool IsCaptureTarget(int square)
    {
        foreach (ChessMove move in selectedMoves)
            if (move.to == square && (move.isEnPassant || !game.Board.IsEmpty(square)))
                return true;
        return false;
    }

    // Moving the mouse away from the board (the cursor is left to the buttons)
    void ClearHover()
    {
        if (hoverSquare == -1)
            return;

        hoverSquare = -1;
        board.SetHover(-1);
        if (hoverPiece != null)
            hoverPiece.SetHover(false);
        hoverPiece = null;
    }

    // A text about the square under the mouse: a frozen piece, a magic square or an item
    string SquareInfo(int square)
    {
        if (square < 0)
            return "";

        ChessBoardState state = game.Board;
        if (state.IsFrozen(square))
            return "Frozen " + ChessGame.PieceName(state.pieces[square]).ToLower() + ": waits " +
                state.FrozenTurnsLeft(square) + " more turn(s)";

        if (state.fields[square] != ChessField.Normal)
            return ChessBoardScript.FieldDescription(state.fields[square]);

        if (state.items[square] != ChessItem.None)
            return ChessBoardScript.ItemDescription(state.items[square]);

        return "";
    }

    // ------------------------------------------------------------------ end of the game

    IEnumerator FinishGame()
    {
        IsGameOver = true;
        waitingForHuman = false;
        ClearSelection();
        ClearHover();
        board.ShowCheck(-1);
        if (cursor != null)
            cursor.DefaultCursor();
        if (turnMarker != null)
            turnMarker.gameObject.SetActive(false);
        RefreshHud();

        bool draw = game.IsDraw;
        ChessSide winner = game.Winner;
        bool twoHumans = isHuman[0] && isHuman[1];
        bool humanWon = !draw && isHuman[(int)winner];

        if (draw)
        {
            hud.ShowTurn("Draw!", ChessGame.StatusText(game.Status));
            hud.ShowMessage("Draw!", normalMessageColor);
            if (sounds != null)
                sounds.Turn();
        }
        else
        {
            hud.ShowTurn("Checkmate! " + playerNames[(int)winner] + " wins!", "Game over");
            hud.ShowMessage("Checkmate!", humanWon ? goodMessageColor : badMessageColor);

            if (sounds != null)
            {
                if (humanWon)
                    sounds.Win();
                else
                    sounds.Lose();
            }

            // The winners cheer, the losers are sad
            foreach (ChessPieceScript piece in pieces.Values)
            {
                if (!piece.captured)
                    piece.SetAnimation(piece.side == winner ? "attack" : "hurt");
            }

            ChessPieceScript king = KingOf(winner);
            if (king != null)
                StartCoroutine(WinConfetti(king));
        }

        // Every human player gets a result in the chess leaderboard
        int[] scores = new int[2];
        int[] places = new int[2];
        ChessScoreScript.Result[] results = new ChessScoreScript.Result[2];

        for (int i = 0; i < 2; i++)
        {
            results[i] = draw ? ChessScoreScript.Result.Draw
                : ((int)winner == i ? ChessScoreScript.Result.Win : ChessScoreScript.Result.Loss);

            if (!isHuman[i])
                continue;

            ChessPlayerStats stats = game.Stats[i];
            scores[i] = ChessScoreScript.Calculate(stats, results[i], GameTime);

            LeaderboardScript.Entry entry = new LeaderboardScript.Entry();
            entry.name = playerNames[i];
            entry.score = scores[i];
            entry.seconds = GameTime;
            entry.character = playerCharacters[i];
            entry.won = results[i] == ChessScoreScript.Result.Win;
            entry.goodTiles = stats.goodFields;
            entry.badTiles = stats.badFields;
            entry.coins = stats.coins;
            places[i] = LeaderboardScript.AddResult(entry, LeaderboardScript.Game.Chess);
        }

        yield return new WaitForSeconds(3f);

        foreach (ChessPieceScript piece in pieces.Values)
            if (!piece.captured)
                piece.SetAnimation("idle");

        string title;
        string subtitle;
        string statsText;
        string scoreText;
        Color color = gameOver.winColor;

        if (twoHumans)
        {
            title = draw ? "DRAW" : playerNames[(int)winner].ToUpper() + " WINS!";
            subtitle = draw ? ChessGame.StatusText(game.Status)
                : "Checkmate after " + game.Stats[(int)winner].moves + " moves";
            statsText = ChessScoreScript.Summary(playerNames[0], game.Stats[0], results[0], GameTime, magicSquares) + "\n\n" +
                ChessScoreScript.Summary(playerNames[1], game.Stats[1], results[1], GameTime, magicSquares);
            scoreText = "Both results are saved in the chess leaderboard";
        }
        else
        {
            title = draw ? "DRAW" : (humanWon ? "YOU WIN!" : "GAME OVER");
            if (!draw && !humanWon)
                color = gameOver.loseColor;

            subtitle = draw ? ChessGame.StatusText(game.Status)
                : (humanWon ? "Checkmate! You beat " + playerNames[1] : playerNames[1] + " gave you checkmate");
            statsText = ChessScoreScript.Explain(game.Stats[0], results[0], GameTime, magicSquares);
            scoreText = "SCORE: " + scores[0] + (places[0] > 0 ? "   (#" + places[0] + " in chess leaderboard)" : "");
        }

        gameOver.ShowResult(title, color, subtitle, statsText, scoreText);
    }

    // Several bursts of confetti over the winner
    IEnumerator WinConfetti(ChessPieceScript king)
    {
        for (int i = 0; i < 5; i++)
        {
            Celebrate(king, 30);
            StartCoroutine(king.Hop(0.4f, 0.35f));
            yield return new WaitForSeconds(0.45f);
        }
    }

    // ------------------------------------------------------------------ small helpers

    void RefreshHud()
    {
        hud.RefreshPlayers(game, game.SideToMove, IsGameOver);
    }

    // The square of a king in check blinks red
    void ShowCheck()
    {
        ChessSide side = game.SideToMove;
        board.ShowCheck(game.Board.InCheck(side) ? game.Board.FindKing(side) : -1);
    }

    ChessPieceScript PieceAt(int square)
    {
        if (square < 0)
            return null;

        int id = game.Board.ids[square];
        ChessPieceScript piece;
        if (id >= 0 && pieces.TryGetValue(id, out piece))
            return piece;
        return null;
    }

    ChessPieceScript KingOf(ChessSide side)
    {
        return PieceAt(game.Board.FindKing(side));
    }

    // White captured pieces stand on the left side of the board, black ones on the right side
    Vector3 NextGraveyardSpot(ChessSide side)
    {
        int index = graveyardCount[(int)side]++;
        int row = index % graveyardRowLength;
        int column = index / graveyardRowLength;
        bool white = side == ChessSide.White;

        Vector3 start = white ? whiteGraveyard : blackGraveyard;
        Vector3 offset = new Vector3((white ? -1f : 1f) * column * graveyardColumnSpacing, 0f, (white ? 1f : -1f) * row * graveyardSpacing);
        return board.transform.TransformPoint(start + offset);
    }

    float MoveSpeed()
    {
        // Settings > Move speed (1 = normal), read every time, so a change in the pause window works at once
        return Mathf.Clamp(PlayerPrefs.GetFloat("MoveSpeed", 1f), 0.5f, 2f);
    }

    static string SideName(ChessSide side)
    {
        return side == ChessSide.White ? "White" : "Black";
    }

    // The text of the legend panel. Plain chess has nothing to explain: then the text is empty
    // and the HUD hides the panel.
    string LegendText()
    {
        if (!magicSquares)
            return "";

        // The portal pair is read from the rules, so the text is always right
        string portals = "";
        for (int i = 0; i < ChessBoardState.Size; i++)
        {
            int other = game.Board.portalTargets[i];
            if (game.Board.fields[i] == ChessField.Portal && other > i)
                portals = " " + ChessBoardState.SquareName(i) + "-" + ChessBoardState.SquareName(other);
        }

        return "<b>MAGIC SQUARES</b>\n" +
            "<color=#8CE65A>Spring</color>  2 squares forward\n" +
            "<color=#FF7A3D>Lava</color>  2 squares back\n" +
            "<color=#C99BFF>Portal</color>" + portals + "\n" +
            "<color=#8FE3FF>Ice</color>  frozen for 2 turns\n" +
            "<color=#7FF0FF>Crystal</color>  one more move\n" +
            "<color=#FFD447>Coin</color>  +" + ChessScoreScript.CoinPoints + " points";
    }

    void PlayGood()
    {
        if (sounds != null)
            sounds.GoodTile();
    }

    void PlayBad()
    {
        if (sounds != null)
            sounds.BadTile();
    }

    void Celebrate(ChessPieceScript piece, int amount)
    {
        if (confetti != null && piece != null)
            confetti.Burst(piece.transform.position + Vector3.up * 0.5f, amount);
    }

    void Shake(float time, float amount)
    {
        if (cameraShake != null)
            cameraShake.Shake(time, amount);
    }
}
