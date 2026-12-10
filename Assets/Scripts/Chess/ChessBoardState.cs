using System.Collections.Generic;
using System.Text;

// The chess position and all the rules: how every piece moves, check, castling,
// en passant, promotion and the magic squares of this game.
// It does not use Unity, so it can be tested on its own, and the computer player
// can try thousands of moves on copies of the board without moving any character.
public class ChessBoardState
{
    public const int Size = 64;

    // What stands on every square (squares: a1 = 0, b1 = 1 ... h1 = 7, a2 = 8 ... h8 = 63)
    public readonly ChessPieceType[] pieces = new ChessPieceType[Size];
    public readonly ChessSide[] colors = new ChessSide[Size];
    // Every piece has its own number, so the scene knows which character belongs to it
    public readonly int[] ids = new int[Size];
    // A frozen piece can move again when its player has made this many moves
    public readonly int[] frozenUntil = new int[Size];
    // Coins and crystals that are still lying on the board
    public readonly ChessItem[] items = new ChessItem[Size];

    // Magic squares and portal pairs. They do not change during the game,
    // so the copies of the board share the same arrays.
    public ChessField[] fields = new ChessField[Size];
    public int[] portalTargets = new int[Size];

    public ChessSide sideToMove = ChessSide.White;
    // 0 - white short castling, 1 - white long, 2 - black short, 3 - black long
    public readonly bool[] castling = new bool[4];
    // The square a pawn jumped over with its double step (-1 if there is none)
    public int enPassantSquare = -1;
    // Moves since the last capture or pawn move (for the 50 move rule)
    public int halfMoveClock;
    // How many moves each player has made (the ice counts the turns with it)
    public readonly int[] movesMade = new int[2];

    // A spare board for checking if a move would leave the own king in check
    ChessBoardState scratch;
    readonly List<ChessMove> pseudoMoves = new List<ChessMove>(64);

    // Knight jumps and king steps (file change, rank change)
    static readonly int[] KnightFile = { 1, 2, 2, 1, -1, -2, -2, -1 };
    static readonly int[] KnightRank = { 2, 1, -1, -2, -2, -1, 1, 2 };
    static readonly int[] KingFile = { 1, 1, 0, -1, -1, -1, 0, 1 };
    static readonly int[] KingRank = { 0, 1, 1, 1, 0, -1, -1, -1 };
    // Directions of the sliding pieces: 0 - 3 straight (rook), 4 - 7 diagonal (bishop)
    static readonly int[] DirFile = { 1, -1, 0, 0, 1, 1, -1, -1 };
    static readonly int[] DirRank = { 0, 0, 1, -1, 1, -1, 1, -1 };

    public ChessBoardState()
    {
        for (int i = 0; i < Size; i++)
        {
            ids[i] = -1;
            portalTargets[i] = -1;
        }
    }

    // ------------------------------------------------------------------ setup

    // The normal chess start position.
    // magicSquares = true: also the springs, lava, ice, portals, coins and crystals
    // (the scene switches them off: there it is plain chess on a black and white board)
    public static ChessBoardState CreateStandard(bool magicSquares)
    {
        ChessBoardState board = new ChessBoardState();
        board.SetupStandardPieces();
        board.SetupDefaultMagic(magicSquares);
        return board;
    }

    public void Clear()
    {
        for (int i = 0; i < Size; i++)
        {
            pieces[i] = ChessPieceType.None;
            colors[i] = ChessSide.White;
            ids[i] = -1;
            frozenUntil[i] = 0;
            items[i] = ChessItem.None;
        }

        sideToMove = ChessSide.White;
        for (int i = 0; i < 4; i++)
            castling[i] = false;
        enPassantSquare = -1;
        halfMoveClock = 0;
        movesMade[0] = 0;
        movesMade[1] = 0;
    }

