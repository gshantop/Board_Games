using System.Collections.Generic;

// The computer player. It tries its moves and the answers of the other player
// a few moves deep (minimax with alpha-beta cutoffs) on copies of the board and
// picks the move with the best result. The magic squares work in these copies too,
// so the bot knows that lava pushes back and that a crystal gives one more move.
public class ChessBot
{
    // How many moves ahead the bot looks (3 = its move, the answer and its next move)
    public int searchDepth = 3;
    // After that, captures are still checked until nothing more can be taken
    public int captureDepth = 4;
    // Moves that are at most this much worse than the best one can be chosen too,
    // so the bot does not play the same game every time (100 = one pawn)
    public int randomness = 12;

    const int Infinity = 1000000;
    const int MateScore = 100000;

    static readonly int[] PieceScore = { 0, 100, 320, 330, 500, 900, 0 };

    // Bonus for good squares, from white's side (a1 = 0 ... h8 = 63). Black uses the mirror.
    static readonly int[] PawnTable =
    {
         0,  0,  0,  0,  0,  0,  0,  0,
         5,  5,  5, -5, -5,  5,  5,  5,
         2,  2,  5,  8,  8,  5,  2,  2,
         0,  0, 10, 20, 20, 10,  0,  0,
         5,  5, 12, 22, 22, 12,  5,  5,
        15, 15, 20, 30, 30, 20, 15, 15,
        40, 40, 40, 40, 40, 40, 40, 40,
         0,  0,  0,  0,  0,  0,  0,  0
    };

    static readonly int[] KnightTable =
    {
        -40, -25, -15, -15, -15, -15, -25, -40,
        -25, -10,   0,   5,   5,   0, -10, -25,
        -15,   5,  10,  15,  15,  10,   5, -15,
        -15,   0,  15,  20,  20,  15,   0, -15,
        -15,   5,  15,  20,  20,  15,   5, -15,
        -15,   0,  10,  15,  15,  10,   0, -15,
        -25, -10,   0,   0,   0,   0, -10, -25,
        -40, -25, -15, -15, -15, -15, -25, -40
    };

    static readonly int[] BishopTable =
    {
        -15, -10, -10, -10, -10, -10, -10, -15,
        -10,   8,   0,   0,   0,   0,   8, -10,
        -10,  10,  10,  10,  10,  10,  10, -10,
        -10,   0,  10,  12,  12,  10,   0, -10,
        -10,   5,   5,  12,  12,   5,   5, -10,
        -10,   0,   5,  10,  10,   5,   0, -10,
        -10,   0,   0,   0,   0,   0,   0, -10,
        -15, -10, -10, -10, -10, -10, -10, -15
    };

    static readonly int[] RookTable =
    {
         0,  0,  5, 10, 10,  5,  0,  0,
        -5,  0,  0,  0,  0,  0,  0, -5,
        -5,  0,  0,  0,  0,  0,  0, -5,
        -5,  0,  0,  0,  0,  0,  0, -5,
        -5,  0,  0,  0,  0,  0,  0, -5,
        -5,  0,  0,  0,  0,  0,  0, -5,
        10, 15, 15, 15, 15, 15, 15, 10,
         0,  0,  0,  0,  0,  0,  0,  0
    };

    static readonly int[] QueenTable =
    {
        -15, -10, -10, -5, -5, -10, -10, -15,
        -10,   0,   5,  0,  0,   0,   0, -10,
        -10,   5,   5,  5,  5,   5,   0, -10,
          0,   0,   5,  5,  5,   5,   0,  -5,
         -5,   0,   5,  5,  5,   5,   0,  -5,
        -10,   0,   5,  5,  5,   5,   0, -10,
        -10,   0,   0,  0,  0,   0,   0, -10,
        -15, -10, -10, -5, -5, -10, -10, -15
    };

    static readonly int[] KingTable =
    {
         20,  30,  10,   0,   0,  10,  30,  20,
         10,  10,  -5,  -5,  -5,  -5,  10,  10,
        -10, -20, -20, -20, -20, -20, -20, -10,
        -20, -30, -30, -40, -40, -30, -30, -20,
        -30, -40, -40, -50, -50, -40, -40, -30,
        -30, -40, -40, -50, -50, -40, -40, -30,
        -30, -40, -40, -50, -50, -40, -40, -30,
        -30, -40, -40, -50, -50, -40, -40, -30
    };

