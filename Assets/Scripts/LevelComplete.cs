using UnityEngine;
using Abertay.Analytics;
using System.Collections.Generic;

public class LevelComplete : MonoBehaviour
{
    public GameObject LevelCompleteScreen;
    private float startTime;

    void Start()
    {
        startTime = Time.time;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        float completeTime = Time.time - startTime;

        Dictionary<string, object> data = new Dictionary<string, object>()
        {
            {"Completion Time", completeTime},//the time in seconds that the level was completed at
        };
        AnalyticsManager.SendCustomEvent("LevelComplete", data); //if the level was completed during this users run

        LevelCompleteScreen.SetActive(true);
        Time.timeScale = 0;
    }

}
