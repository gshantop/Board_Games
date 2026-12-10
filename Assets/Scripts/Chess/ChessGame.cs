using System.Collections.Generic;

// Numbers of one player for the score and the game over window
public class ChessPlayerStats
{
    public int moves;
    public int captures;
    // Value of the captured pieces: pawn 1, knight 3, bishop 3, rook 5, queen 9
    public int capturedValue;
    // Spring, portal forward, crystal
    public int goodFields;
    // Lava, ice, portal back
    public int badFields;
    public int coins;
    public int crystals;
    public int checks;
    public int promotions;
}

// One game of chess: the board, whose turn it is, the move history and the end of the game.
// The scene asks this class which moves are allowed and tells it which move was chosen.
public class ChessGame
{
    public ChessBoardState Board { get; private set; }
    public ChessStatus Status { get; private set; }
    // The player who gave checkmate (only used when Status is Checkmate)
    public ChessSide Winner { get; private set; }
    public readonly List<string> History = new List<string>();
    public readonly ChessPlayerStats[] Stats = { new ChessPlayerStats(), new ChessPlayerStats() };

    readonly List<ChessMove> legalMoves = new List<ChessMove>();
    readonly Dictionary<string, int> positionCount = new Dictionary<string, int>();

    public ChessGame(ChessBoardState start)
    {
        Board = start;
        RememberPosition();
        UpdateStatus();
    }

    // A new game from the normal start position (with or without the magic squares)
    public static ChessGame CreateStandard(bool magicSquares)
    {
        return new ChessGame(ChessBoardState.CreateStandard(magicSquares));
    }

    public ChessSide SideToMove
    {
        get { return Board.sideToMove; }
    }

    public bool IsOver
    {
        get { return Status != ChessStatus.Playing; }
    }

    public bool IsDraw
    {
        get { return IsOver && Status != ChessStatus.Checkmate; }
    }

    // All moves the current player can make (the list must not be changed)
    public List<ChessMove> LegalMoves
    {
        get { return legalMoves; }
    }

    public List<ChessMove> LegalMovesFrom(int square)
    {
        List<ChessMove> result = new List<ChessMove>();
        foreach (ChessMove move in legalMoves)
            if (move.from == square)
                result.Add(move);
        return result;
    }

    public bool TryGetMove(int from, int to, out ChessMove found)
    {
        foreach (ChessMove move in legalMoves)
        {
            if (move.from == from && move.to == to)
            {
                found = move;
                return true;
            }
        }

        found = new ChessMove(-1, -1);
        return false;
    }

    public bool HasMovesFrom(int square)
    {
        foreach (ChessMove move in legalMoves)
            if (move.from == square)
                return true;
        return false;
    }

    // Plays a move that must be in LegalMoves and returns what happened
    public ChessMoveResult Play(ChessMove move)
    {
        ChessMoveResult result = new ChessMoveResult();
        string notation = MoveText(move);

        Board.ApplyMove(move, result);
        UpdateStats(result);
        RememberPosition();
        UpdateStatus();

        if (Status == ChessStatus.Checkmate)
            notation += "#";
        else if (result.givesCheck)
            notation += "+";

        result.notation = notation;
        result.statusAfter = Status;
        History.Add(notation);
        return result;
    }

    void UpdateStats(ChessMoveResult result)
    {
        ChessPlayerStats stats = Stats[(int)result.side];
        stats.moves++;

        if (result.IsCapture)
        {
            stats.captures++;
            stats.capturedValue += PieceValue(result.capturedType);
        }

        if (result.LandedOnGoodField)
            stats.goodFields++;
        if (result.LandedOnBadField)
            stats.badFields++;

        if (result.item == ChessItem.Coin)
            stats.coins++;
        if (result.item == ChessItem.Crystal)
        {
            stats.crystals++;
            stats.goodFields++;
        }

        if (result.givesCheck)
            stats.checks++;
        if (result.promoted)
            stats.promotions++;
    }

    void RememberPosition()
    {
        string key = Board.PositionKey();
        int count;
        positionCount.TryGetValue(key, out count);
        positionCount[key] = count + 1;
    }

    void UpdateStatus()
    {
        Board.GenerateLegalMoves(legalMoves);
        ChessSide side = Board.sideToMove;

        if (legalMoves.Count == 0)
        {
            if (Board.InCheck(side))
            {
                Status = ChessStatus.Checkmate;
                Winner = ChessBoardState.Opponent(side);
            }
            else
            {
                Status = ChessStatus.Stalemate;
            }
            return;
        }

        int count;
        positionCount.TryGetValue(Board.PositionKey(), out count);

        if (Board.halfMoveClock >= 100)
            Status = ChessStatus.DrawFiftyMoves;
        else if (count >= 3)
            Status = ChessStatus.DrawRepetition;
        else if (Board.HasInsufficientMaterial())
            Status = ChessStatus.DrawMaterial;
        else
            Status = ChessStatus.Playing;

        if (Status != ChessStatus.Playing)
            legalMoves.Clear();
    }

    // The move as text, for example "Nb1-c3", "e4xd5", "O-O" or "e7-e8=Q"
    public string MoveText(ChessMove move)
    {
        if (move.isCastling)
            return move.to > move.from ? "O-O" : "O-O-O";

        ChessPieceType type = Board.pieces[move.from];
        bool capture = move.isEnPassant || !Board.IsEmpty(move.to);

        string text = PieceLetter(type) + ChessBoardState.SquareName(move.from) +
            (capture ? "x" : "-") + ChessBoardState.SquareName(move.to);

        if (move.isPromotion)
            text += "=Q";

        return text;
    }

    public static string PieceLetter(ChessPieceType type)
    {
        switch (type)
        {
            case ChessPieceType.Knight: return "N";
            case ChessPieceType.Bishop: return "B";
            case ChessPieceType.Rook: return "R";
            case ChessPieceType.Queen: return "Q";
            case ChessPieceType.King: return "K";
            default: return "";
        }
    }

    public static string PieceName(ChessPieceType type)
    {
        switch (type)
        {
            case ChessPieceType.Pawn: return "Pawn";
            case ChessPieceType.Knight: return "Knight";
            case ChessPieceType.Bishop: return "Bishop";
            case ChessPieceType.Rook: return "Rook";
            case ChessPieceType.Queen: return "Queen";
            case ChessPieceType.King: return "King";
            default: return "";
        }
    }

    public static int PieceValue(ChessPieceType type)
    {
        switch (type)
        {
            case ChessPieceType.Pawn: return 1;
            case ChessPieceType.Knight: return 3;
            case ChessPieceType.Bishop: return 3;
            case ChessPieceType.Rook: return 5;
            case ChessPieceType.Queen: return 9;
            default: return 0;
        }
    }

    public static string StatusText(ChessStatus status)
    {
        switch (status)
        {
            case ChessStatus.Checkmate: return "Checkmate";
            case ChessStatus.Stalemate: return "Stalemate";
            case ChessStatus.DrawFiftyMoves: return "Draw: 50 moves without a capture";
            case ChessStatus.DrawRepetition: return "Draw: the same position 3 times";
            case ChessStatus.DrawMaterial: return "Draw: nobody can checkmate";
            default: return "";
        }
    }
}
