using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.IO;

public class LeaderboardScript : MonoBehaviour
{
    // One finished game
    [System.Serializable]
    public class Entry
    {
        public string name;
        public int score;
        public float seconds;
        public int character;
        public bool won;
        public int goodTiles;
        public int badTiles;
        public int coins;
        public string date;
    }

    // JsonUtility can not save a List on its own, so the list is kept inside a class
    [System.Serializable]
    class SaveData
    {
        public List<Entry> entries = new List<Entry>();
    }

    // Every board game has its own results (and its own file)
    public enum Game
    {
        Circus = 0,
        Chess = 1
    }

    // PlayerPrefs key: which results are shown when the leaderboard opens
    public const string TabKey = "LeaderboardTab";

    const string CircusFileName = "leaderboard.json";
    const string ChessFileName = "chess_leaderboard.json";
    const int MaxEntries = 20;

    // The texts of every row, from the first place down to the last one
    public TMP_Text[] nameTexts;
    public TMP_Text[] scoreTexts;
    public TMP_Text[] timeTexts;
    // A small picture of the character that the player used
    public Image[] characterImages;
    public Sprite[] characterSprites;
    // Shown when nobody has played yet
    public GameObject emptyText;

    // The name of the player who is playing right now is shown in this color
    public Color playerColor = new Color(1f, 0.85f, 0.2f, 1f);

    [Header("Tabs: CIRCUS / CHESS")]
    public Image circusTab;
    public Image chessTab;
    public Color activeTabColor = Color.white;
    public Color inactiveTabColor = new Color(0.6f, 0.6f, 0.6f, 1f);

    [Header("RESET button asks first")]
    public GameObject confirmPanel;
    public TMP_Text confirmText;

    Game currentGame = Game.Circus;
    Color nameColor = Color.white;

    void Start()
    {
        if (nameTexts.Length > 0)
            nameColor = nameTexts[0].color;

        if (confirmPanel != null)
            confirmPanel.SetActive(false);

        // The game that was played last is shown first
        Show((Game)Mathf.Clamp(PlayerPrefs.GetInt(TabKey, 0), 0, 1));
    }

    // CIRCUS tab
    public void ShowCircus()
    {
        Show(Game.Circus);
    }

    // CHESS tab
    public void ShowChess()
    {
        Show(Game.Chess);
    }

    void Show(Game game)
    {
        currentGame = game;
        PlayerPrefs.SetInt(TabKey, (int)game);

        if (circusTab != null)
            circusTab.color = game == Game.Circus ? activeTabColor : inactiveTabColor;
        if (chessTab != null)
            chessTab.color = game == Game.Chess ? activeTabColor : inactiveTabColor;

        Refresh();
    }

    // RESET button: a small window asks if the results really have to be deleted
    public void AskReset()
    {
        if (confirmPanel == null)
        {
            ConfirmReset();
            return;
        }

        if (confirmText != null)
            confirmText.text = "Delete all " + GameName(currentGame) + " results?";
        confirmPanel.SetActive(true);
    }

    // YES button of the window
    public void ConfirmReset()
    {
        ResetResults(currentGame);
        if (confirmPanel != null)
            confirmPanel.SetActive(false);
        Refresh();
    }

    // NO button of the window
    public void CancelReset()
    {
        if (confirmPanel != null)
            confirmPanel.SetActive(false);
    }

