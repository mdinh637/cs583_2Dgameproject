using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void StartGame()
    {
        Time.timeScale = 1; //unpause game if returning from pause

        //reset timer before starting new game
        GameTimer.timeElapsed = 0f;

        SceneManager.LoadScene("GameScene"); //load the main game scene
    }

    public void QuitGame()
    {
        Application.Quit(); //close the game
    }
}


