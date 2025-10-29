using UnityEngine;

public class RestartGame : MonoBehaviour
{
    public void LoadCurrentScene()
    {
        Time.timeScale = 1; //unpause game if it was paused from win screen or death
        GameTimer.timeElapsed = 0f; //reset the timer back to 0 before restarting

        UnityEngine.SceneManagement.SceneManager.LoadScene("GameScene"); //reload the main game scene
    }
}