    public void SetupStandardPieces()
    {
        Clear();

        ChessPieceType[] backRow =
        {
            ChessPieceType.Rook, ChessPieceType.Knight, ChessPieceType.Bishop, ChessPieceType.Queen,
            ChessPieceType.King, ChessPieceType.Bishop, ChessPieceType.Knight, ChessPieceType.Rook
        };

        // White pieces get the numbers 0 - 15, black pieces 16 - 31
        int nextId = 0;
        for (int file = 0; file < 8; file++)
            Place(Square(file, 0), backRow[file], ChessSide.White, nextId++);
        for (int file = 0; file < 8; file++)
            Place(Square(file, 1), ChessPieceType.Pawn, ChessSide.White, nextId++);
        for (int file = 0; file < 8; file++)
            Place(Square(file, 7), backRow[file], ChessSide.Black, nextId++);
        for (int file = 0; file < 8; file++)
            Place(Square(file, 6), ChessPieceType.Pawn, ChessSide.Black, nextId++);

        for (int i = 0; i < 4; i++)
            castling[i] = true;
    }

    // The magic squares and items are placed symmetrically, so both players have the same chances:
    //   springs c4 f5, lava f4 c5, ice d3 e6, portals a4 <-> h5,
    //   crystals g4 b5, coins e4 d5 b3 g6
    // magicSquares = false: all squares are normal and there are no items (plain chess)
    public void SetupDefaultMagic(bool magicSquares)
    {
        for (int i = 0; i < Size; i++)
        {
            fields[i] = ChessField.Normal;
            portalTargets[i] = -1;
            items[i] = ChessItem.None;
        }

        if (!magicSquares)
            return;

        fields[ParseSquare("c4")] = ChessField.Spring;
        fields[ParseSquare("f5")] = ChessField.Spring;
        fields[ParseSquare("f4")] = ChessField.Lava;
        fields[ParseSquare("c5")] = ChessField.Lava;
        fields[ParseSquare("d3")] = ChessField.Ice;
        fields[ParseSquare("e6")] = ChessField.Ice;
        SetPortalPair(ParseSquare("a4"), ParseSquare("h5"));

        items[ParseSquare("g4")] = ChessItem.Crystal;
        items[ParseSquare("b5")] = ChessItem.Crystal;
        items[ParseSquare("e4")] = ChessItem.Coin;
        items[ParseSquare("d5")] = ChessItem.Coin;
        items[ParseSquare("b3")] = ChessItem.Coin;
        items[ParseSquare("g6")] = ChessItem.Coin;
    }

    public void SetPortalPair(int a, int b)
    {
        fields[a] = ChessField.Portal;
        fields[b] = ChessField.Portal;
        portalTargets[a] = b;
        portalTargets[b] = a;
    }

    public void Place(int square, ChessPieceType type, ChessSide side, int id)
    {
        pieces[square] = type;
        colors[square] = side;
        ids[square] = id;
        frozenUntil[square] = 0;
    }

    public void CopyFrom(ChessBoardState other)
    {
        System.Array.Copy(other.pieces, pieces, Size);
        System.Array.Copy(other.colors, colors, Size);
        System.Array.Copy(other.ids, ids, Size);
        System.Array.Copy(other.frozenUntil, frozenUntil, Size);
        System.Array.Copy(other.items, items, Size);
        fields = other.fields;
        portalTargets = other.portalTargets;

        sideToMove = other.sideToMove;
        for (int i = 0; i < 4; i++)
            castling[i] = other.castling[i];
        enPassantSquare = other.enPassantSquare;
        halfMoveClock = other.halfMoveClock;
        movesMade[0] = other.movesMade[0];
        movesMade[1] = other.movesMade[1];
    }

    public ChessBoardState Clone()
    {
        ChessBoardState copy = new ChessBoardState();
        copy.CopyFrom(this);
        return copy;
    }

    // ------------------------------------------------------------------ small helpers

    public static int FileOf(int square) { return square % 8; }
    public static int RankOf(int square) { return square / 8; }
    public static int Square(int file, int rank) { return rank * 8 + file; }

    public static bool InBoard(int file, int rank)
    {
        return file >= 0 && file < 8 && rank >= 0 && rank < 8;
    }

