using System.Collections.Generic;
using UnityEngine;

// Creates the characters at the start of the game
public class PlayerScript : MonoBehaviour
{
    public GameObject[] playerPrefabs;
    int characterIndex;
    public GameObject spawnPoint;
    private const string playerNameTxt = "playerNames";

    // The characters are made bigger, so they can be seen well on the board
    public float characterScale = 2f;
    // Every player stands in its own corner of a tile, so they do not cover each other
    public Vector3[] slotOffsets =
    {
        new Vector3(-0.25f, 0f, 0.2f),
        new Vector3(0.25f, 0f, 0.2f),
        new Vector3(-0.25f, 0f, -0.2f),
        new Vector3(0.25f, 0f, -0.2f)
    };
    public Color humanNameColor = new Color(1f, 0.84f, 0.1f);
    public Color[] botNameColors =
    {
        new Color(0.35f, 0.85f, 1f),
        new Color(1f, 0.45f, 0.75f),
        new Color(0.55f, 1f, 0.4f)
    };

    public List<PlayerPieceScript> SpawnPlayers(BoardScript board)
    {
        List<PlayerPieceScript> players = new List<PlayerPieceScript>();

        characterIndex = Mathf.Clamp(PlayerPrefs.GetInt("SelectedCharacter", 0), 0, playerPrefabs.Length - 1);
        string humanName = PlayerPrefs.GetString("PlayerName", "Player");
        int playerCount = Mathf.Clamp(PlayerPrefs.GetInt("PlayerCount", 2), 2, slotOffsets.Length);

        players.Add(Spawn(characterIndex, humanName, true, 0, humanNameColor, board));

        List<string> names = new List<string>(ReadLinesFromFile(playerNameTxt));
        names.Remove(humanName);

        // The other characters are chosen randomly, but the same character is not used twice
        List<int> freeCharacters = new List<int>();
        for (int i = 0; i < playerPrefabs.Length; i++)
            if (i != characterIndex)
                freeCharacters.Add(i);

        for (int i = 1; i < playerCount; i++)
        {
            int character = Random.Range(0, playerPrefabs.Length);
            if (freeCharacters.Count > 0)
            {
                int pick = Random.Range(0, freeCharacters.Count);
                character = freeCharacters[pick];
                freeCharacters.RemoveAt(pick);
            }

            string botName = "Bot " + i;
            if (names.Count > 0)
            {
                int pick = Random.Range(0, names.Count);
                botName = names[pick];
                names.RemoveAt(pick);
            }

            Color color = botNameColors[(i - 1) % botNameColors.Length];
            players.Add(Spawn(character, botName, false, i, color, board));
        }

        return players;
    }

    PlayerPieceScript Spawn(int character, string playerName, bool human, int slot, Color color, BoardScript board)
    {
        GameObject go = Instantiate(playerPrefabs[character], spawnPoint.transform.position, Quaternion.identity);
        go.transform.localScale *= characterScale;

        PlayerPieceScript piece = go.GetComponent<PlayerPieceScript>();
        if (piece == null)
            piece = go.AddComponent<PlayerPieceScript>();

        piece.Setup(playerName, human, character, slotOffsets[slot]);

        NameScript nameScript = go.GetComponent<NameScript>();
        if (nameScript != null)
            nameScript.SetPlayerName(playerName, color);

        if (board != null)
            piece.PlaceOn(board.GetTile(0));

        return piece;
    }

    string[] ReadLinesFromFile(string playerNameTxt)
    {
        TextAsset textAsset = Resources.Load<TextAsset>(playerNameTxt);

        if (textAsset != null)
        {
            return textAsset.text.Split(new[] { '\r', '\n' },
                System.StringSplitOptions.RemoveEmptyEntries);
        }
        else
        {
            Debug.LogError("Failed to load player names from " + playerNameTxt);
            return new string[0];
        }
    }
}
