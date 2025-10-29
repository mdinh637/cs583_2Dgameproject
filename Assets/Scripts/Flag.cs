using UnityEngine;

public class Flag : MonoBehaviour
{
    public GameObject winUI; //reference winUI screen

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //check if player touches flag (win condition)
        if (collision.gameObject.CompareTag("Player"))
        {
            //stop game timer after winning
            GameTimer timer = FindFirstObjectByType<GameTimer>();

            if (timer != null)
            {
                timer.StopTimer();
            }

            Time.timeScale = 0; //pause game
            winUI.SetActive(true); //show winUI screen
        }
    }
}


