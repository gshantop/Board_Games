using UnityEngine;
using UnityEngine.SceneManagement;

// Settings and Leaderboard can be opened from the main menu (as a normal scene)
// or from the pause window of the game (on top of the game scene).
public class OverlaySceneScript : MonoBehaviour
{
    // PauseScript sets this right before it loads the scene on top of the game
    public static bool openAsOverlay;

    // Things the game scene already has: camera, light, event system, fade overlay
    public GameObject[] hideInOverlay;
    public Canvas canvas;
    public SceneChangerScript sceneChanger;

    bool isOverlay;
    bool closing;

    void Awake()
    {
        isOverlay = openAsOverlay && SceneManager.sceneCount > 1;
        openAsOverlay = false;

        if (!isOverlay)
            return;

        foreach (GameObject go in hideInOverlay)
            if (go != null)
                go.SetActive(false);

        // Drawn above the game and its pause window
        if (canvas != null)
            canvas.sortingOrder = 100;
    }

    void Update()
    {
        if (isOverlay && !closing && Input.GetKeyDown(KeyCode.Escape))
            Back();
    }

    // BACK button
    public void Back()
    {
        // A second click while the scene is being closed is ignored
        if (closing)
            return;

        if (isOverlay)
        {
            closing = true;

            PauseScript pause = FindFirstObjectByType<PauseScript>();
            if (pause != null)
                pause.OverlayClosed();

            SceneManager.UnloadSceneAsync(gameObject.scene);
        }
        else if (sceneChanger != null)
        {
            sceneChanger.ChangeScene("MainMenu");
        }
    }
}
