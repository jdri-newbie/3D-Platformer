using UnityEngine;
using UnityEngine.SceneManagement; // Needed for restarting the scene
using TMPro;

public class Timer : MonoBehaviour
{
    public int minutes = 1;
    public float seconds = 0f;

    public TextMeshProUGUI timeText;

    void Update()
    {
        // Update seconds every frame
        seconds -= Time.deltaTime;

        // If seconds are below 0
        if (seconds <= 0)
        {
            if (minutes > 0)
            {
                minutes--;
                seconds += 59f; 
            }
            else
            {
                // Time is up — restart the level
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }

        // Display the timer with proper formatting
        int displaySeconds = Mathf.RoundToInt(seconds);
        timeText.text = minutes + ":" + (displaySeconds < 10 ? "0" + displaySeconds : displaySeconds.ToString());
    }
}
