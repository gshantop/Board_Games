using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Texts on the screen during the game: whose turn it is, time, players and short messages
public class GameHudScript : MonoBehaviour
{
    public TMP_Text turnText;
    public TMP_Text hintText;
    public TMP_Text timeText;

    // A short message in the middle of the board (text on a dark background)
    public GameObject messagePanel;
    public Image messageBackground;
    public TMP_Text messageText;

    // One row for every possible player (the game has 2 - 4 players)
    public GameObject[] playerRows;
    public TMP_Text[] playerRowTexts;
    public Image[] playerRowImages;
    public Color rowColor = new Color(0.24f, 0.2f, 0.1f, 0.85f);
    public Color currentRowColor = new Color(0.45f, 0.75f, 0.15f, 1f);

    public float messageTime = 2.2f;

    List<PlayerPieceScript> players = new List<PlayerPieceScript>();
    int lastTile;
    int current = -1;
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
    }

    public void Setup(List<PlayerPieceScript> list, int lastTileIndex)
    {
        players = list;
        lastTile = lastTileIndex;

        for (int i = 0; i < playerRows.Length; i++)
            playerRows[i].SetActive(i < players.Count);

        RefreshPlayers();
    }

    public void SetCurrentPlayer(int index)
    {
        current = index;
        RefreshPlayers();
    }

    public void RefreshPlayers()
    {
        for (int i = 0; i < players.Count && i < playerRowTexts.Length; i++)
        {
            PlayerPieceScript p = players[i];
            string text = p.playerName + (p.isHuman ? " (you)" : "") + "\n" +
                "Tile " + p.tileIndex + " / " + lastTile + "   Coins " + p.coins;

            if (p.skipTurns > 0)
                text += "  - skips a turn";

            playerRowTexts[i].text = text;

            if (i < playerRowImages.Length && playerRowImages[i] != null)
                playerRowImages[i].color = i == current ? currentRowColor : rowColor;
        }
    }

    public void ShowTurn(string turn, string hint)
    {
        if (turnText != null)
            turnText.text = turn;
        if (hintText != null)
            hintText.text = hint;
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
            timeText.text = FormatTime(seconds);
    }

    public static string FormatTime(float seconds)
    {
        int s = Mathf.Max(0, Mathf.FloorToInt(seconds));
        return (s / 60).ToString("00") + ":" + (s % 60).ToString("00");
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
