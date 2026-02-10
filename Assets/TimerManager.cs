using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

public class TimerManager : MonoBehaviour
{
    public TextMeshPro currentTimeText;
    public TextMeshPro topTimesText;

    private float timer = 0f;
    private bool isTiming = false;

    private List<float> topTimes = new List<float>();

    void Update()
    {
        if (isTiming)
        {
            timer += Time.deltaTime;
            currentTimeText.text = "Time: " + timer.ToString("F2") + "s";
            Debug.Log("Timer running: " + timer.ToString("F2") + "s");
        }
    }

    public void StartTimer()
    {
        timer = 0f;
        isTiming = true;
        Debug.Log("Timer started");
    }

    public void StopTimer()
    {
        isTiming = false;
        Debug.Log("Timer stopped at: " + timer.ToString("F2") + "s");
        SaveTime(timer);
        currentTimeText.text = "Final Time: " + timer.ToString("F2") + "s";
    }

    void SaveTime(float newTime)
    {
        Debug.Log("Saving time: " + newTime.ToString("F2") + "s");
        topTimes.Add(newTime);
        topTimes.Sort();

        if (topTimes.Count > 3)
        {
            Debug.Log("Removing slowest time: " + topTimes[3].ToString("F2") + "s");
            topTimes.RemoveAt(3);
        }

        string topDisplay = "Top Times:\n";
        for (int i = 0; i < topTimes.Count; i++)
        {
            topDisplay += (i + 1) + ": " + topTimes[i].ToString("F2") + "s\n";
        }

        topTimesText.text = topDisplay;
        Debug.Log("Updated Top Times:\n" + topDisplay);
    }
}