    public static ChessSide Opponent(ChessSide side)
    {
        return side == ChessSide.White ? ChessSide.Black : ChessSide.White;
    }

    // White moves up the board (rank grows), black moves down
    public static int Forward(ChessSide side)
    {
        return side == ChessSide.White ? 1 : -1;
    }

    public static int BackRank(ChessSide side)
    {
        return side == ChessSide.White ? 0 : 7;
    }

    public static int LastRank(ChessSide side)
    {
        return side == ChessSide.White ? 7 : 0;
    }

    public static string SquareName(int square)
    {
        if (square < 0 || square >= Size)
            return "-";
        return ((char)('a' + FileOf(square))).ToString() + (RankOf(square) + 1);
    }

    // "e4" -> 28, returns -1 for a wrong name
    public static int ParseSquare(string name)
    {
        if (string.IsNullOrEmpty(name) || name.Length != 2)
            return -1;

        int file = name[0] - 'a';
        int rank = name[1] - '1';
        return InBoard(file, rank) ? Square(file, rank) : -1;
    }

    public bool IsEmpty(int square)
    {
        return pieces[square] == ChessPieceType.None;
    }

    bool Is(int square, ChessPieceType type, ChessSide side)
    {
        return pieces[square] == type && colors[square] == side;
    }

    public bool IsFrozen(int square)
    {
        return pieces[square] != ChessPieceType.None &&
            frozenUntil[square] > movesMade[(int)colors[square]];
    }

    // How many of its player's turns the piece still has to wait
    public int FrozenTurnsLeft(int square)
    {
        if (!IsFrozen(square))
            return 0;
        return frozenUntil[square] - movesMade[(int)colors[square]];
    }

    public int FindKing(ChessSide side)
    {
        for (int i = 0; i < Size; i++)
            if (pieces[i] == ChessPieceType.King && colors[i] == side)
                return i;
        return -1;
    }

    public int FindPiece(int id)
    {
        for (int i = 0; i < Size; i++)
            if (pieces[i] != ChessPieceType.None && ids[i] == id)
                return i;
        return -1;
    }

    // ------------------------------------------------------------------ check

    // Can a piece of "attacker" capture something on this square?
    // Frozen pieces still attack: they can not walk, but they still guard their squares.
    public bool IsAttacked(int square, ChessSide attacker)
    {
        int file = FileOf(square);
        int rank = RankOf(square);

        // Pawns attack one row forward diagonally, so look one row back from the square
        int pawnRank = rank - Forward(attacker);
        if (pawnRank >= 0 && pawnRank < 8)
        {
            if (file > 0 && Is(Square(file - 1, pawnRank), ChessPieceType.Pawn, attacker))
                return true;
            if (file < 7 && Is(Square(file + 1, pawnRank), ChessPieceType.Pawn, attacker))
                return true;
        }

        for (int i = 0; i < 8; i++)
        {
            int f = file + KnightFile[i];
            int r = rank + KnightRank[i];
            if (InBoard(f, r) && Is(Square(f, r), ChessPieceType.Knight, attacker))
                return true;

            f = file + KingFile[i];
            r = rank + KingRank[i];
            if (InBoard(f, r) && Is(Square(f, r), ChessPieceType.King, attacker))
                return true;
        }

        for (int d = 0; d < 8; d++)
        {
            int f = file + DirFile[d];
            int r = rank + DirRank[d];

            while (InBoard(f, r))
            {
                int s = Square(f, r);
                if (pieces[s] != ChessPieceType.None)
                {
                    if (colors[s] == attacker)
                    {
                        ChessPieceType type = pieces[s];
                        bool straight = d < 4;
                        if (type == ChessPieceType.Queen ||
                            (straight && type == ChessPieceType.Rook) ||
                            (!straight && type == ChessPieceType.Bishop))
                            return true;
                    }
                    break;
                }

                f += DirFile[d];
                r += DirRank[d];
            }
        }

        return false;
    }

