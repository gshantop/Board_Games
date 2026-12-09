// Small types that are shared by the chess rules (ChessBoardState, ChessGame),
// the computer player (ChessBot) and the Unity scripts of the Chess scene.

public enum ChessPieceType
{
    None = 0,
    Pawn = 1,
    Knight = 2,
    Bishop = 3,
    Rook = 4,
    Queen = 5,
    King = 6
}

public enum ChessSide
{
    White = 0,
    Black = 1
}

// Magic squares of the board. They stay on the board for the whole game and work
// for the piece that finishes its move on them.
public enum ChessField
{
    Normal,
    Spring,   // good: the piece jumps 2 squares forward (towards the enemy)
    Lava,     // bad: the piece is pushed up to 2 squares back
    Portal,   // takes the piece to the other portal of the pair (if it is free)
    Ice       // bad: the piece freezes and can not move during the next 2 turns of its player
}

// Things that lie on a square until a piece stops there and picks them up
public enum ChessItem
{
    None,
    Crystal,  // good: the player makes one more move at once
    Coin      // good: extra points for the leaderboard
}

public enum ChessStatus
{
    Playing,
    Checkmate,
    Stalemate,
    DrawFiftyMoves,
    DrawRepetition,
    DrawMaterial
}

// One move as the chess rules see it: from one square to another.
// Squares are numbered 0 - 63: a1 = 0, b1 = 1 ... h1 = 7, a2 = 8 ... h8 = 63.
public struct ChessMove
{
    public int from;
    public int to;
    public bool isCastling;
    public bool isEnPassant;
    public bool isDoubleStep;
    // A pawn that reaches the last row always becomes a queen in this game
    public bool isPromotion;

    public ChessMove(int from, int to)
    {
        this.from = from;
        this.to = to;
        isCastling = false;
        isEnPassant = false;
        isDoubleStep = false;
        isPromotion = false;
    }

    public bool IsValid
    {
        get { return from >= 0 && to >= 0 && from != to; }
    }

    public bool SameAs(ChessMove other)
    {
        return from == other.from && to == other.to;
    }
}

// Everything that happened during one move. The Chess scene uses it to play the
// right animations, sounds and messages, and to count the points.
public class ChessMoveResult
{
    public ChessSide side;
    public int pieceId = -1;
    public ChessPieceType pieceType;       // the type before a promotion
    public int from = -1;
    public int to = -1;                    // where the normal chess move ends
    public int finalSquare = -1;           // where the piece is after a magic square moved it

    public int capturedId = -1;
    public ChessPieceType capturedType = ChessPieceType.None;
    public int capturedSquare = -1;        // differs from "to" only for en passant

    public int rookId = -1;                // castling: the rook moves too
    public int rookFrom = -1;
    public int rookTo = -1;

    public bool promoted;                  // the pawn became a queen
    public ChessField field = ChessField.Normal; // the magic square under the piece after the move
    public bool fieldMoved;                // a spring, lava or portal moved the piece
    public bool frozen;                    // the piece got frozen on ice
    public bool kingResistedIce;           // kings can not be frozen
    public bool portalBlocked;             // the other portal was taken, so nothing happened
    public ChessItem item = ChessItem.None;// what the piece picked up on its final square
    public bool extraMove;                 // the same player moves once more
    public bool extraMoveLost;             // a crystal was taken, but the move gave check

    public bool givesCheck;
    public ChessStatus statusAfter = ChessStatus.Playing;
    public string notation = "";

    public bool IsCapture
    {
        get { return capturedType != ChessPieceType.None; }
    }

    public bool IsCastling
    {
        get { return rookId >= 0; }
    }

    // Lucky squares help the player, unlucky squares slow the player down
    public bool LandedOnGoodField
    {
        get
        {
            if (field == ChessField.Spring && fieldMoved)
                return true;

            // A portal is lucky when it takes the piece forward (towards the enemy)
            return field == ChessField.Portal && fieldMoved && ForwardRows(to, finalSquare) > 0;
        }
    }

    public bool LandedOnBadField
    {
        get
        {
            if ((field == ChessField.Lava && fieldMoved) || frozen)
                return true;

            return field == ChessField.Portal && fieldMoved && ForwardRows(to, finalSquare) < 0;
        }
    }

    // How many rows the piece moved towards the enemy (negative = back)
    public int ForwardRows(int a, int b)
    {
        int rows = b / 8 - a / 8;
        return side == ChessSide.White ? rows : -rows;
    }
}
