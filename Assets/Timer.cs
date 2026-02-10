using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    public TextMeshProUGUI timerText;
    private float startTime;
    private bool isRunning = false;

    void Update()
    {
        if (isRunning)
        {
            float currentTime = Time.time - startTime;
            UpdateTimerDisplay(currentTime);
        }
    }

    public void StartTimer()
    {
        startTime = Time.time;
        isRunning = true;
    }

    public void StopTimer()
    {
        isRunning = false;
    }

    private void UpdateTimerDisplay(float time)
    {
        int minutes = (int)time / 60;
        int seconds = (int)time % 60;
        int milliseconds = (int)(time * 100) % 100;

        timerText.text = string.Format("Completed in: {0:00}:{1:00}:{2:00}", minutes, seconds, milliseconds);
    }
}
