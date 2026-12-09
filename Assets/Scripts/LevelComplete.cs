using UnityEngine;
using Abertay.Analytics;
using System.Collections.Generic;

public class LevelComplete : MonoBehaviour
{
    public GameObject LevelCompleteScreen;
    private float startTime;

    public AudioSource winAudio;
    public AudioClip winSound;

    void Start()
    {
        startTime = Time.time;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        float completeTime = Time.time - startTime;

        Dictionary<string, object> data = new Dictionary<string, object>()
        {
            {"CompletionTime", completeTime},//the time in seconds that the level was completed at
        };
        AnalyticsManager.SendCustomEvent("LevelComplete", data); //if the level was completed during this users run

        winAudio.PlayOneShot(winSound);

        LevelCompleteScreen.SetActive(true);
        Time.timeScale = 0;
    }

}