    public bool InCheck(ChessSide side)
    {
        int king = FindKing(side);
        return king >= 0 && IsAttacked(king, Opponent(side));
    }

    // ------------------------------------------------------------------ moves

    // All moves that follow the rules for the player whose turn it is
    public void GenerateLegalMoves(List<ChessMove> moves)
    {
        GenerateLegalMoves(moves, false);
    }

    // capturesOnly is used by the computer player when it checks the exchanges to the end
    public void GenerateLegalMoves(List<ChessMove> moves, bool capturesOnly)
    {
        moves.Clear();
        GeneratePseudoMoves(pseudoMoves);

        foreach (ChessMove move in pseudoMoves)
        {
            if (capturesOnly && !IsCaptureOrPromotion(move))
                continue;

            if (IsLegal(move))
                moves.Add(move);
        }
    }

    public bool IsCaptureOrPromotion(ChessMove move)
    {
        return move.isEnPassant || move.isPromotion || pieces[move.to] != ChessPieceType.None;
    }

    // A move is allowed if the own king is not in check after it
    // (the magic square under the piece is part of the move, so it is tried too)
    public bool IsLegal(ChessMove move)
    {
        if (scratch == null)
            scratch = new ChessBoardState();

        ChessSide us = sideToMove;
        scratch.CopyFrom(this);
        scratch.ApplyMove(move, null);
        return !scratch.InCheck(us);
    }

    // Moves of all pieces of the player, without checking the own king.
    // Frozen pieces have no moves.
    public void GeneratePseudoMoves(List<ChessMove> moves)
    {
        moves.Clear();
        ChessSide us = sideToMove;

        for (int square = 0; square < Size; square++)
        {
            if (pieces[square] == ChessPieceType.None || colors[square] != us || IsFrozen(square))
                continue;

            switch (pieces[square])
            {
                case ChessPieceType.Pawn:
                    AddPawnMoves(square, us, moves);
                    break;
                case ChessPieceType.Knight:
                    AddSteps(square, us, KnightFile, KnightRank, moves);
                    break;
                case ChessPieceType.Bishop:
                    AddSlides(square, us, 4, 8, moves);
                    break;
                case ChessPieceType.Rook:
                    AddSlides(square, us, 0, 4, moves);
                    break;
                case ChessPieceType.Queen:
                    AddSlides(square, us, 0, 8, moves);
                    break;
                case ChessPieceType.King:
                    AddSteps(square, us, KingFile, KingRank, moves);
                    AddCastling(square, us, moves);
                    break;
            }
        }
    }

    void AddPawnMoves(int square, ChessSide us, List<ChessMove> moves)
    {
        int file = FileOf(square);
        int rank = RankOf(square);
        int dir = Forward(us);
        int nextRank = rank + dir;
        if (nextRank < 0 || nextRank > 7)
            return;

        // One step forward, and two steps from the start row
        int one = Square(file, nextRank);
        if (IsEmpty(one))
        {
            AddPawnMove(square, one, us, moves);

            int startRank = us == ChessSide.White ? 1 : 6;
            if (rank == startRank)
            {
                int two = Square(file, rank + 2 * dir);
                if (IsEmpty(two))
                {
                    ChessMove move = new ChessMove(square, two);
                    move.isDoubleStep = true;
                    moves.Add(move);
                }
            }
        }

        // Captures to the front left and front right
        for (int side = -1; side <= 1; side += 2)
        {
            int f = file + side;
            if (f < 0 || f > 7)
                continue;

            int target = Square(f, nextRank);
            if (!IsEmpty(target))
            {
                if (colors[target] != us)
                    AddPawnMove(square, target, us, moves);
            }
            else if (target == enPassantSquare)
            {
                // The enemy pawn that made the double step stands next to this pawn
                int victim = Square(f, rank);
                if (Is(victim, ChessPieceType.Pawn, Opponent(us)))
                {
                    ChessMove move = new ChessMove(square, target);
                    move.isEnPassant = true;
                    moves.Add(move);
                }
            }
        }
    }

