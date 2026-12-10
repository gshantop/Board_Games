// Tests for the chess rules and the computer player of the Chess scene.
// These files are outside the Assets folder, so Unity does not compile them.
// Run them with Tests/run_tests.sh (needs Mono: the "mcs" compiler and "mono").
using System;
using System.Collections.Generic;
using System.Diagnostics;

public static class ChessRulesTests
{
    static int passed;
    static int failed;

    public static int Main()
    {
        Run("Perft: start position", PerftStartPosition);
        Run("Perft: Kiwipete (castling, en passant, pins)", PerftKiwipete);
        Run("Perft: position 3 (en passant, checks)", PerftPosition3);
        Run("Fool's mate is checkmate", FoolsMate);
        Run("Stalemate is a draw", Stalemate);
        Run("Promotion makes a queen", Promotion);
        Run("En passant capture", EnPassant);
        Run("Castling both sides", Castling);
        Run("No castling through check", NoCastlingThroughCheck);
        Run("Insufficient material", InsufficientMaterial);
        Run("Threefold repetition", ThreefoldRepetition);
        Run("Plain board: normal chess, no magic squares or bonuses", PlainBoard);
        Run("Magic board is symmetric", MagicBoardIsSymmetric);
        Run("Spring jumps 2 forward", SpringJumps);
        Run("Spring jumps 1 when 2 is taken", SpringShortJump);
        Run("Black spring goes down the board", BlackSpring);
        Run("Lava pushes back", LavaPushesBack);
        Run("Lava does not push a pawn to its back row", LavaPawnStops);
        Run("Portal teleports", PortalTeleports);
        Run("Blocked portal does nothing", PortalBlocked);
        Run("Ice freezes for 2 turns", IceFreezes);
        Run("King does not freeze", KingResistsIce);
        Run("Frozen rook can not castle", FrozenRookNoCastling);
        Run("Frozen piece still gives check", FrozenPieceGivesCheck);
        Run("Crystal gives an extra move", CrystalExtraMove);
        Run("No extra move after check", CrystalNoExtraMoveAfterCheck);
        Run("Coin is picked up once", CoinPickedUp);
        Run("Portal can not expose the own king", PortalCanNotExposeKing);
        Run("En passant is lost after a spring", EnPassantLostAfterSpring);
        Run("Stats count good and bad squares", StatsCount);
        Run("Bot finds mate in one", BotFindsMate);
        Run("Bot takes a free queen", BotTakesQueen);
        Run("Bot vs bot games end without errors", BotSelfPlay);

        Console.WriteLine();
        Console.WriteLine("Passed: " + passed + "   Failed: " + failed);
        return failed == 0 ? 0 : 1;
    }

    static void Run(string name, Action test)
    {
        try
        {
            Stopwatch watch = Stopwatch.StartNew();
            test();
            passed++;
            Console.WriteLine("  OK    " + name + "  (" + watch.ElapsedMilliseconds + " ms)");
        }
        catch (Exception e)
        {
            failed++;
            Console.WriteLine("  FAIL  " + name + ": " + e.Message);
        }
    }

    static void Check(bool condition, string message)
    {
        if (!condition)
            throw new Exception(message);
    }

