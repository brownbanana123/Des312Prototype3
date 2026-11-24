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
    private bool hasBeenPressed;
    public bool onlyOnce;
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

        if (onlyOnce && hasBeenPressed) //janky fix for the start plate being pressed and needing it to work different than other fixes
            return;
        if (onlyOnce)
            hasBeenPressed = true;

        foreach (Door door in doors) //for my main opening doors that open and COULD close again
        {
            door.OpenDoor();
        }
        foreach (DisappearingDoor door in disappearingDoors) //for spawn doors that disappear upon pressing start plate
        {
            door.OpenDoor();
        }
        if (enemy != null) //for activating enemy (works for the starting plate as you need to press that to leave start
        {
            enemy.SetActive(true);
        }


        EnemySpawnPoints.EnemySpawnpoint(); //calls the enemy to spawn on one of 5 assigned points at random



        doorText.gameObject.SetActive(true);

        showText = true;
        timer = 0;
    }

}