    void AddPawnMove(int from, int to, ChessSide us, List<ChessMove> moves)
    {
        ChessMove move = new ChessMove(from, to);
        move.isPromotion = RankOf(to) == LastRank(us);
        moves.Add(move);
    }

    // Knight and king: one jump or step in every direction
    void AddSteps(int square, ChessSide us, int[] fileSteps, int[] rankSteps, List<ChessMove> moves)
    {
        int file = FileOf(square);
        int rank = RankOf(square);

        for (int i = 0; i < fileSteps.Length; i++)
        {
            int f = file + fileSteps[i];
            int r = rank + rankSteps[i];
            if (!InBoard(f, r))
                continue;

            int target = Square(f, r);
            if (IsEmpty(target) || colors[target] != us)
                moves.Add(new ChessMove(square, target));
        }
    }

    // Bishop, rook and queen: move along a line until something is in the way
    void AddSlides(int square, ChessSide us, int firstDir, int lastDir, List<ChessMove> moves)
    {
        int file = FileOf(square);
        int rank = RankOf(square);

        for (int d = firstDir; d < lastDir; d++)
        {
            int f = file + DirFile[d];
            int r = rank + DirRank[d];

            while (InBoard(f, r))
            {
                int target = Square(f, r);
                if (IsEmpty(target))
                {
                    moves.Add(new ChessMove(square, target));
                }
                else
                {
                    if (colors[target] != us)
                        moves.Add(new ChessMove(square, target));
                    break;
                }

                f += DirFile[d];
                r += DirRank[d];
            }
        }
    }

    void AddCastling(int square, ChessSide us, List<ChessMove> moves)
    {
        int kingStart = Square(4, BackRank(us));
        if (square != kingStart)
            return;

        ChessSide them = Opponent(us);
        int shortRight = us == ChessSide.White ? 0 : 2;

        // The king may not castle out of check or through an attacked square
        if (IsAttacked(kingStart, them))
            return;

        if (castling[shortRight] && IsRookReady(kingStart + 3, us) &&
            IsEmpty(kingStart + 1) && IsEmpty(kingStart + 2) &&
            !IsAttacked(kingStart + 1, them) && !IsAttacked(kingStart + 2, them))
        {
            ChessMove move = new ChessMove(kingStart, kingStart + 2);
            move.isCastling = true;
            moves.Add(move);
        }

        if (castling[shortRight + 1] && IsRookReady(kingStart - 4, us) &&
            IsEmpty(kingStart - 1) && IsEmpty(kingStart - 2) && IsEmpty(kingStart - 3) &&
            !IsAttacked(kingStart - 1, them) && !IsAttacked(kingStart - 2, them))
        {
            ChessMove move = new ChessMove(kingStart, kingStart - 2);
            move.isCastling = true;
            moves.Add(move);
        }
    }

    bool IsRookReady(int square, ChessSide us)
    {
        return Is(square, ChessPieceType.Rook, us) && !IsFrozen(square);
    }

    // ------------------------------------------------------------------ making a move

