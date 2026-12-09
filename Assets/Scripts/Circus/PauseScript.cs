using UnityEngine;
using UnityEngine.SceneManagement;

// Pause window of the game. Settings and Leaderboard are opened on top of the paused game,
// so the game is not lost and continues after the BACK button.
public class PauseScript : MonoBehaviour
{
    // Dark background that covers the game while it is paused
    public GameObject pausePanel;
    // The window with the buttons (hidden while Settings or Leaderboard is open)
    public GameObject pauseWindow;
    public SceneChangerScript sceneChanger;
    // Only one of the two is set: the Circus game or the Chess game
    public GameManagerScript gameManager;
    public ChessGameManagerScript chessManager;

    public static bool IsPaused { get; private set; }

    bool overlayOpen;
    int overlayClosedFrame = -1;

    void Start()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
    }

    void Update()
    {
        // The ESC that closed Settings / Leaderboard must not close the pause window too
        if (overlayOpen || Time.frameCount == overlayClosedFrame)
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (IsPaused)
                Continue();
            else
                Pause();
        }
    }

    public void Pause()
    {
        if (IsPaused || IsGameOver())
            return;

        IsPaused = true;
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
        pauseWindow.SetActive(true);
    }

    bool IsGameOver()
    {
        if (gameManager != null && gameManager.IsGameOver)
            return true;
        return chessManager != null && chessManager.IsGameOver;
    }

    public void Continue()
    {
        if (!IsPaused || overlayOpen)
            return;

        IsPaused = false;
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
    }

    public void OpenSettings()
    {
        OpenOverlay("Settings");
    }

    public void OpenLeaderboard()
    {
        OpenOverlay("Leaderboard");
    }

    void OpenOverlay(string sceneName)
    {
        if (overlayOpen)
            return;

        overlayOpen = true;
        pauseWindow.SetActive(false);
        OverlaySceneScript.openAsOverlay = true;
        SceneManager.LoadScene(sceneName, LoadSceneMode.Additive);
    }

    // OverlaySceneScript calls this when its BACK button is pressed
    public void OverlayClosed()
    {
        overlayOpen = false;
        overlayClosedFrame = Time.frameCount;

        if (IsPaused)
            pauseWindow.SetActive(true);
    }

    public void Restart()
    {
        if (overlayOpen)
            return;

        // The same game scene starts again (Circus or Chess)
        sceneChanger.ChangeScene(gameObject.scene.name);
    }

    public void ToMainMenu()
    {
        if (overlayOpen)
            return;

        sceneChanger.ChangeScene("MainMenu");
    }

    void OnDestroy()
    {
        // The next scene must not start frozen
        IsPaused = false;
        Time.timeScale = 1f;
    }
}
