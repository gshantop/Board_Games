using UnityEngine;

public class ChooseCharacterScript : MonoBehaviour
{
    public GameObject[] characters;
    int characterIndex;

    public GameObject inputField;
    string characterName;
    public int playerCount = 3;
    // How many players can be chosen with the arrows
    public int minPlayers = 2;
    public int maxPlayers = 4;
    // Text between the player count arrows
    public TMPro.TMP_Text playerCountText;
    public SceneChangerScript sceneChangerScript;
    // Text above the character that shows "current / total", e.g. "1 / 7"
    public TMPro.TMP_Text counterText;

    // After PLAY the player chooses the game: Circus or Chess (against the computer or 2 players)
    public GameObject characterSelectPanel;
    public GameObject gameSelectPanel;
    public TMPro.TMP_Text gameSelectTitle;

    bool starting;


    void Awake()
    {
        characterIndex = 0;
        foreach (GameObject character in characters)
        {
            character.SetActive(false);
        }

        characters[characterIndex].SetActive(true);
        UpdateCounter();

        // The last chosen player count is remembered
        playerCount = Mathf.Clamp(PlayerPrefs.GetInt("PlayerCount", playerCount), minPlayers, maxPlayers);
        UpdatePlayerCount();
    }

    void UpdatePlayerCount()
    {
        if (playerCountText != null)
            playerCountText.text = playerCount.ToString();
    }

    public void NextPlayerCount()
    {
        playerCount++;
        if (playerCount > maxPlayers)
            playerCount = minPlayers;

        UpdatePlayerCount();
    }

    public void PreviousPlayerCount()
    {
        playerCount--;
        if (playerCount < minPlayers)
            playerCount = maxPlayers;

        UpdatePlayerCount();
    }

    void UpdateCounter()
    {
        if (counterText != null)
            counterText.text = (characterIndex + 1) + " / " + characters.Length;
    }

    public void NextCharacter()
    {
        characters[characterIndex].SetActive(false);
        characterIndex++;
        if (characterIndex == characters.Length)
            characterIndex = 0;

        characters[characterIndex].SetActive(true);
        UpdateCounter();
    }

    public void PrevioustCharacter()
    {
        characters[characterIndex].SetActive(false);
        characterIndex--;
        if (characterIndex == -1)
            characterIndex = characters.Length - 1;

        characters[characterIndex].SetActive(true);
        UpdateCounter();
    }

    public void Play()
    {
        // Spaces around the name are removed, so a name made only of spaces is not accepted
        characterName = inputField.GetComponent<TMPro.TMP_InputField>().text.Trim();
        if(characterName.Length > 2)
        {
            PlayerPrefs.SetInt("SelectedCharacter", characterIndex);
            PlayerPrefs.SetString("PlayerName", characterName);
            PlayerPrefs.SetInt("PlayerCount", playerCount);

            if (gameSelectPanel != null)
                ShowGameSelect();
            else
                StartGame("Circus");
        } else
            inputField.GetComponent<TMPro.TMP_InputField>().Select();
    }

    // The menu where the game is chosen
    void ShowGameSelect()
    {
        if (gameSelectTitle != null)
            gameSelectTitle.text = characterName + ", choose a game!";

        if (characterSelectPanel != null)
            characterSelectPanel.SetActive(false);
        gameSelectPanel.SetActive(true);
    }

    // BACK button of the game menu: back to the characters
    public void BackToCharacters()
    {
        if (starting)
            return;

        gameSelectPanel.SetActive(false);
        if (characterSelectPanel != null)
            characterSelectPanel.SetActive(true);
    }

    // CIRCUS button: the board game with the dice (2 - 4 players)
    public void PlayCircus()
    {
        StartGame("Circus");
    }

    // CHESS button: against the computer
    public void PlayChessVsComputer()
    {
        PlayerPrefs.SetInt("ChessMode", 0);
        StartGame("Chess");
    }

    // CHESS button: two players on one computer, they take turns with the mouse
    public void PlayChessTwoPlayers()
    {
        PlayerPrefs.SetInt("ChessMode", 1);
        StartGame("Chess");
    }

    void StartGame(string sceneName)
    {
        // A second click while the scene is loading is ignored
        if (starting)
            return;

        starting = true;
        StartCoroutine(
            sceneChangerScript.Delay("play", characterIndex, characterName, playerCount, sceneName));
    }
}