    // Plays the move on this board. "info" can be null (the computer player does not need it),
    // otherwise it is filled with everything that happened, so the scene can show it.
    public void ApplyMove(ChessMove move, ChessMoveResult info)
    {
        ChessSide us = sideToMove;
        ChessSide them = Opponent(us);
        ChessPieceType type = pieces[move.from];
        int moveIndex = movesMade[(int)us];

        if (info != null)
        {
            info.side = us;
            info.pieceId = ids[move.from];
            info.pieceType = type;
            info.from = move.from;
            info.to = move.to;
        }

        // 1. Capture. En passant takes the pawn that stands next to the moving pawn.
        int capturedSquare = move.isEnPassant ? move.to - 8 * Forward(us) : move.to;
        bool capture = !IsEmpty(capturedSquare);
        if (capture)
        {
            if (info != null)
            {
                info.capturedId = ids[capturedSquare];
                info.capturedType = pieces[capturedSquare];
                info.capturedSquare = capturedSquare;
            }
            RemovePiece(capturedSquare);
        }

        // 2. The piece goes to its new square
        MovePiece(move.from, move.to);

        // 3. Castling: the rook jumps over the king
        if (move.isCastling)
        {
            bool kingSide = move.to > move.from;
            int rookFrom = kingSide ? move.from + 3 : move.from - 4;
            int rookTo = kingSide ? move.from + 1 : move.from - 1;
            if (info != null)
            {
                info.rookId = ids[rookFrom];
                info.rookFrom = rookFrom;
                info.rookTo = rookTo;
            }
            MovePiece(rookFrom, rookTo);
        }

        // 4. A pawn on the last row becomes a queen
        if (type == ChessPieceType.Pawn && RankOf(move.to) == LastRank(us))
        {
            pieces[move.to] = ChessPieceType.Queen;
            if (info != null)
                info.promoted = true;
        }

        // 5. A king or rook that moves (or a rook that is captured) can not castle any more
        UpdateCastlingRights(move.from);
        UpdateCastlingRights(move.to);

        enPassantSquare = move.isDoubleStep ? (move.from + move.to) / 2 : -1;
        halfMoveClock = (type == ChessPieceType.Pawn || capture) ? 0 : halfMoveClock + 1;

        // 6. The magic square where the move ended
        int final = move.to;
        ChessField field = move.isCastling ? ChessField.Normal : fields[move.to];

        switch (field)
        {
            case ChessField.Spring:
                final = SpringTarget(move.to, us);
                break;

            case ChessField.Lava:
                final = LavaTarget(move.to, us);
                break;

            case ChessField.Portal:
                int target = portalTargets[move.to];
                if (target >= 0 && target < Size && target != move.to && IsEmpty(target))
                    final = target;
                else if (info != null)
                    info.portalBlocked = true;
                break;

            case ChessField.Ice:
                // The king is protected by his magic and does not freeze
                if (pieces[move.to] == ChessPieceType.King)
                {
                    if (info != null)
                        info.kingResistedIce = true;
                }
                else
                {
                    // Frozen during the next 2 moves of its player
                    frozenUntil[move.to] = moveIndex + 3;
                    if (info != null)
                        info.frozen = true;
                }
                break;
        }

        if (final != move.to)
        {
            // The magic squares do not work one after another: only the first square counts
            MovePiece(move.to, final);
            enPassantSquare = -1;

            if (pieces[final] == ChessPieceType.Pawn && RankOf(final) == LastRank(us))
            {
                pieces[final] = ChessPieceType.Queen;
                if (info != null)
                    info.promoted = true;
            }
        }

        if (info != null)
        {
            info.field = field;
            info.fieldMoved = final != move.to;
            info.finalSquare = final;
        }

        // 7. A coin or a crystal on the final square is picked up
        ChessItem item = items[final];
        items[final] = ChessItem.None;
        if (info != null)
            info.item = item;

        movesMade[(int)us]++;

        // 8. Who moves next. A crystal gives one more move, but not if the move gave check:
        //    otherwise the next move could capture the king.
        bool extraMove = false;
        if (item == ChessItem.Crystal)
        {
            if (!InCheck(them))
                extraMove = true;
            else if (info != null)
                info.extraMoveLost = true;
        }

        sideToMove = extraMove ? us : them;

        if (info != null)
        {
            info.extraMove = extraMove;
            info.givesCheck = InCheck(them);
        }
    }

    // Spring: the piece jumps 2 squares forward (over anything that is in between).
    // If that square is taken, it jumps only 1 square, and if that is taken too, it stays.
    public int SpringTarget(int square, ChessSide side)
    {
        int file = FileOf(square);
        int rank = RankOf(square);

        for (int steps = 2; steps >= 1; steps--)
        {
            int r = rank + Forward(side) * steps;
            if (r < 0 || r > 7)
                continue;

            int target = Square(file, r);
            if (IsEmpty(target))
                return target;
        }

        return square;
    }