    // Fills the table with the results of the chosen game
    void Refresh()
    {
        List<Entry> entries = LoadEntries(currentGame);

        // The name that was typed in the main menu
        string playerName = PlayerPrefs.GetString("PlayerName", "");

        for (int i = 0; i < nameTexts.Length; i++)
        {
            bool hasEntry = i < entries.Count;
            Entry entry = hasEntry ? entries[i] : null;

            // Only the places that somebody has taken are shown
            nameTexts[i].transform.parent.gameObject.SetActive(hasEntry);

            nameTexts[i].text = hasEntry ? entry.name : "---";
            bool isPlayer = hasEntry && playerName != "" && entry.name == playerName;
            nameTexts[i].color = isPlayer ? playerColor : nameColor;

            if (i < scoreTexts.Length)
                scoreTexts[i].text = hasEntry ? entry.score + "p" : "";

            if (timeTexts != null && i < timeTexts.Length && timeTexts[i] != null)
                timeTexts[i].text = hasEntry ? FormatTime(entry.seconds) : "";

            if (characterImages != null && i < characterImages.Length && characterImages[i] != null)
            {
                bool hasPicture = hasEntry && characterSprites != null &&
                    entry.character >= 0 && entry.character < characterSprites.Length;

                characterImages[i].enabled = hasPicture;
                if (hasPicture)
                    characterImages[i].sprite = characterSprites[entry.character];
            }
        }

        if (emptyText != null)
        {
            emptyText.SetActive(entries.Count == 0);

            TMP_Text text = emptyText.GetComponent<TMP_Text>();
            if (text != null)
                text.text = "No " + GameName(currentGame) + " games yet - play one and your result will be here!";
        }
    }

    static string GameName(Game game)
    {
        return game == Game.Chess ? "CHESS" : "CIRCUS";
    }

    static string FormatTime(float seconds)
    {
        int s = Mathf.Max(0, Mathf.FloorToInt(seconds));
        return (s / 60).ToString("00") + ":" + (s % 60).ToString("00");
    }

    // Called by the Circus scene when a game is over (older code uses this one)
    public static int AddResult(Entry entry)
    {
        return AddResult(entry, Game.Circus);
    }

    // Called by a game scene when a game is over.
    // Returns the place of the new result (1 = best) or 0 if it is not good enough to be kept.
    public static int AddResult(Entry entry, Game game)
    {
        List<Entry> entries = LoadEntries(game);

        if (string.IsNullOrEmpty(entry.date))
            entry.date = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm");

        entries.Add(entry);
        // The best score is on top, with the same score the faster game wins
        entries.Sort(CompareEntries);

        int place = entries.IndexOf(entry) + 1;

        // Only the best results are kept
        if (entries.Count > MaxEntries)
            entries.RemoveRange(MaxEntries, entries.Count - MaxEntries);

        if (place > MaxEntries)
            place = 0;

        SaveData data = new SaveData();
        data.entries = entries;

        try
        {
            File.WriteAllText(SavePath(game), JsonUtility.ToJson(data, true));
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("Leaderboard file could not be saved: " + e.Message);
        }

        return place;
    }

    static int CompareEntries(Entry a, Entry b)
    {
        int byScore = b.score.CompareTo(a.score);
        return byScore != 0 ? byScore : a.seconds.CompareTo(b.seconds);
    }

    public static List<Entry> LoadEntries()
    {
        return LoadEntries(Game.Circus);
    }

    public static List<Entry> LoadEntries(Game game)
    {
        if (!File.Exists(SavePath(game)))
            return new List<Entry>();

        SaveData data = null;

        try
        {
            data = JsonUtility.FromJson<SaveData>(File.ReadAllText(SavePath(game)));
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("Leaderboard file could not be read: " + e.Message);
        }

        if (data == null || data.entries == null)
            return new List<Entry>();

        // Broken lines (for example from an older version of the game) are skipped
        data.entries.RemoveAll(e => e == null || string.IsNullOrEmpty(e.name));
        data.entries.Sort(CompareEntries);
        return data.entries;
    }

    // Deletes all results of one game (the other game keeps its results)
    public static void ResetResults(Game game)
    {
        try
        {
            if (File.Exists(SavePath(game)))
                File.Delete(SavePath(game));
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("Leaderboard file could not be deleted: " + e.Message);
        }
    }

    static string SavePath(Game game)
    {
        return Application.persistentDataPath + "/" + (game == Game.Chess ? ChessFileName : CircusFileName);
    }
}