    // Without many pieces left the king should come to the middle and help
    static readonly int[] KingEndTable =
    {
        -30, -20, -10, -10, -10, -10, -20, -30,
        -20, -10,   0,   0,   0,   0, -10, -20,
        -10,   0,  15,  20,  20,  15,   0, -10,
        -10,   0,  20,  30,  30,  20,   0, -10,
        -10,   0,  20,  30,  30,  20,   0, -10,
        -10,   0,  15,  20,  20,  15,   0, -10,
        -20, -10,   0,   0,   0,   0, -10, -20,
        -30, -20, -10, -10, -10, -10, -20, -30
    };

    readonly System.Random random;
    // One board and one move list for every level of the search, so nothing new
    // has to be created while the bot is thinking
    ChessBoardState[] boards = new ChessBoardState[0];
    List<ChessMove>[] moveLists = new List<ChessMove>[0];
    readonly List<int> orderScores = new List<int>(64);

    public int NodesSearched { get; private set; }

    public ChessBot(int depth, int seed)
    {
        searchDepth = depth;
        random = new System.Random(seed);
    }

    // Returns an invalid move (from = -1) if there is no legal move
    public ChessMove ChooseMove(ChessBoardState position)
    {
        PrepareBuffers();
        NodesSearched = 0;

        ChessBoardState root = boards[0];
        root.CopyFrom(position);

        List<ChessMove> moves = moveLists[0];
        root.GenerateLegalMoves(moves);
        if (moves.Count == 0)
            return new ChessMove(-1, -1);

        OrderMoves(root, moves);

        // First every move gets its score, then one of the best moves is picked
        List<ChessMove> candidates = new List<ChessMove>();
        List<int> candidateScores = new List<int>();
        int best = -Infinity;

        foreach (ChessMove move in moves)
        {
            ChessBoardState child = boards[1];
            child.CopyFrom(root);
            child.ApplyMove(move, null);

            // Moves that are much worse than the best one only need to be shown to be worse
            int alpha = best == -Infinity ? -Infinity : best - randomness - 1;
            int score;
            if (child.sideToMove == root.sideToMove)
                score = Search(1, searchDepth - 1, alpha, Infinity);
            else
                score = -Search(1, searchDepth - 1, -Infinity, -alpha);

            candidates.Add(move);
            candidateScores.Add(score);
            if (score > best)
                best = score;
        }

        List<ChessMove> good = new List<ChessMove>();
        for (int i = 0; i < candidates.Count; i++)
            if (candidateScores[i] >= best - randomness)
                good.Add(candidates[i]);

        return good[random.Next(good.Count)];
    }

    void PrepareBuffers()
    {
        // The deepest level: normal search, the capture check and room for extra moves
        int levels = searchDepth + captureDepth + 3;
        if (boards.Length >= levels)
            return;

        boards = new ChessBoardState[levels];
        moveLists = new List<ChessMove>[levels];
        for (int i = 0; i < levels; i++)
        {
            boards[i] = new ChessBoardState();
            moveLists[i] = new List<ChessMove>(64);
        }
    }

    // Score from the side of the player who moves on boards[ply]
    int Search(int ply, int depth, int alpha, int beta)
    {
        ChessBoardState board = boards[ply];
        NodesSearched++;

        if (depth <= 0 || ply >= boards.Length - 2)
            return CaptureSearch(ply, alpha, beta, captureDepth);

        List<ChessMove> moves = moveLists[ply];
        board.GenerateLegalMoves(moves);

        if (moves.Count == 0)
        {
            // Checkmate (a quicker mate is better) or stalemate
            return board.InCheck(board.sideToMove) ? -MateScore + ply : 0;
        }

        if (board.halfMoveClock >= 100)
            return 0;

        OrderMoves(board, moves);
        int best = -Infinity;

        for (int i = 0; i < moves.Count; i++)
        {
            ChessBoardState child = boards[ply + 1];
            child.CopyFrom(board);
            child.ApplyMove(moves[i], null);

            int score;
            // After a crystal the same player moves again, so the score is not turned around
            if (child.sideToMove == board.sideToMove)
                score = Search(ply + 1, depth - 1, alpha, beta);
            else
                score = -Search(ply + 1, depth - 1, -beta, -alpha);

            if (score > best)
                best = score;
            if (score > alpha)
                alpha = score;
            if (alpha >= beta)
                break;
        }

        return best;
    }

