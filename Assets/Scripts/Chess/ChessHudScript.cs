using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Texts on the screen during the chess game: whose turn it is, a hint, the time,
// both players, the last moves, the magic squares legend (only when they are switched on)
// and short messages
public class ChessHudScript : MonoBehaviour
{
    public TMP_Text turnText;
    public TMP_Text hintText;
    public TMP_Text timeText;

    // A short message in the middle of the screen (text on a dark background)
    public GameObject messagePanel;
    public Image messageBackground;
    public TMP_Text messageText;
    public float messageTime = 2f;

    // Row 0 = White, row 1 = Black
    public TMP_Text[] playerRowTexts;
    public Image[] playerRowImages;
    public Color rowColor = new Color(0.24f, 0.2f, 0.1f, 0.85f);
    public Color currentRowColor = new Color(0.45f, 0.75f, 0.15f, 1f);

    public TMP_Text movesText;
    // How many of the last moves fit in the panel (the panel is small, so it does not cover the board)
    public int movesShown = 7;
    public TMP_Text legendText;

    public Color whiteMoveColor = new Color(1f, 1f, 1f);
    public Color blackMoveColor = new Color(1f, 0.78f, 0.45f);

    const string MovesTitle = "<b>LAST MOVES</b>";

    string[] names = { "White", "Black" };
    bool[] humans = { true, false };
    bool twoHumans;
    // Coins and crystals are only counted when the magic squares are switched on
    bool bonuses;
    readonly List<string> moveLines = new List<string>();

    float messageTimer;
    Vector3 messageScale = Vector3.one;
    float backgroundAlpha = 1f;

    void Awake()
    {
        if (messagePanel != null)
        {
            messageScale = messagePanel.transform.localScale;
            messagePanel.SetActive(false);
        }

        if (messageBackground != null)
            backgroundAlpha = messageBackground.color.a;

        if (movesText != null)
            movesText.text = MovesTitle;
    }

    public void SetPlayers(string whiteName, string blackName, bool whiteHuman, bool blackHuman, bool withBonuses)
    {
        names[0] = whiteName;
        names[1] = blackName;
        humans[0] = whiteHuman;
        humans[1] = blackHuman;
        twoHumans = whiteHuman && blackHuman;
        bonuses = withBonuses;
    }

    // The rows of both players: name, color, captured pieces and moves
    // (and the coins and crystals, when the magic squares are switched on)
    public void RefreshPlayers(ChessGame game, ChessSide current, bool gameOver)
    {
        for (int i = 0; i < 2 && i < playerRowTexts.Length; i++)
        {
            ChessPlayerStats stats = game.Stats[i];
            string who = names[i];
            if (humans[i] && !twoHumans)
                who += " (you)";
            else if (!humans[i])
                who += " (computer)";

            string text = "<b>" + who + "</b>  " + (i == 0 ? "WHITE" : "BLACK") + "\n" +
                "Captured +" + stats.capturedValue;
            if (bonuses)
                text += "   Coins " + stats.coins + "   Crystals " + stats.crystals;
            else
                text += "   Moves " + stats.moves;

            playerRowTexts[i].text = text;

            if (playerRowImages != null && i < playerRowImages.Length && playerRowImages[i] != null)
                playerRowImages[i].color = !gameOver && i == (int)current ? currentRowColor : rowColor;
        }
    }

    public void ShowTurn(string turn, string hint)
    {
        if (turnText != null)
            turnText.text = turn;
        ShowHint(hint);
    }

    public void ShowHint(string hint)
    {
        if (hintText != null)
            hintText.text = hint;
    }

    // The legend panel is made just as high as its text (its top side stays where it is).
    // An empty text hides the whole panel (plain chess has no magic squares to explain).
    public void ShowLegend(string text)
    {
        if (legendText == null)
            return;

        RectTransform panel = legendText.transform.parent as RectTransform;
        bool show = text != "";
        if (panel != null)
            panel.gameObject.SetActive(show);
        else
            legendText.gameObject.SetActive(show);

        legendText.text = text;
        if (!show || panel == null)
            return;

        float textHeight = legendText.preferredHeight;
        if (textHeight <= 0f)
            return;

        // The text is smaller than the panel by -sizeDelta.y (the empty space above and below it)
        float height = textHeight - legendText.rectTransform.sizeDelta.y;
        float top = panel.anchoredPosition.y + panel.sizeDelta.y * (1f - panel.pivot.y);
        panel.sizeDelta = new Vector2(panel.sizeDelta.x, height);
        panel.anchoredPosition = new Vector2(panel.anchoredPosition.x, top - height * (1f - panel.pivot.y));
    }

    // One line in the list of moves, for example "12. Nb1-c3" (Black moves have another color)
    public void AddMove(int number, ChessSide side, string notation)
    {
        Color color = side == ChessSide.White ? whiteMoveColor : blackMoveColor;
        moveLines.Add("<color=#" + ColorUtility.ToHtmlStringRGB(color) + ">" + number + ". " + notation + "</color>");

        // Only the last moves fit on the screen
        while (moveLines.Count > movesShown)
            moveLines.RemoveAt(0);

        if (movesText != null)
            movesText.text = MovesTitle + "\n" + string.Join("\n", moveLines.ToArray());
    }

    public void ShowMessage(string text, Color color)
    {
        if (messagePanel == null || messageText == null)
            return;

        messageText.text = text;
        messageText.color = color;
        messagePanel.SetActive(true);
        messageTimer = 0f;
    }

    public void SetTime(float seconds)
    {
        if (timeText != null)
            timeText.text = GameHudScript.FormatTime(seconds);
    }

    void Update()
    {
        if (messagePanel == null || !messagePanel.activeSelf)
            return;

        // The message pops in, stays for a moment and fades away
        messageTimer += Time.deltaTime;
        float pop = Mathf.Clamp01(messageTimer / 0.2f);
        messagePanel.transform.localScale = messageScale * Mathf.Lerp(1.3f, 1f, pop);

        float fade = Mathf.Clamp01((messageTime - messageTimer) / 0.4f);
        messageText.alpha = fade;

        if (messageBackground != null)
        {
            Color c = messageBackground.color;
            c.a = backgroundAlpha * fade;
            messageBackground.color = c;
        }

        if (messageTimer >= messageTime)
            messagePanel.SetActive(false);
    }
}
