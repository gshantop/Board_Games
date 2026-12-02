using UnityEngine;

// Score of one game:
//   + points for every tile the player has reached
//   + bonus for winning
//   + points for every good tile visited
//   + points for every coin collected on the board
//   - points for every bad (unlucky) tile visited
//   - one point for every few seconds of playing time
public static class ScoreScript
{
    public const int PointsPerTile = 3;
    public const int WinBonus = 100;
    public const int GoodTilePoints = 15;
    public const int CoinPoints = 10;
    public const int BadTilePenalty = 10;
    public const int SecondsPerPenaltyPoint = 5;

    public static int TimePenalty(float seconds)
    {
        return Mathf.FloorToInt(seconds / SecondsPerPenaltyPoint);
    }

    public static int Calculate(int tilesReached, bool won, int goodTiles, int badTiles, int coins, float seconds)
    {
        int score = tilesReached * PointsPerTile
            + goodTiles * GoodTilePoints
            + coins * CoinPoints
            - badTiles * BadTilePenalty
            - TimePenalty(seconds);

        if (won)
            score += WinBonus;

        return Mathf.Max(0, score);
    }

    // Shown on the game over window, so the player can see where the points come from
    public static string Explain(int tilesReached, bool won, int goodTiles, int badTiles, int coins, float seconds)
    {
        return "Tiles reached: " + tilesReached + "  (+" + tilesReached * PointsPerTile + ")\n" +
            "Winner bonus: " + (won ? "+" + WinBonus : "0") + "\n" +
            "Good tiles: " + goodTiles + "  (+" + goodTiles * GoodTilePoints + ")\n" +
            "Coins: " + coins + "  (+" + coins * CoinPoints + ")\n" +
            "Unlucky tiles: " + badTiles + "  (-" + badTiles * BadTilePenalty + ")\n" +
            "Time " + GameHudScript.FormatTime(seconds) + "  (-" + TimePenalty(seconds) + ")";
    }
}
