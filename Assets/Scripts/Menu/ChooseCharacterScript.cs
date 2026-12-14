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

    [Header("Chess for two players: the second player chooses too")]
    // The title above the character while the second player chooses (hidden for the first player)
    public TMPro.TMP_Text secondPlayerTitle;
    // The player count arrows are only for the Circus, so they are hidden for the second player
    public GameObject playerCountPanel;

    // The character of the first player (the second player can not take the same one)
    int firstCharacterIndex;
    bool choosingSecondPlayer;
    // "Enter name..." in the empty name field of the first player
    string firstPlaceholder;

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
        StepCharacter(1);
    }

    public void PrevioustCharacter()
    {
        StepCharacter(-1);
    }

    // Shows the next (+1) or the previous (-1) character.
    // The second player jumps over the character of the first player.
    void StepCharacter(int step)
    {
        if (characters.Length < 2)
            return;

        int index = characterIndex;
        do
        {
            index += step;
            if (index == characters.Length)
                index = 0;
            if (index == -1)
                index = characters.Length - 1;
        } while (choosingSecondPlayer && index == firstCharacterIndex);

        ShowCharacter(index);
    }

    void ShowCharacter(int index)
    {
        characters[characterIndex].SetActive(false);
        characterIndex = index;
        characters[characterIndex].SetActive(true);
        UpdateCounter();
    }

    TMPro.TMP_InputField NameField()
    {
        return inputField.GetComponent<TMPro.TMP_InputField>();
    }

    public void Play()
    {
        // Spaces around the name are removed, so a name made only of spaces is not accepted
        string typedName = NameField().text.Trim();

        if (choosingSecondPlayer)
        {
            PlaySecondPlayer(typedName);
            return;
        }

        characterName = typedName;
        if(characterName.Length > 2)
        {
            firstCharacterIndex = characterIndex;
            PlayerPrefs.SetInt("SelectedCharacter", characterIndex);
            PlayerPrefs.SetString("PlayerName", characterName);
            PlayerPrefs.SetInt("PlayerCount", playerCount);

            if (gameSelectPanel != null)
                ShowGameSelect();
            else
                StartGame("Circus");
        } else
            NameField().Select();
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

    // CHESS button: two players on one computer, they take turns with the mouse.
    // First the second player writes a name and chooses a character (the black king)
    // in the same character menu, then PLAY starts the game.
    public void PlayChessTwoPlayers()
    {
        if (starting)
            return;

        choosingSecondPlayer = true;
        TMPro.TMP_InputField field = NameField();

        // The last second player is offered again (often the same friends play again)
        string secondName = PlayerPrefs.GetString("Player2Name", "");
        field.text = SameName(secondName, characterName) ? "" : secondName;

        int second = PlayerPrefs.GetInt("Player2Character", firstCharacterIndex + 1);
        if (second < 0 || second >= characters.Length || second == firstCharacterIndex)
            second = (firstCharacterIndex + 1) % characters.Length;
        ShowCharacter(second);

        TMPro.TMP_Text placeholder = field.placeholder as TMPro.TMP_Text;
        if (placeholder != null)
        {
            if (firstPlaceholder == null)
                firstPlaceholder = placeholder.text;
            placeholder.text = "Player 2 name...";
        }

        ShowSecondPlayerTitle("Player 2 - the black king");
        if (playerCountPanel != null)
            playerCountPanel.SetActive(false);

        gameSelectPanel.SetActive(false);
        characterSelectPanel.SetActive(true);
    }

    // PLAY button while the second player chooses
    void PlaySecondPlayer(string secondName)
    {
        if (secondName.Length <= 2)
        {
            ShowSecondPlayerTitle("Player 2 - the name needs 3 letters");
            NameField().Select();
            return;
        }

        // Two players with the same name could not be told apart (on the screen and in the leaderboard)
        if (SameName(secondName, characterName))
        {
            ShowSecondPlayerTitle("Player 2 - choose another name");
            NameField().Select();
            return;
        }

        PlayerPrefs.SetString("Player2Name", secondName);
        PlayerPrefs.SetInt("Player2Character", characterIndex);
        PlayerPrefs.SetInt("ChessMode", 1);
        StartGame("Chess");
    }

    // "Anna" and "anna" are the same name (the names are already without spaces around them)
    static bool SameName(string a, string b)
    {
        return string.Equals(a, b, System.StringComparison.OrdinalIgnoreCase);
    }

    void ShowSecondPlayerTitle(string text)
    {
        if (secondPlayerTitle == null)
            return;

        secondPlayerTitle.gameObject.SetActive(true);
        secondPlayerTitle.text = text;
    }

    // X button of the character menu
    public void Cancel()
    {
        if (starting)
            return;

        if (choosingSecondPlayer)
        {
            // The second player goes back to the game menu
            EndSecondPlayer();
            characterSelectPanel.SetActive(false);
            gameSelectPanel.SetActive(true);
            return;
        }

        // The first player goes back to the main menu (after a short moment, like before)
        SetActiveScript toggle = characterSelectPanel.GetComponent<SetActiveScript>();
        if (toggle != null)
            toggle.ToggleActiveAdterDelay(0.3f);
    }

    // The character menu is made ready for the first player again: the character, the name and the player count
    void EndSecondPlayer()
    {
        choosingSecondPlayer = false;
        ShowCharacter(firstCharacterIndex);

        TMPro.TMP_InputField field = NameField();
        field.text = characterName;
        TMPro.TMP_Text placeholder = field.placeholder as TMPro.TMP_Text;
        if (placeholder != null && firstPlaceholder != null)
            placeholder.text = firstPlaceholder;

        if (secondPlayerTitle != null)
            secondPlayerTitle.gameObject.SetActive(false);
        if (playerCountPanel != null)
            playerCountPanel.SetActive(true);
    }

    void StartGame(string sceneName)
    {
        // A second click while the scene is loading is ignored
        if (starting)
            return;

        starting = true;
        // The saved player is always the first player (the second player is only for the chess)
        StartCoroutine(
            sceneChangerScript.Delay("play", firstCharacterIndex, characterName, playerCount, sceneName));
    }
}
