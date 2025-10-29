using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    public GameObject container; //UI container for pause menu

    void Update()
    {
        //open pause menu when pressing esc key
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Time.timeScale = 0; //pause game
            container.SetActive(true); //show pause menu
        }
    }

    //resumes the game when clicking resume button
    public void ResumeButton()
    {
        Time.timeScale = 1; //resume time
        container.SetActive(false); //hide pause menu
    }

    //returns player to main menu when clicking main menu button
    public void MainMenuButton()
    {
        Time.timeScale = 1; //unpause game
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu"); //load main menu scene
    }
}
