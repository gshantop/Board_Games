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

    public void Show(bool humanWon, string winnerName, string stats, int score, int place)
    {
        panel.SetActive(true);

        titleText.text = humanWon ? "YOU WIN!" : "GAME OVER";
        titleText.color = humanWon ? winColor : loseColor;
        winnerText.text = humanWon ? "You reached the finish first!" : winnerName + " reached the finish first";
        statsText.text = stats;
        scoreText.text = "SCORE: " + score + (place > 0 ? "   (#" + place + " in leaderboard)" : "");
    }
}