    // Only captures, so the bot does not stop thinking in the middle of an exchange
    int CaptureSearch(int ply, int alpha, int beta, int depthLeft)
    {
        ChessBoardState board = boards[ply];
        NodesSearched++;

        int standPat = Evaluate(board);
        if (depthLeft <= 0 || ply >= boards.Length - 1)
            return standPat;
        if (standPat >= beta)
            return standPat;
        if (standPat > alpha)
            alpha = standPat;

        List<ChessMove> moves = moveLists[ply];
        board.GenerateLegalMoves(moves, true);
        OrderMoves(board, moves);

        int best = standPat;
        for (int i = 0; i < moves.Count; i++)
        {
            ChessBoardState child = boards[ply + 1];
            child.CopyFrom(board);
            child.ApplyMove(moves[i], null);

            int score;
            if (child.sideToMove == board.sideToMove)
                score = CaptureSearch(ply + 1, alpha, beta, depthLeft - 1);
            else
                score = -CaptureSearch(ply + 1, -beta, -alpha, depthLeft - 1);

            if (score > best)
                best = score;
            if (score > alpha)
                alpha = score;
            if (alpha >= beta)
                break;
        }

        return best;
    }

    // Good moves first (captures of big pieces with small pieces), then alpha-beta cuts more
    void OrderMoves(ChessBoardState board, List<ChessMove> moves)
    {
        orderScores.Clear();
        for (int i = 0; i < moves.Count; i++)
            orderScores.Add(MoveOrderScore(board, moves[i]));

        // Insertion sort: the lists are short
        for (int i = 1; i < moves.Count; i++)
        {
            ChessMove move = moves[i];
            int score = orderScores[i];
            int j = i - 1;
            while (j >= 0 && orderScores[j] < score)
            {
                moves[j + 1] = moves[j];
                orderScores[j + 1] = orderScores[j];
                j--;
            }
            moves[j + 1] = move;
            orderScores[j + 1] = score;
        }
    }

    int MoveOrderScore(ChessBoardState board, ChessMove move)
    {
        int score = 0;
        ChessPieceType victim = move.isEnPassant ? ChessPieceType.Pawn : board.pieces[move.to];

        if (victim != ChessPieceType.None)
            score += 10 * PieceScore[(int)victim] - PieceScore[(int)board.pieces[move.from]] / 10 + 10000;
        if (move.isPromotion)
            score += 8000;
        if (board.items[move.to] == ChessItem.Crystal)
            score += 500;
        if (board.fields[move.to] == ChessField.Spring)
            score += 50;

        return score;
    }

    // Score of the position for the player who moves now (100 = one pawn)
    public static int Evaluate(ChessBoardState board)
    {
        int score = 0;
        int heavyPieces = 0;

        for (int square = 0; square < ChessBoardState.Size; square++)
        {
            ChessPieceType type = board.pieces[square];
            if (type == ChessPieceType.Queen || type == ChessPieceType.Rook)
                heavyPieces++;
        }

        bool endgame = heavyPieces <= 2;

        for (int square = 0; square < ChessBoardState.Size; square++)
        {
            ChessPieceType type = board.pieces[square];
            if (type == ChessPieceType.None)
                continue;

            ChessSide side = board.colors[square];
            // The tables are made for white, black looks at them upside down
            int tableSquare = side == ChessSide.White ? square : square ^ 56;

            int value = PieceScore[(int)type];
            switch (type)
            {
                case ChessPieceType.Pawn: value += PawnTable[tableSquare]; break;
                case ChessPieceType.Knight: value += KnightTable[tableSquare]; break;
                case ChessPieceType.Bishop: value += BishopTable[tableSquare]; break;
                case ChessPieceType.Rook: value += RookTable[tableSquare]; break;
                case ChessPieceType.Queen: value += QueenTable[tableSquare]; break;
                case ChessPieceType.King:
                    value += endgame ? KingEndTable[tableSquare] : KingTable[tableSquare];
                    break;
            }

            // A frozen piece is less useful for a while
            if (board.IsFrozen(square))
                value -= 10 + 5 * board.FrozenTurnsLeft(square);

            score += side == ChessSide.White ? value : -value;
        }

        return board.sideToMove == ChessSide.White ? score : -score;
    }
}
