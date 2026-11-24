using UnityEngine;
using TMPro;
using System.Collections.Generic;
using Abertay.Analytics;

public class PressurePlate : MonoBehaviour
{
    public EnemySpawn EnemySpawnPoints;

    public Door[] doors;
    public DisappearingDoor[] disappearingDoors;
    public TMP_Text doorText;

    public GameObject enemy;

    public float textTime;

    private float timer;
    private bool showText;
    void Update()
    {
        if (showText)
        {
            timer += Time.deltaTime;

            if (timer >= textTime)
            { 
                doorText.gameObject.SetActive(false);
                showText = false;
                timer = 0;  
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Dictionary<string, object> data = new Dictionary<string, object>()
        {
            {"Plate", gameObject.name},
        };
        AnalyticsManager.SendCustomEvent("PlateActivated", data);

        foreach (Door door in doors)
        {
            door.OpenDoor();
        }
        foreach (DisappearingDoor door in disappearingDoors)
        {
            door.OpenDoor();
        }
        if (enemy != null)
        {
            enemy.SetActive(true);
        }

        EnemySpawnPoints.EnemySpawnpoint();



        doorText.gameObject.SetActive(true);

        showText = true;
        timer = 0;
    }

}