    static void Equal<T>(T expected, T actual, string what)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
            throw new Exception(what + ": expected " + expected + ", got " + actual);
    }

    // ------------------------------------------------------------------ helpers

    static int Sq(string name)
    {
        int s = ChessBoardState.ParseSquare(name);
        if (s < 0)
            throw new Exception("bad square " + name);
        return s;
    }

    // A board without magic squares from a FEN text (only the parts the tests need)
    static ChessBoardState FromFen(string fen)
    {
        ChessBoardState board = new ChessBoardState();
        board.Clear();
        string[] parts = fen.Split(' ');
        string[] rows = parts[0].Split('/');
        int id = 0;

        for (int row = 0; row < 8; row++)
        {
            int rank = 7 - row;
            int file = 0;
            foreach (char c in rows[row])
            {
                if (char.IsDigit(c))
                {
                    file += c - '0';
                    continue;
                }

                ChessSide side = char.IsUpper(c) ? ChessSide.White : ChessSide.Black;
                ChessPieceType type;
                switch (char.ToLower(c))
                {
                    case 'p': type = ChessPieceType.Pawn; break;
                    case 'n': type = ChessPieceType.Knight; break;
                    case 'b': type = ChessPieceType.Bishop; break;
                    case 'r': type = ChessPieceType.Rook; break;
                    case 'q': type = ChessPieceType.Queen; break;
                    default: type = ChessPieceType.King; break;
                }
                board.Place(ChessBoardState.Square(file, rank), type, side, id++);
                file++;
            }
        }

        board.sideToMove = parts.Length > 1 && parts[1] == "b" ? ChessSide.Black : ChessSide.White;
        string rights = parts.Length > 2 ? parts[2] : "-";
        board.castling[0] = rights.Contains("K");
        board.castling[1] = rights.Contains("Q");
        board.castling[2] = rights.Contains("k");
        board.castling[3] = rights.Contains("q");
        board.enPassantSquare = parts.Length > 3 && parts[3] != "-" ? Sq(parts[3]) : -1;
        return board;
    }

    static ChessBoardState NoMagicStart()
    {
        ChessBoardState board = new ChessBoardState();
        board.SetupStandardPieces();
        return board;
    }

    static long Perft(ChessBoardState board, int depth)
    {
        List<ChessMove> moves = new List<ChessMove>();
        board.GenerateLegalMoves(moves);
        if (depth == 1)
            return moves.Count;

        long nodes = 0;
        ChessBoardState child = new ChessBoardState();
        foreach (ChessMove move in moves)
        {
            child.CopyFrom(board);
            child.ApplyMove(move, null);
            nodes += Perft(child, depth - 1);
        }
        return nodes;
    }

    // Plays a move given as "e2e4" and checks that it is legal
    static ChessMoveResult Play(ChessGame game, string move)
    {
        ChessMove found;
        if (!game.TryGetMove(Sq(move.Substring(0, 2)), Sq(move.Substring(2, 2)), out found))
            throw new Exception("move " + move + " is not legal here:\n" + game.Board);
        return game.Play(found);
    }

    static bool IsLegal(ChessGame game, string move)
    {
        ChessMove found;
        return game.TryGetMove(Sq(move.Substring(0, 2)), Sq(move.Substring(2, 2)), out found);
    }

    // ------------------------------------------------------------------ normal chess

    static void PerftStartPosition()
    {
        ChessBoardState board = NoMagicStart();
        Equal(20L, Perft(board, 1), "perft 1");
        Equal(400L, Perft(board, 2), "perft 2");
        Equal(8902L, Perft(board, 3), "perft 3");
        Equal(197281L, Perft(board, 4), "perft 4");
    }

    static void PerftKiwipete()
    {
        ChessBoardState board = FromFen("r3k2r/p1ppqpb1/bn2pnp1/3PN3/1p2P3/2N2Q1p/PPPBBPPP/R3K2R w KQkq -");
        Equal(48L, Perft(board, 1), "perft 1");
        Equal(2039L, Perft(board, 2), "perft 2");
        Equal(97862L, Perft(board, 3), "perft 3");
    }

    static void PerftPosition3()
    {
        ChessBoardState board = FromFen("8/2p5/3p4/KP5r/1R3p1k/8/4P1P1/8 w - -");
        Equal(14L, Perft(board, 1), "perft 1");
        Equal(191L, Perft(board, 2), "perft 2");
        Equal(2812L, Perft(board, 3), "perft 3");
        Equal(43238L, Perft(board, 4), "perft 4");
    }

    static void FoolsMate()
    {
        ChessGame game = new ChessGame(NoMagicStart());
        Play(game, "f2f3");
        Play(game, "e7e5");
        Play(game, "g2g4");
        ChessMoveResult last = Play(game, "d8h4");
        Equal(ChessStatus.Checkmate, game.Status, "status");
        Equal(ChessSide.Black, game.Winner, "winner");
        Check(last.givesCheck, "the last move gives check");
        Equal("Qd8-h4#", last.notation, "notation");
    }

    static void Stalemate()
    {
        // Black king a8, white queen c7?? -> after Qc7 black has no moves and is not in check
        ChessGame game = new ChessGame(FromFen("k7/8/1K6/8/8/8/8/2Q5 w - -"));
        Play(game, "c1c7");
        Equal(ChessStatus.Stalemate, game.Status, "status");
        Check(game.IsDraw, "stalemate is a draw");
    }

    static void Promotion()
    {
        ChessGame game = new ChessGame(FromFen("7k/P7/8/8/8/8/8/K7 w - -"));
        ChessMoveResult result = Play(game, "a7a8");
        Check(result.promoted, "promoted");
        Equal(ChessPieceType.Queen, game.Board.pieces[Sq("a8")], "piece on a8");
        Equal("a7-a8=Q+", result.notation, "notation");
    }

    static void EnPassant()
    {
        ChessGame game = new ChessGame(NoMagicStart());
        Play(game, "e2e4");
        Play(game, "a7a6");
        Play(game, "e4e5");
        Play(game, "d7d5");
        Check(IsLegal(game, "e5d6"), "en passant is allowed right after the double step");
        ChessMoveResult result = Play(game, "e5d6");
        Equal(Sq("d5"), result.capturedSquare, "captured pawn square");
        Check(game.Board.IsEmpty(Sq("d5")), "d5 is empty");
        Equal(ChessPieceType.Pawn, game.Board.pieces[Sq("d6")], "pawn on d6");
    }

    static void Castling()
    {
        ChessGame game = new ChessGame(FromFen("r3k2r/8/8/8/8/8/8/R3K2R w KQkq -"));
        ChessMoveResult result = Play(game, "e1g1");
        Check(result.IsCastling, "white castled");
        Equal(ChessPieceType.Rook, game.Board.pieces[Sq("f1")], "rook on f1");
        Equal("O-O", result.notation, "notation");
        result = Play(game, "e8c8");
        Check(result.IsCastling, "black castled");
        Equal(ChessPieceType.Rook, game.Board.pieces[Sq("d8")], "rook on d8");
        Equal(Sq("a8"), result.rookFrom, "rook came from a8");
    }

    static void NoCastlingThroughCheck()
    {
        // The black rook on f8 attacks f1, so white can not castle short
        ChessGame game = new ChessGame(FromFen("4kr2/8/8/8/8/8/8/R3K2R w KQ -"));
        Check(!IsLegal(game, "e1g1"), "short castling through an attacked square");
        Check(IsLegal(game, "e1c1"), "long castling is fine");
    }

    static void InsufficientMaterial()
    {
        ChessGame game = new ChessGame(FromFen("8/8/4k3/8/8/2N5/8/4K3 w - -"));
        Equal(ChessStatus.DrawMaterial, game.Status, "king and knight against king");
    }

    static void ThreefoldRepetition()
    {
        ChessGame game = new ChessGame(NoMagicStart());
        for (int i = 0; i < 2; i++)
        {
            Play(game, "g1f3");
            Play(game, "g8f6");
            Play(game, "f3g1");
            Play(game, "f6g8");
        }
        Equal(ChessStatus.DrawRepetition, game.Status, "status");
    }

    // ------------------------------------------------------------------ the plain black and white board

    // The scene uses this board: the magic squares are switched off
    static void PlainBoard()
    {
        ChessBoardState board = ChessBoardState.CreateStandard(false);
        int items = 0;
        for (int s = 0; s < 64; s++)
        {
            Equal(ChessField.Normal, board.fields[s], "field on " + ChessBoardState.SquareName(s));
            Equal(-1, board.portalTargets[s], "portal on " + ChessBoardState.SquareName(s));
            if (board.items[s] != ChessItem.None)
                items++;
        }
        Equal(0, items, "no coins and no crystals");

        // c4 is a spring on the magic board, here the pawn simply stays on c4
        ChessGame game = new ChessGame(board);
        ChessMoveResult result = Play(game, "c2c4");
        Check(!result.fieldMoved, "no square moves the pawn");
        Equal(ChessPieceType.Pawn, game.Board.pieces[Sq("c4")], "pawn on c4");
        Check(!result.LandedOnGoodField && !result.LandedOnBadField, "no lucky or unlucky squares");

        // d5 has a coin on the magic board, here it is an empty square
        result = Play(game, "d7d5");
        Equal(ChessItem.None, result.item, "no item on d5");
        Check(!result.extraMove, "no extra move");
        Equal(0, game.Stats[1].coins, "no coins for Black");
        Equal(ChessSide.White, game.SideToMove, "White moves next");
    }

    // ------------------------------------------------------------------ magic squares

    static void MagicBoardIsSymmetric()
    {
        ChessBoardState board = ChessBoardState.CreateStandard(true);
        for (int s = 0; s < 64; s++)
        {
            int mirror = 63 - s;
            Equal(board.fields[s], board.fields[mirror], "field on " + ChessBoardState.SquareName(s));
            Equal(board.items[s], board.items[mirror], "item on " + ChessBoardState.SquareName(s));
            Check(board.fields[s] == ChessField.Normal || (ChessBoardState.RankOf(s) >= 2 && ChessBoardState.RankOf(s) <= 5),
                "magic squares are only on rows 3 - 6");
        }
        Equal(Sq("h5"), board.portalTargets[Sq("a4")], "portal a4 -> h5");
        Equal(Sq("a4"), board.portalTargets[Sq("h5")], "portal h5 -> a4");
        // The normal start position: 20 moves
        Equal(20, ChessGame.CreateStandard(true).LegalMoves.Count, "start moves");
    }

    static void SpringJumps()
    {
        ChessGame game = ChessGame.CreateStandard(true);
        ChessMoveResult result = Play(game, "c2c4");
        Equal(ChessField.Spring, result.field, "field");
        Check(result.fieldMoved, "the spring moved the pawn");
        Equal(Sq("c6"), result.finalSquare, "final square");
        Equal(ChessPieceType.Pawn, game.Board.pieces[Sq("c6")], "pawn on c6");
        Check(game.Board.IsEmpty(Sq("c4")), "c4 is empty");
        Check(result.LandedOnGoodField, "spring is lucky");
        // The black pawns on b7 and d7 can take it now
        Check(IsLegal(game, "b7c6") && IsLegal(game, "d7c6"), "pawn on c6 can be captured");
    }

    static void SpringShortJump()
    {
        ChessGame game = ChessGame.CreateStandard(true);
        Play(game, "e2e3");
        Play(game, "c7c6");     // c6 is taken now
        ChessMoveResult result = Play(game, "f1c4");
        Equal(Sq("c5"), result.finalSquare, "bishop jumps only to c5 (no lava, magic does not chain)");
        Equal(ChessPieceType.Bishop, game.Board.pieces[Sq("c5")], "bishop on c5");
    }

    static void BlackSpring()
    {
        ChessGame game = ChessGame.CreateStandard(true);
        Play(game, "a2a3");
        ChessMoveResult result = Play(game, "f7f5");
        Equal(Sq("f3"), result.finalSquare, "black pawn jumps from f5 to f3");
        Check(result.LandedOnGoodField, "spring is lucky for black too");
    }

    static void LavaPushesBack()
    {
        ChessGame game = ChessGame.CreateStandard(true);
        ChessMoveResult result = Play(game, "f2f4");
        Equal(ChessField.Lava, result.field, "field");
        Equal(Sq("f2"), result.finalSquare, "the pawn is pushed back home");
        Check(result.LandedOnBadField, "lava is unlucky");
        // Black: c7-c5 goes back to c7
        result = Play(game, "c7c5");
        Equal(Sq("c7"), result.finalSquare, "black pawn back to c7");
    }

    static void LavaPawnStops()
    {
        ChessBoardState board = FromFen("4k3/8/8/8/8/8/8/4K3 w - -");
        board.fields[Sq("b3")] = ChessField.Lava;
        board.Place(Sq("b2"), ChessPieceType.Pawn, ChessSide.White, 50);
        ChessGame game = new ChessGame(board);
        ChessMoveResult result = Play(game, "b2b3");
        Equal(Sq("b2"), result.finalSquare, "pawn stops on b2, not b1");
    }

    static void PortalTeleports()
    {
        ChessGame game = ChessGame.CreateStandard(true);
        ChessMoveResult result = Play(game, "a2a4");
        Equal(ChessField.Portal, result.field, "field");
        Equal(Sq("h5"), result.finalSquare, "teleported to h5");
        Equal(ChessPieceType.Pawn, game.Board.pieces[Sq("h5")], "pawn on h5");
        Check(result.LandedOnGoodField, "a portal forward is lucky");
        Equal(-1, game.Board.enPassantSquare, "no en passant after a teleport");
    }

    static void PortalBlocked()
    {
        // Something stands on the other portal, so the pawn just stays on a4
        ChessBoardState board = FromFen("4k3/8/8/7p/8/8/P7/4K3 w - -");
        board.SetPortalPair(Sq("a4"), Sq("h5"));
        ChessGame game = new ChessGame(board);
        ChessMoveResult result = Play(game, "a2a4");
        Check(result.portalBlocked, "the portal is blocked");
        Check(!result.fieldMoved, "the pawn did not move");
        Equal(Sq("a4"), result.finalSquare, "pawn stays on a4");
        Check(!result.LandedOnGoodField && !result.LandedOnBadField, "neither good nor bad");
    }

    static void IceFreezes()
    {
        ChessGame game = ChessGame.CreateStandard(true);
        Play(game, "e2e3");
        Play(game, "a7a6");
        ChessMoveResult result = Play(game, "f1d3");
        Check(result.frozen, "the bishop is frozen");
        Check(result.LandedOnBadField, "ice is unlucky");
        int bishop = Sq("d3");
        Equal(2, game.Board.FrozenTurnsLeft(bishop), "turns left");

        Play(game, "a6a5");
        Check(!game.HasMovesFrom(bishop), "frozen during the 1st turn");
        Play(game, "h2h3");
        Equal(1, game.Board.FrozenTurnsLeft(bishop), "1 turn left");
        Play(game, "a5a4");
        Check(!game.HasMovesFrom(bishop), "frozen during the 2nd turn");
        Play(game, "h3h4");
        Play(game, "b7b6");
        Check(game.HasMovesFrom(bishop), "free again in the 3rd turn");
        Equal(0, game.Board.FrozenTurnsLeft(bishop), "no turns left");
    }

    static void KingResistsIce()
    {
        // (a pawn is on the board, otherwise it would be a draw at once)
        ChessBoardState board = FromFen("4k3/8/8/8/8/8/7P/3K4 w - -");
        board.fields[Sq("d2")] = ChessField.Ice;
        ChessGame game = new ChessGame(board);
        ChessMoveResult result = Play(game, "d1d2");
        Check(result.kingResistedIce, "the king resisted");
        Check(!result.frozen, "the king is not frozen");
        Check(!game.Board.IsFrozen(Sq("d2")), "the king can move");
    }

    static void FrozenRookNoCastling()
    {
        ChessBoardState board = FromFen("4k3/8/8/8/8/8/8/4K2R w K -");
        board.fields[Sq("h3")] = ChessField.Ice;
        ChessGame game = new ChessGame(board);
        Play(game, "h1h3");      // the rook freezes (and can not castle any more anyway)
        Check(!game.Board.castling[0], "a rook that moved can not castle");

        board = FromFen("4k3/8/8/8/8/8/8/4K2R w K -");
        board.frozenUntil[Sq("h1")] = 2;   // frozen right now
        game = new ChessGame(board);
        Check(!IsLegal(game, "e1g1"), "a frozen rook can not castle");
    }

    static void FrozenPieceGivesCheck()
    {
        ChessBoardState board = FromFen("4k3/8/8/8/8/8/8/R3K3 w - -");
        board.fields[Sq("a8")] = ChessField.Normal;
        board.fields[Sq("a7")] = ChessField.Ice;
        ChessGame game = new ChessGame(board);
        Play(game, "a1a7");
        Check(game.Board.IsFrozen(Sq("a7")), "the rook is frozen");
        Play(game, "e8d8");
        // the frozen rook can not move, but it still guards the 7th row
        Check(!IsLegal(game, "a7a8"), "frozen rook can not move");
        Check(game.Board.IsAttacked(Sq("d7"), ChessSide.White), "frozen rook still attacks d7");
    }

    static void CrystalExtraMove()
    {
        ChessGame game = ChessGame.CreateStandard(true);
        ChessMoveResult result = Play(game, "g2g4");
        Equal(ChessItem.Crystal, result.item, "picked up a crystal");
        Check(result.extraMove, "extra move");
        Equal(ChessSide.White, game.SideToMove, "white moves again");
        Equal(ChessItem.None, game.Board.items[Sq("g4")], "the crystal is gone");
        Play(game, "e2e3");
        Equal(ChessSide.Black, game.SideToMove, "now black moves");
        Equal(1, game.Stats[0].crystals, "crystal counted");
    }

    static void CrystalNoExtraMoveAfterCheck()
    {
        ChessBoardState board = FromFen("6k1/8/8/8/8/8/8/K5R1 w - -");
        board.items[Sq("g4")] = ChessItem.Crystal;
        ChessGame game = new ChessGame(board);
        ChessMoveResult result = Play(game, "g1g4");
        Check(result.givesCheck, "the rook gives check");
        Check(result.extraMoveLost, "the extra move is lost");
        Check(!result.extraMove, "no extra move");
        Equal(ChessSide.Black, game.SideToMove, "black has to answer the check");
    }

    static void CoinPickedUp()
    {
        ChessGame game = ChessGame.CreateStandard(true);
        ChessMoveResult result = Play(game, "e2e4");
        Equal(ChessItem.Coin, result.item, "coin on e4");
        Equal(1, game.Stats[0].coins, "white has a coin");
        Equal(ChessItem.None, game.Board.items[Sq("e4")], "the coin is gone");

        // A knight that comes back to the same square does not find a second coin
        ChessBoardState board = FromFen("4k3/8/8/8/8/2N5/7P/4K3 w - -");
        board.items[Sq("e4")] = ChessItem.Coin;
        game = new ChessGame(board);
        Equal(ChessItem.Coin, Play(game, "c3e4").item, "first visit");
        Play(game, "e8d8");
        Play(game, "e4c3");
        Play(game, "d8e8");
        Equal(ChessItem.None, Play(game, "c3e4").item, "second visit");
        Equal(1, game.Stats[0].coins, "one coin");
    }

    static void PortalCanNotExposeKing()
    {
        // The white rook on e2 protects its king from the black rook on e8.
        // Going to e4 would be fine in normal chess, but the portal takes the rook away.
        ChessBoardState board = FromFen("4r1k1/8/8/8/8/8/4R3/4K3 w - -");
        board.SetPortalPair(Sq("e4"), Sq("a6"));
        ChessGame game = new ChessGame(board);
        Check(IsLegal(game, "e2e3"), "e3 is fine");
        Check(!IsLegal(game, "e2e4"), "the portal would leave the king in check");
    }

    static void EnPassantLostAfterSpring()
    {
        ChessBoardState board = FromFen("4k3/8/8/8/1p6/8/2P5/4K3 w - -");
        board.fields[Sq("c4")] = ChessField.Spring;
        ChessGame game = new ChessGame(board);
        ChessMoveResult result = Play(game, "c2c4");
        Equal(Sq("c6"), result.finalSquare, "the pawn jumped away");
        Check(!IsLegal(game, "b4c3"), "no en passant after the spring");
    }

    static void StatsCount()
    {
        ChessGame game = ChessGame.CreateStandard(true);
        Play(game, "a2a3");
        Play(game, "c7c5");   // lava (bad for black)
        Equal(1, game.Stats[1].badFields, "black bad");
        Play(game, "c2c4");   // spring (good for white)
        Equal(1, game.Stats[0].goodFields, "white good");
        Play(game, "d7c6");   // black takes the pawn that jumped to c6
        Equal(1, game.Stats[1].captures, "black captured");
        Equal(1, game.Stats[1].capturedValue, "a pawn is worth 1");
        Play(game, "d1a4");   // queen to the portal a4 -> h5 (forward, good)
        Equal(Sq("h5"), game.Board.FindPiece(3), "the white queen (id 3) is on h5");
        Equal(2, game.Stats[0].goodFields, "white good after the portal");
    }

    // ------------------------------------------------------------------ computer player

    static void BotFindsMate()
    {
        // White: Qh5 and Bc4 against f7 (scholar's mate)
        ChessBoardState board = FromFen("r1bqkbnr/pppp1ppp/2n5/4p2Q/2B1P3/8/PPPP1PPP/RNB1K1NR w KQkq -");
        ChessBot bot = new ChessBot(3, 1);
        ChessMove move = bot.ChooseMove(board);
        Equal("h5f7", ChessBoardState.SquareName(move.from) + ChessBoardState.SquareName(move.to), "bot move");
    }

    static void BotTakesQueen()
    {
        ChessBoardState board = FromFen("4k3/8/8/3q4/8/2N5/8/4K3 w - -");
        ChessBot bot = new ChessBot(3, 2);
        ChessMove move = bot.ChooseMove(board);
        Equal("c3d5", ChessBoardState.SquareName(move.from) + ChessBoardState.SquareName(move.to), "bot move");
    }

    static void BotSelfPlay()
    {
        long slowest = 0;
        long totalMoves = 0;
        Stopwatch total = Stopwatch.StartNew();

        for (int seed = 1; seed <= 4; seed++)
        {
            // Half of the games on the plain board, half with the magic squares
            ChessGame game = ChessGame.CreateStandard(seed % 2 == 0);
            ChessBot white = new ChessBot(3, seed);
            ChessBot black = new ChessBot(3, seed + 100);

            while (!game.IsOver && game.History.Count < 300)
            {
                ChessBot bot = game.SideToMove == ChessSide.White ? white : black;
                Stopwatch watch = Stopwatch.StartNew();
                ChessMove move = bot.ChooseMove(game.Board);
                slowest = Math.Max(slowest, watch.ElapsedMilliseconds);
                Check(move.IsValid, "the bot found a move");

                ChessMove legal;
                Check(game.TryGetMove(move.from, move.to, out legal), "the bot move is legal");
                game.Play(legal);
                totalMoves++;
            }

            Console.WriteLine("        game " + seed + ": " + game.History.Count + " moves, " +
                (game.Status == ChessStatus.Checkmate ? game.Winner + " wins" : game.Status.ToString()) +
                "  white coins " + game.Stats[0].coins + ", black coins " + game.Stats[1].coins +
                ", good " + game.Stats[0].goodFields + "/" + game.Stats[1].goodFields +
                ", bad " + game.Stats[0].badFields + "/" + game.Stats[1].badFields);
        }

        Console.WriteLine("        slowest bot move: " + slowest + " ms, average: " +
            (total.ElapsedMilliseconds / Math.Max(1, totalMoves)) + " ms");
        Check(slowest < 5000, "bot moves are fast enough");
    }
}
