using UnityEngine;

// Score of one player after a chess game:
//   + bonus for a win (or a smaller bonus for a draw)
//   + points for every captured enemy piece (pawn 1, knight 3, bishop 3, rook 5, queen 9)
//   + points for every crystal and every lucky magic square (spring, portal forward)
//   + points for every coin
//   - points for every unlucky magic square (lava, ice, portal back)
//   - one point for every few seconds of playing time
// The magic squares are only on the board when they are switched on (ChessGameManagerScript),
// then the texts also show them.
public static class ChessScoreScript
{
    public const int WinBonus = 100;
    public const int DrawBonus = 40;
    public const int PointsPerCapturedValue = 5;
    public const int GoodFieldPoints = 15;
    public const int CoinPoints = 10;
    public const int BadFieldPenalty = 10;
    public const int SecondsPerPenaltyPoint = 10;

    public enum Result { Win, Draw, Loss }

    public static int TimePenalty(float seconds)
    {
        return Mathf.FloorToInt(seconds / SecondsPerPenaltyPoint);
    }

    static int ResultBonus(Result result)
    {
        if (result == Result.Win)
            return WinBonus;
        if (result == Result.Draw)
            return DrawBonus;
        return 0;
    }

    public static int Calculate(ChessPlayerStats stats, Result result, float seconds)
    {
        int score = ResultBonus(result)
            + stats.capturedValue * PointsPerCapturedValue
            + stats.goodFields * GoodFieldPoints
            + stats.coins * CoinPoints
            - stats.badFields * BadFieldPenalty
            - TimePenalty(seconds);

        return Mathf.Max(0, score);
    }

    // Shown on the game over window, so the player can see where the points come from
    public static string Explain(ChessPlayerStats stats, Result result, float seconds, bool magicSquares)
    {
        string resultText = result == Result.Win ? "Win" : (result == Result.Draw ? "Draw" : "Loss");

        string text = resultText + " bonus: +" + ResultBonus(result) + "\n" +
            "Captured pieces: " + stats.captures + "  (+" + stats.capturedValue * PointsPerCapturedValue + ")\n" +
            (magicSquares ? "Lucky squares & crystals: " : "Crystals: ") +
            stats.goodFields + "  (+" + stats.goodFields * GoodFieldPoints + ")\n" +
            "Coins: " + stats.coins + "  (+" + stats.coins * CoinPoints + ")\n";

        if (magicSquares)
            text += "Lava & ice: " + stats.badFields + "  (-" + stats.badFields * BadFieldPenalty + ")\n";

        return text + "Moves: " + stats.moves + "   Time " + GameHudScript.FormatTime(seconds) + "  (-" + TimePenalty(seconds) + ")";
    }

    // One short line for each player (used when two people played)
    public static string Summary(string playerName, ChessPlayerStats stats, Result result, float seconds, bool magicSquares)
    {
        string text = "<b>" + playerName + "</b>: " + Calculate(stats, result, seconds) + "p  " +
            "(captured +" + stats.capturedValue + ", coins " + stats.coins;

        if (magicSquares)
            return text + ", lucky " + stats.goodFields + ", unlucky " + stats.badFields + ")";

        return text + ", crystals " + stats.goodFields + ")";
    }
}
