using TMPro;
using UnityEngine;

// The window at the end of the game
public class GameOverScript : MonoBehaviour
{
    public GameObject panel;
    public TMP_Text titleText;
    public TMP_Text winnerText;
    public TMP_Text statsText;
    public TMP_Text scoreText;
    public Color winColor = new Color(0.2f, 0.55f, 0.05f);
    public Color loseColor = new Color(0.65f, 0.1f, 0.05f);

    void Awake()
    {
        if (panel != null)
            panel.SetActive(false);
    }

    // Circus: the player who reaches the finish first wins
    public void Show(bool humanWon, string winnerName, string stats, int score, int place)
    {
        ShowResult(humanWon ? "YOU WIN!" : "GAME OVER",
            humanWon ? winColor : loseColor,
            humanWon ? "You reached the finish first!" : winnerName + " reached the finish first",
            stats,
            "SCORE: " + score + (place > 0 ? "   (#" + place + " in leaderboard)" : ""));
    }

    // Any game (the Chess scene uses it for a win, a loss or a draw)
    public void ShowResult(string title, Color titleColor, string subtitle, string stats, string scoreLine)
    {
        panel.SetActive(true);

        titleText.text = title;
        titleText.color = titleColor;
        winnerText.text = subtitle;
        statsText.text = stats;
        scoreText.text = scoreLine;
    }
}
