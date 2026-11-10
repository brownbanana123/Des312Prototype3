using UnityEngine;
using Abertay.Analytics;
using System.Collections.Generic;

public class LevelComplete : MonoBehaviour
{
    public GameObject LevelCompleteScreen;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Dictionary<string, object> data = new Dictionary<string, object>();
        AnalyticsManager.SendCustomEvent("LevelComplete", data);

        LevelCompleteScreen.SetActive(true);
        Time.timeScale = 0;
    }

}