    // Lava: the piece is pushed back up to 2 squares, it stops in front of anything in its way.
    // A pawn is never pushed to its own back row (it could never move from there).
    public int LavaTarget(int square, ChessSide side)
    {
        int file = FileOf(square);
        int current = square;
        bool isPawn = pieces[square] == ChessPieceType.Pawn;

        for (int i = 0; i < 2; i++)
        {
            int r = RankOf(current) - Forward(side);
            if (r < 0 || r > 7)
                break;
            if (isPawn && r == BackRank(side))
                break;

            int next = Square(file, r);
            if (!IsEmpty(next))
                break;

            current = next;
        }

        return current;
    }

    void MovePiece(int from, int to)
    {
        if (from == to)
            return;

        pieces[to] = pieces[from];
        colors[to] = colors[from];
        ids[to] = ids[from];
        frozenUntil[to] = frozenUntil[from];
        RemovePiece(from);
    }

    void RemovePiece(int square)
    {
        pieces[square] = ChessPieceType.None;
        colors[square] = ChessSide.White;
        ids[square] = -1;
        frozenUntil[square] = 0;
    }

    void UpdateCastlingRights(int square)
    {
        if (square == 4) { castling[0] = false; castling[1] = false; }   // e1 - white king
        if (square == 60) { castling[2] = false; castling[3] = false; }  // e8 - black king
        if (square == 7) castling[0] = false;    // h1
        if (square == 0) castling[1] = false;    // a1
        if (square == 63) castling[2] = false;   // h8
        if (square == 56) castling[3] = false;   // a8
    }

    // ------------------------------------------------------------------ other rules

    // Only kings, or a king with one bishop or one knight, can not checkmate
    public bool HasInsufficientMaterial()
    {
        int minorPieces = 0;

        for (int i = 0; i < Size; i++)
        {
            switch (pieces[i])
            {
                case ChessPieceType.Pawn:
                case ChessPieceType.Rook:
                case ChessPieceType.Queen:
                    return false;
                case ChessPieceType.Knight:
                case ChessPieceType.Bishop:
                    minorPieces++;
                    break;
            }
        }

        return minorPieces <= 1;
    }

    // A short text that is the same for the same position (for the threefold repetition rule)
    public string PositionKey()
    {
        StringBuilder key = new StringBuilder(160);
        for (int i = 0; i < Size; i++)
        {
            key.Append(PieceLetter(pieces[i], colors[i]));
            if (IsFrozen(i))
                key.Append(FrozenTurnsLeft(i));
            if (items[i] != ChessItem.None)
                key.Append(items[i] == ChessItem.Coin ? '$' : '*');
        }

        key.Append(sideToMove == ChessSide.White ? 'w' : 'b');
        for (int i = 0; i < 4; i++)
            key.Append(castling[i] ? '1' : '0');
        key.Append(enPassantSquare);
        return key.ToString();
    }

    // Upper case for white, lower case for black, '.' for an empty square
    public static char PieceLetter(ChessPieceType type, ChessSide side)
    {
        char letter;
        switch (type)
        {
            case ChessPieceType.Pawn: letter = 'P'; break;
            case ChessPieceType.Knight: letter = 'N'; break;
            case ChessPieceType.Bishop: letter = 'B'; break;
            case ChessPieceType.Rook: letter = 'R'; break;
            case ChessPieceType.Queen: letter = 'Q'; break;
            case ChessPieceType.King: letter = 'K'; break;
            default: return '.';
        }
        return side == ChessSide.White ? letter : char.ToLower(letter);
    }

    // The board as text, rank 8 on top (used by the tests and for debugging)
    public override string ToString()
    {
        StringBuilder text = new StringBuilder();
        for (int rank = 7; rank >= 0; rank--)
        {
            text.Append(rank + 1).Append(' ');
            for (int file = 0; file < 8; file++)
            {
                int s = Square(file, rank);
                text.Append(PieceLetter(pieces[s], colors[s]));
            }
            text.Append('\n');
        }
        text.Append("  abcdefgh  ").Append(sideToMove).Append(" to move");
        return text.ToString();
    }
}
