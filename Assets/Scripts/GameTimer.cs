using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    static public float timeElapsed = 0f; //tracks how long the player has been alive
    static public float bestTime = 9999f; //stores the best (lowest) clear time

    public TMP_Text timerText; //reference to current timer UI
    public TMP_Text bestTimeText; //reference to best time UI

    private bool running = true; //check if timer is active

    void Start()
    {
        //load saved best time from PlayerPrefs
        bestTime = PlayerPrefs.GetFloat("BestTime", 9999f);
    }

    void Update()
    {
        if (!running) return; //stop updating if timer isn't running

        //update timer value and UI display
        timeElapsed += Time.deltaTime;
        timerText.text = "Time: " + FormatTime(timeElapsed);
        bestTimeText.text = "Best: " + (bestTime < 9999f ? FormatTime(bestTime) : "");
    }

    public void StopTimer()
    {
        running = false; //pause the timer

        //check if this run is a new best time
        if (timeElapsed < bestTime)
        {
            bestTime = timeElapsed;
            PlayerPrefs.SetFloat("BestTime", bestTime); //save new best time
            PlayerPrefs.Save();
        }
    }

    string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60); //convert to minutes
        float seconds = time % 60; //get remaining seconds
        return $"{minutes:00}:{seconds:00.00}"; //format output
    }
}

